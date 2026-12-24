// Instance: per-attached-process context + the live data-source readers.
// All offsets were verified live against the current retail client (see docs/offsets.md).
using System;

namespace FFXI.Memory.Engine
{
    internal sealed class Instance : IDisposable
    {
        public readonly GameMemory Mem;

        // ---- FFXiMain globals (offsets from FFXiMain base) ----
        public const uint PARTY_BLOCK = 0x664C90;   // 0x8B8 party struct inline at gb+PARTY_BLOCK
        public const uint NPCMAP = 0x481CA0;        // entity pointer array inline at gb+NPCMAP (index * 4)
        public const uint TARGET_ARR = 0x579924;    // dword -> P; main target at P+0/4/8 (idx/id/entptr);
                                                    // P+0x0C = target-wrapper object (game's setter stores it),
                                                    // P+0x5C = lock-on flag u32; sub-target struct Q = *(P + 0x2F4),
                                                    // triple at Q+0/4/8. Block is a per-frame mirror: never write.
        public const uint ZONEID_P2 = 0x458290;     // zone id word chain: *(gb+ZONEID_P2) -> P3; word at P3
        public const uint STATS_BLOCK = 0x4867E8;   // live 0x438 player-info struct (stats/mods/atk/def/elems/skills)
                                                    // NB: v8 read FFXiMain+0x3FB000 which the current client leaves zeroed
        public const uint BUFF_BLOCK = 0x486AB4;    // 32 buff ids (u16) then 32 expiry timestamps (u32)
        public const uint BUFF_READY_FLAGS = 0x4869D4; // bit 0x10 = 0x63 type-9 buff data received
        public const uint LOGIN_OBJ = 0x0;          // TODO: login status object (fed as 0x60->2 in v8)
        public const uint MENU_PTR = 0x622A44;      // dword -> menu object, 0 when no menu open (live-verified):
                                                    //  +0x4C selection index u16 (1-based), +0x58 item count u16,
                                                    //  name = 16-byte cstring at *(*(obj+4))+0x46

        // ---- autofollow (live-verified via /follow toggle scan, see docs/maps.md) ----
        public const uint FOLLOW_STATE = 0x489108;  // follow state struct inline at gb+FOLLOW_STATE:
                                                    //  +0x04 targetIndex u32, +0x08 targetId u32 (0x04000000 when inactive)
                                                    //  +0x20 followIndex u32, +0x24 followId u32, +0x29 isFollowing u8
        public const uint FOLLOW_DEST = 0x48712C;   // auto-move destination struct inline at gb+FOLLOW_DEST:
                                                    //  +0x04 idx u32, +0x08 id u32, +0x0C/10/14 dest X/Y/Z f32

        // ---- LuaCore ctx ----
        // Last known RVA of the ctx-global; GameMemory.Attach re-derives it by
        // signature scan (GameMemory.LuaCtxRva) so Windower rebuilds of LuaCore.dll
        // don't break every LuaCore-backed read. This constant is the fallback.
        public const uint LUACORE_CTX = 0x1CB710;   // dword at LuaBase+RVA -> ctx
        // ctx+0x04 obj (spell mask +0x3335C 0x80B, ability mask +0x3377C 0x100B)
        // ctx+0x3C player struct ptr (valid iff byte[*(ctx+0x40)] != 0)
        // ctx+0x50 bag base (18 bags stride 0xCA8, 81 slots x 0x28, enabled byte at +0x19540+b)
        // ctx+0x230 recast times (32 x dword), ctx+0x234 recast ids (32 x 8, id byte at +0)
        // ctx+0x238 spell recast word array (indexed by spellId)

        // ---- player struct (LuaCore-provided, ~0xB0+ bytes used) ----
        // +0x00 id, +0x04 index, +0x08 name[16], +0x1C buffs[32] u16 (0x00FF = empty)
        // +0x5C HP, +0x60 HPMax, +0x68 MP, +0x6C MPMax
        // +0x7C joblevels[24] bytes, +0x94 mjob, +0x98 mlvl, +0x9C sjob, +0xA0 slvl

        // ---- party struct (0x8B8 at *(gb+PARTY_BLOCK)), 18 members x 0x68 ----
        // member i at +0x10 + i*0x68? -- see DataSources.Party for the live-verified layout.

        private readonly object _playerReadGate = new object();
        private uint _playerStruct;
        private int _scanCooldown;

        // ---- equipment table (located by content scan in Native.FindEquipmentTable) ----
        internal uint EquipTable;
        internal int EquipScanCooldown;

        /// <summary>
        /// Optional cleanup invoked at the start of Dispose, before the process handle
        /// drops. FFXI.Hooks registers its detour uninstall here; FFXI.Memory itself
        /// never patches game code.
        /// </summary>
        internal Action<Instance> PreDispose;

        // ---- Windower shared-memory views (Zero when not running under Windower) ----
        public readonly IntPtr KbView;        // WindowerMMFKeyboardHandler_<pid>
        public readonly IntPtr ConsoleView;   // WindowerMMFConsoleHandler_<pid>
        public readonly IntPtr TextView;      // WindowerMMFTextHandler_<pid>
        public int LastConsoleCounter;

        public Instance(GameMemory mem)
        {
            Mem = mem;
            KbView = Mmf.Open("WindowerMMFKeyboardHandler_" + mem.Pid);
            ConsoleView = Mmf.Open("WindowerMMFConsoleHandler_" + mem.Pid);
            TextView = Mmf.Open("WindowerMMFTextHandler_" + mem.Pid);
        }

        public void Dispose()
        {
            try { if (PreDispose != null) PreDispose(this); } catch { }
            Mmf.Close(KbView);
            Mmf.Close(ConsoleView);
            Mmf.Close(TextView);
            Mem.Dispose();
        }

        public uint Ctx
        {
            get { return Mem.LuaBase != 0 ? Mem.Read32(Mem.LuaBase + Mem.LuaCtxRva) : 0; }
        }

        // ---- LuaCore ctx sub-structs (offsets from luacore_offsets.json) ----
        /// <summary>S = *(ctx+0x40): byte logged_in @+0, word zone @+2, dword weather @+4.</summary>
        public uint ZoneWeatherStruct
        {
            get { uint ctx = Ctx; return ctx != 0 ? Mem.Read32(ctx + 0x40) : 0; }
        }

        /// <summary>M = *(ctx+0x44): allocated merit ranks; see docs/maps.md.</summary>
        public uint MeritStruct
        {
            get { uint ctx = Ctx; return ctx != 0 ? Mem.Read32(ctx + 0x44) : 0; }
        }

        /// <summary>T = *(ctx+0x0C): dword unix time @+0 (game's own clock source).</summary>
        public uint TimeStruct
        {
            get { uint ctx = Ctx; return ctx != 0 ? Mem.Read32(ctx + 0xC) : 0; }
        }

        /// <summary>Alliance info = *(*(ctx+0x248)): leader ids +0x00..0x0C, party counts +0x13..0x15.</summary>
        public uint AllianceStruct
        {
            get
            {
                uint ctx = Ctx;
                if (ctx == 0) return 0;
                uint block = Mem.Read32(ctx + 0x248);
                return block != 0 ? Mem.Read32(block) : 0;
            }
        }

        /// <summary>Menu struct = *(ctx+0x38): open byte @+0x74, name @+0x10, help name @+0x18.</summary>
        public uint MenuStruct
        {
            get { uint ctx = Ctx; return ctx != 0 ? Mem.Read32(ctx + 0x38) : 0; }
        }

        /// <summary>
        /// Live menu object = *(gb+MENU_PTR). Zero when no menu is open.
        /// A fresh object is allocated per open (mini-menu, main-menu pages and dialogs
        /// are separate objects with the same layout) - always re-read the pointer.
        /// </summary>
        public uint MenuObject
        {
            get { return Mem.Read32(Mem.FxBase + MENU_PTR); }
        }

        public uint OwnIndex
        {
            get { return Mem.Read32(Mem.FxBase + PARTY_BLOCK + 0x1C); }
        }

        public bool ValidPlayerStruct(byte[] b, uint ownIdx, byte expectedMain, byte expectedSub,
            uint expectedServerId = 0, string expectedName = null)
        {
            if (b == null || b.Length < 0xA4) return false;
            if (BitConverter.ToUInt32(b, 4) != ownIdx) return false;
            if (expectedServerId != 0 && BitConverter.ToUInt32(b, 0) != expectedServerId) return false;
            if (!string.IsNullOrEmpty(expectedName))
            {
                int nameLength = 0;
                while (nameLength < 16 && b[8 + nameLength] != 0) nameLength++;
                string name = System.Text.Encoding.ASCII.GetString(b, 8, nameLength);
                if (!name.Equals(expectedName, StringComparison.Ordinal)) return false;
            }

            byte mjob = b[0x94], mlvl = b[0x98], sjob = b[0x9C], slvl = b[0xA0];
            if (mjob < 1 || mjob > 22 || mlvl < 1 || mlvl > 99 || sjob > 22 || slvl > 99) return false;
            if (expectedMain != 0 && (mjob != expectedMain || sjob != expectedSub)) return false;
            uint mhp = BitConverter.ToUInt32(b, 0x60);
            uint mmp = BitConverter.ToUInt32(b, 0x6C);
            if (mhp == 0 || mhp > 100000 || mmp > 100000) return false;
            return true;
        }

        /// <summary>Reads the local player struct (0xB0 bytes) or null when not logged in / not found.</summary>
        public byte[] ReadPlayer()
        {
            lock (_playerReadGate)
            {
                return ReadPlayerCore();
            }
        }

        private byte[] ReadPlayerCore()
        {
            uint ownIdx = OwnIndex;
            if (ownIdx == 0 || ownIdx > 0x800) return null;

            // Party slot 0 is the authoritative local identity and job combination.
            byte[] party = DataSources.ReadPartyBlock(this);
            if (party == null || party.Length < 0x70) return null;
            byte expectedMain = party[0x6D];
            byte expectedSub = party[0x6F];
            if (expectedMain < 1 || expectedMain > 22 || expectedSub > 22) return null;
            uint expectedServerId = BitConverter.ToUInt32(party, 0x18);
            int nameLength = 0;
            while (nameLength < 18 && party[0x06 + nameLength] != 0) nameLength++;
            if (expectedServerId == 0 || nameLength == 0) return null;
            string expectedName = System.Text.Encoding.ASCII.GetString(party, 0x06, nameLength);

            uint ctx = Ctx;
            if (ctx != 0)
            {
                uint flagp = Mem.Read32(ctx + 0x40);
                byte[] fb = flagp != 0 ? Mem.Read(flagp, 1) : null;
                if (fb != null && fb[0] != 0)
                {
                    uint cand = Mem.Read32(ctx + 0x3C);
                    byte[] cb = cand != 0 ? Mem.Read(cand, 0xB0) : null;
                    if (ValidPlayerStruct(cb, ownIdx, expectedMain, expectedSub, expectedServerId, expectedName))
                    {
                        _playerStruct = cand;
                        return cb;
                    }
                }
            }
            if (_playerStruct != 0)
            {
                byte[] cb = Mem.Read(_playerStruct, 0xB0);
                if (ValidPlayerStruct(cb, ownIdx, expectedMain, expectedSub, expectedServerId, expectedName)) return cb;
            }

            uint candidateAddress = _playerStruct;
            if (_scanCooldown <= 0)
            {
                uint found = Mem.ScanForU32(ownIdx, 4, (buf, p) =>
                {
                    // Scan for entity index at player+4, then validate the complete candidate.
                    if (p < 4) return false;
                    byte[] candidate = new byte[0xB0];
                    Array.Copy(buf, p - 4, candidate, 0, candidate.Length);
                    return ValidPlayerStruct(candidate, ownIdx, expectedMain, expectedSub, expectedServerId, expectedName);
                });
                if (found != 0) candidateAddress = found - 4;
                _scanCooldown = 10;
            }
            if (candidateAddress != 0)
            {
                byte[] cb = Mem.Read(candidateAddress, 0xB0);
                if (ValidPlayerStruct(cb, ownIdx, expectedMain, expectedSub, expectedServerId, expectedName))
                {
                    _playerStruct = candidateAddress;
                    return cb;
                }
            }
            _scanCooldown--;
            return null;
        }

        public uint PlayerStructAddress { get { return _playerStruct; } }
    }
}

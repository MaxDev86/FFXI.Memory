// Embedded spell/ability/item database. The data was extracted once from the
// original native EliteAPI.dll (tools/ResourceDump) and ships inside this
// assembly as the "resources.dat" manifest resource (gzip-compressed).
// Lookups return pointers to persistent native struct images so the wrapper's
// Marshal.PtrToStructure calls behave exactly like they did against the
// original DLL.
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Runtime.InteropServices;
using FFXI.Memory;

namespace FFXI.Memory.Engine
{
    internal static class Resources
    {
        private static bool _loaded;
        private static Dictionary<uint, EliteAPI.ISpell> _spellsById;
        private static Dictionary<string, EliteAPI.ISpell>[] _spellsByName;
        private static Dictionary<uint, EliteAPI.IAbility> _abilitiesById;
        private static Dictionary<uint, EliteAPI.IAbility> _abilitiesByTimerId;
        private static Dictionary<string, EliteAPI.IAbility>[] _abilitiesByName;
        private static Dictionary<uint, EliteAPI.IItem> _itemsById;
        private static Dictionary<string, EliteAPI.IItem>[] _itemsByName;

        private static readonly Dictionary<Type, IntPtr> _zeroedCache = new Dictionary<Type, IntPtr>();
        private static readonly Dictionary<object, IntPtr> _imageCache = new Dictionary<object, IntPtr>();
        private static readonly List<IntPtr> _allocs = new List<IntPtr>();

        private static string RStr(BinaryReader r)
        {
            short n = r.ReadInt16();
            if (n < 0) return null;
            return System.Text.Encoding.UTF8.GetString(r.ReadBytes(n));
        }

        private static string[] RStr3(BinaryReader r)
        {
            return new string[] { RStr(r), RStr(r), RStr(r) };
        }

        private static void EnsureLoaded()
        {
            if (_loaded) return;
            lock (_allocs)
            {
                if (_loaded) return;
                _spellsById = new Dictionary<uint, EliteAPI.ISpell>();
                _spellsByName = new Dictionary<string, EliteAPI.ISpell>[3];
                _abilitiesById = new Dictionary<uint, EliteAPI.IAbility>();
                _abilitiesByTimerId = new Dictionary<uint, EliteAPI.IAbility>();
                _abilitiesByName = new Dictionary<string, EliteAPI.IAbility>[3];
                _itemsById = new Dictionary<uint, EliteAPI.IItem>();
                _itemsByName = new Dictionary<string, EliteAPI.IItem>[3];
                for (int i = 0; i < 3; i++)
                {
                    _spellsByName[i] = new Dictionary<string, EliteAPI.ISpell>(StringComparer.OrdinalIgnoreCase);
                    _abilitiesByName[i] = new Dictionary<string, EliteAPI.IAbility>(StringComparer.OrdinalIgnoreCase);
                    _itemsByName[i] = new Dictionary<string, EliteAPI.IItem>(StringComparer.OrdinalIgnoreCase);
                }

                var asm = typeof(Resources).Assembly;
                using (Stream raw = asm.GetManifestResourceStream("resources.dat"))
                {
                    if (raw == null) { _loaded = true; return; } // data not embedded: lookups fall back to zeroed structs
                    using (var gz = new GZipStream(raw, CompressionMode.Decompress))
                    using (var r = new BinaryReader(gz))
                    {
                        if (r.ReadUInt32() != 0x53455245) { _loaded = true; return; }
                        r.ReadUInt32(); // version

                        int nsp = r.ReadInt32();
                        for (int i = 0; i < nsp; i++)
                        {
                            uint rid = r.ReadUInt32();
                            var s = new EliteAPI.ISpell();
                            s.Index = r.ReadUInt16(); s.MagicType = r.ReadUInt16(); s.Element = r.ReadUInt16();
                            s.ValidTargets = r.ReadUInt16(); s.Skill = r.ReadUInt16(); s.MPCost = r.ReadUInt16();
                            s.CastTime = r.ReadByte(); s.RecastDelay = r.ReadByte();
                            s.LevelRequired = new short[24];
                            for (int j = 0; j < 24; j++) s.LevelRequired[j] = r.ReadInt16();
                            s.ID = r.ReadUInt16(); s.ListIcon1 = r.ReadUInt16(); s.ListIcon2 = r.ReadUInt16();
                            s.Requirements = r.ReadByte(); s.Range = r.ReadByte();
                            s.Unknown0000 = r.ReadBytes(17);
                            s.EOE = r.ReadByte();
                            s.Name = RStr3(r); s.Description = RStr3(r);
                            _spellsById[rid] = s;
                            for (int j = 0; j < 3; j++)
                                if (!string.IsNullOrEmpty(s.Name[j]) && !_spellsByName[j].ContainsKey(s.Name[j]))
                                    _spellsByName[j][s.Name[j]] = s;
                        }

                        int nab = r.ReadInt32();
                        for (int i = 0; i < nab; i++)
                        {
                            uint rid = r.ReadUInt32();
                            var a = new EliteAPI.IAbility();
                            a.ID = r.ReadUInt16(); a.Type = r.ReadByte(); a.Element = r.ReadByte();
                            a.ListIconID = r.ReadUInt16(); a.MP = r.ReadUInt16(); a.TimerID = r.ReadUInt16();
                            a.ValidTargets = r.ReadUInt16(); a.TP = r.ReadInt16();
                            a.Unknown0000 = r.ReadByte(); a.MonsterLevel = r.ReadByte(); a.Range = (char)r.ReadSByte();
                            a.Unknown0001 = r.ReadBytes(30);
                            a.EOE = r.ReadByte();
                            a.Name = RStr3(r); a.Description = RStr3(r);
                            _abilitiesById[rid] = a;
                            if (!_abilitiesByTimerId.ContainsKey(a.TimerID))
                                _abilitiesByTimerId[a.TimerID] = a;
                            for (int j = 0; j < 3; j++)
                                if (!string.IsNullOrEmpty(a.Name[j]) && !_abilitiesByName[j].ContainsKey(a.Name[j]))
                                    _abilitiesByName[j][a.Name[j]] = a;
                        }

                        int nit = r.ReadInt32();
                        for (int i = 0; i < nit; i++)
                        {
                            uint rid = r.ReadUInt32();
                            var it = new EliteAPI.IItem();
                            it.ItemID = r.ReadUInt32(); it.Flags = r.ReadUInt16(); it.StackSize = r.ReadUInt16();
                            it.ItemType = r.ReadUInt16(); it.ResourceID = r.ReadUInt16(); it.ValidTargets = r.ReadUInt16();
                            it.Level = r.ReadUInt16(); it.Slots = r.ReadUInt16(); it.Races = r.ReadUInt16(); it.Jobs = r.ReadUInt32();
                            it.SuperiorLevel = r.ReadByte(); it.ShieldSize = r.ReadUInt16(); it.MaxCharges = r.ReadByte();
                            it.CastTime = r.ReadUInt16(); it.CastDelay = r.ReadUInt16(); it.RecastDelay = r.ReadUInt32();
                            it.ItemLevel = r.ReadUInt16(); it.Damage = r.ReadUInt16(); it.Delay = r.ReadUInt16(); it.DPS = r.ReadUInt16();
                            it.Skill = r.ReadByte(); it.JugSize = r.ReadByte(); it.InstinctCost = r.ReadUInt16();
                            it.MonipulatorID = r.ReadUInt16();
                            it.MonipulatorName = r.ReadBytes(32);
                            it.MonipulatorAbilities = new EliteAPI.MonAbility[16];
                            for (int j = 0; j < 16; j++)
                            {
                                var m = new EliteAPI.MonAbility();
                                m.Move = r.ReadUInt16(); m.Level = r.ReadByte(); m.Unknown0000 = r.ReadByte();
                                it.MonipulatorAbilities[j] = m;
                            }
                            it.PuppetSlot = r.ReadUInt16(); it.PuppetElements = r.ReadUInt32();
                            it.Name = RStr3(r); it.Description = RStr3(r);
                            it.LogNameSingular = RStr3(r); it.LogNamePlural = RStr3(r);
                            it.ImageSize = r.ReadUInt32(); it.ImageType = r.ReadByte();
                            it.ImageName = r.ReadBytes(16);
                            it.Bitmap = new byte[2424]; // placeholder BMP in the original; zeroed here
                            _itemsById[rid] = it;
                            for (int j = 0; j < 3; j++)
                                if (!string.IsNullOrEmpty(it.Name[j]) && !_itemsByName[j].ContainsKey(it.Name[j]))
                                    _itemsByName[j][it.Name[j]] = it;
                        }
                    }
                }
                _loaded = true;
            }
        }

        private static int Lang(int languageId)
        {
            return languageId >= 0 && languageId < 3 ? languageId : 0;
        }

        private static IntPtr Image(object rec, Type t)
        {
            lock (_allocs)
            {
                IntPtr p;
                if (_imageCache.TryGetValue(rec, out p)) return p;
                p = Marshal.AllocHGlobal(Marshal.SizeOf(t));
                Marshal.StructureToPtr(rec, p, false); // LPStr allocations intentionally kept (persistent cache)
                _imageCache[rec] = p;
                _allocs.Add(p);
                return p;
            }
        }

        private static IntPtr Zeroed(Type t)
        {
            lock (_allocs)
            {
                IntPtr p;
                if (_zeroedCache.TryGetValue(t, out p)) return p;
                int size = Marshal.SizeOf(t);
                p = Marshal.AllocHGlobal(size);
                Marshal.Copy(new byte[size], 0, p, size);
                _zeroedCache[t] = p;
                _allocs.Add(p);
                return p;
            }
        }

        public static IntPtr GetSpellById(uint id)
        {
            EnsureLoaded();
            EliteAPI.ISpell s;
            return _spellsById != null && _spellsById.TryGetValue(id, out s)
                ? Image(s, typeof(EliteAPI.ISpell)) : Zeroed(typeof(EliteAPI.ISpell));
        }

        public static IntPtr GetSpellByName(string name, int languageId)
        {
            EnsureLoaded();
            EliteAPI.ISpell s;
            return name != null && _spellsByName != null && _spellsByName[Lang(languageId)].TryGetValue(name, out s)
                ? Image(s, typeof(EliteAPI.ISpell)) : Zeroed(typeof(EliteAPI.ISpell));
        }

        public static IntPtr GetAbilityById(uint id)
        {
            EnsureLoaded();
            EliteAPI.IAbility a;
            return _abilitiesById != null && _abilitiesById.TryGetValue(id, out a)
                ? Image(a, typeof(EliteAPI.IAbility)) : Zeroed(typeof(EliteAPI.IAbility));
        }

        public static IntPtr GetAbilityByName(string name, int languageId)
        {
            EnsureLoaded();
            EliteAPI.IAbility a;
            return name != null && _abilitiesByName != null && _abilitiesByName[Lang(languageId)].TryGetValue(name, out a)
                ? Image(a, typeof(EliteAPI.IAbility)) : Zeroed(typeof(EliteAPI.IAbility));
        }

        public static IntPtr GetAbilityByTimerId(uint id)
        {
            EnsureLoaded();
            EliteAPI.IAbility a;
            return _abilitiesByTimerId != null && _abilitiesByTimerId.TryGetValue(id, out a)
                ? Image(a, typeof(EliteAPI.IAbility)) : Zeroed(typeof(EliteAPI.IAbility));
        }

        public static IntPtr GetItemById(uint id)
        {
            EnsureLoaded();
            EliteAPI.IItem it;
            return _itemsById != null && _itemsById.TryGetValue(id, out it)
                ? Image(it, typeof(EliteAPI.IItem)) : Zeroed(typeof(EliteAPI.IItem));
        }

        /// <summary>English item name, or an empty string when the item is not in the resources.</summary>
        public static string GetItemName(uint id)
        {
            EnsureLoaded();
            EliteAPI.IItem it;
            return _itemsById != null && _itemsById.TryGetValue(id, out it) && it.Name != null && it.Name.Length > 0
                ? it.Name[0] ?? string.Empty : string.Empty;
        }

        public static IntPtr GetItemByName(string name, int languageId)
        {
            EnsureLoaded();
            EliteAPI.IItem it;
            return name != null && _itemsByName != null && _itemsByName[Lang(languageId)].TryGetValue(name, out it)
                ? Image(it, typeof(EliteAPI.IItem)) : Zeroed(typeof(EliteAPI.IItem));
        }
    }
}

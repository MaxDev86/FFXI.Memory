using System;
using System.Linq;
using System.Runtime.InteropServices;

namespace FFXI.Memory
{
    public partial class EliteAPI
    {
        /// <summary>
        /// Provides read/write access to the local player character and account state.
        /// </summary>
        public class PlayerTools
        {
            private readonly IntPtr _instance;

            private readonly EliteAPI _api;

            /// <summary>
            /// Gets the local player's display name.
            /// </summary>
            public string Name
            {
                get
                {
                    return _api.Entity.GetLocalPlayer().Name;
                }
            }

            /// <summary>
            /// Gets the server id of the entity the local player is targeting.
            /// </summary>
            public uint TargetID
            {
                get
                {
                    return _api.Entity.GetLocalPlayer().TargetID;
                }
            }

            /// <summary>
            /// Gets the local player's own server-assigned entity id.
            /// </summary>
            public uint ServerID
            {
                get
                {
                    return _api.Entity.GetLocalPlayer().ServerID;
                }
            }

            /// <summary>
            /// Gets the local player's pet entity index (0..2303 in the client entity array).
            /// </summary>
            public ushort PetIndex
            {
                get
                {
                    return _api.Entity.GetLocalPlayer().PetIndex;
                }
            }

            /// <summary>
            /// Gets the <see cref="XiEntity"/> for the local player's pet.
            /// </summary>
            public XiEntity Pet
            {
                get
                {
                    return _api.Entity.GetEntity(PetIndex);
                }
            }

            /// <summary>
            /// Gets the local player's current state (idle, engaged, chocobo, fishing, etc.)
            /// as a typed <see cref="EntityStatus"/>, read from the player entity's live status field.
            /// Same source as <see cref="Status"/>, which exposes the raw value.
            /// </summary>
            public EntityStatus PlayerState
            {
                get
                {
                    return (EntityStatus)_api.Entity.GetLocalPlayer().Status;
                }
            }

            /// <summary>
            /// Gets or sets the local player's world X coordinate.
            /// </summary>
            public float X
            {
                get
                {
                    return _api.Entity.GetLocalPlayer().X;
                }
                set
                {
                    _api.Entity.SetEntityXPosition(_api.Entity.LocalPlayerIndex, value);
                }
            }

            /// <summary>
            /// Gets or sets the local player's world Y coordinate.
            /// </summary>
            public float Y
            {
                get
                {
                    return _api.Entity.GetLocalPlayer().Y;
                }
                set
                {
                    _api.Entity.SetEntityYPosition(_api.Entity.LocalPlayerIndex, value);
                }
            }

            /// <summary>
            /// Gets or sets the local player's world Z coordinate.
            /// </summary>
            public float Z
            {
                get
                {
                    return _api.Entity.GetLocalPlayer().Z;
                }
                set
                {
                    _api.Entity.SetEntityZPosition(_api.Entity.LocalPlayerIndex, value);
                }
            }

            /// <summary>
            /// Gets or sets the local player's heading (radians).
            /// </summary>
            public float H
            {
                get
                {
                    return _api.Entity.GetLocalPlayer().H;
                }
                set
                {
                    _api.Entity.SetEntityHPosition(_api.Entity.LocalPlayerIndex, value);
                }
            }

            /// <summary>
            /// Gets or sets the local player's game speed value.
            /// </summary>
            public float Speed
            {
                get
                {
                    return _api.Entity.GetLocalPlayer().Speed;
                }
                set
                {
                    _api.Entity.SetEntitySpeed(_api.Entity.LocalPlayerIndex, value);
                }
            }

            /// <summary>
            /// Gets or sets the local player's status flag word.
            /// </summary>
            public uint Status
            {
                get
                {
                    return _api.Entity.GetLocalPlayer().Status;
                }
                set
                {
                    _api.Entity.SetEntityStatus(_api.Entity.LocalPlayerIndex, value);
                }
            }

            /// <summary>
            /// Gets the local player's entity type byte.
            /// </summary>
            public byte Type
            {
                get
                {
                    return _api.Entity.GetLocalPlayer().Type;
                }
            }

            /// <summary>
            /// Gets the local player's spawn flags.
            /// </summary>
            public int SpawnFlags
            {
                get
                {
                    return _api.Entity.GetLocalPlayer().SpawnFlags;
                }
            }

            /// <summary>
            /// Gets or sets the local player's race id.
            /// </summary>
            public byte Race
            {
                get
                {
                    return _api.Entity.GetLocalPlayer().Race;
                }
                set
                {
                    _api.Entity.SetEntityRace(_api.Entity.LocalPlayerIndex, value);
                }
            }

            /// <summary>
            /// Gets or sets the local player's face model id.
            /// </summary>
            public ushort Face
            {
                get
                {
                    return _api.Entity.GetLocalPlayer().Face;
                }
                set
                {
                    _api.Entity.SetEntityFace(_api.Entity.LocalPlayerIndex, value);
                }
            }

            /// <summary>
            /// Gets or sets the local player's head equipment item id.
            /// </summary>
            public ushort Head
            {
                get
                {
                    return _api.Entity.GetLocalPlayer().Head;
                }
                set
                {
                    _api.Entity.SetEntityHead(_api.Entity.LocalPlayerIndex, value);
                }
            }

            /// <summary>
            /// Gets or sets the local player's body equipment item id.
            /// </summary>
            public ushort Body
            {
                get
                {
                    return _api.Entity.GetLocalPlayer().Body;
                }
                set
                {
                    _api.Entity.SetEntityBody(_api.Entity.LocalPlayerIndex, value);
                }
            }

            /// <summary>
            /// Gets or sets the local player's hands equipment item id.
            /// </summary>
            public ushort Hands
            {
                get
                {
                    return _api.Entity.GetLocalPlayer().Hands;
                }
                set
                {
                    _api.Entity.SetEntityHands(_api.Entity.LocalPlayerIndex, value);
                }
            }

            /// <summary>
            /// Gets or sets the local player's legs equipment item id.
            /// </summary>
            public ushort Legs
            {
                get
                {
                    return _api.Entity.GetLocalPlayer().Legs;
                }
                set
                {
                    _api.Entity.SetEntityLegs(_api.Entity.LocalPlayerIndex, value);
                }
            }

            /// <summary>
            /// Gets or sets the local player's feet equipment item id.
            /// </summary>
            public ushort Feet
            {
                get
                {
                    return _api.Entity.GetLocalPlayer().Feet;
                }
                set
                {
                    _api.Entity.SetEntityFeet(_api.Entity.LocalPlayerIndex, value);
                }
            }

            /// <summary>
            /// Gets or sets the local player's main weapon item id.
            /// </summary>
            public ushort Main
            {
                get
                {
                    return _api.Entity.GetLocalPlayer().Main;
                }
                set
                {
                    _api.Entity.SetEntityMain(_api.Entity.LocalPlayerIndex, value);
                }
            }

            /// <summary>
            /// Gets or sets the local player's sub weapon/shield item id.
            /// </summary>
            public ushort Sub
            {
                get
                {
                    return _api.Entity.GetLocalPlayer().Sub;
                }
                set
                {
                    _api.Entity.SetEntitySub(_api.Entity.LocalPlayerIndex, value);
                }
            }

            /// <summary>
            /// Gets or sets the local player's ranged weapon item id.
            /// </summary>
            public ushort Ranged
            {
                get
                {
                    return _api.Entity.GetLocalPlayer().Ranged;
                }
                set
                {
                    _api.Entity.SetEntityRanged(_api.Entity.LocalPlayerIndex, value);
                }
            }

            /// <summary>
            /// Gets or sets the local player's model scale.
            /// </summary>
            public float ModelSize
            {
                get
                {
                    return _api.Entity.GetLocalPlayer().ModelSize;
                }
                set
                {
                    _api.Entity.SetEntityModelSize(_api.Entity.LocalPlayerIndex, value);
                }
            }

            /// <summary>
            /// Gets or sets the local player's costume id.
            /// </summary>
            public ushort CostumeID
            {
                get
                {
                    return _api.Entity.GetLocalPlayer().CostumeID;
                }
                set
                {
                    _api.Entity.SetEntityCostumeId(_api.Entity.LocalPlayerIndex, value);
                }
            }

            /// <summary>
            /// Gets or sets render flag 0 for the local player.
            /// </summary>
            public uint Render0000
            {
                get
                {
                    return _api.Entity.GetLocalPlayer().Render0000;
                }
                set
                {
                    _api.Entity.SetEntityRenderFlag00(_api.Entity.LocalPlayerIndex, value);
                }
            }

            /// <summary>
            /// Gets or sets render flag 1 for the local player.
            /// </summary>
            public uint Render0001
            {
                get
                {
                    return _api.Entity.GetLocalPlayer().Render0001;
                }
                set
                {
                    _api.Entity.SetEntityRenderFlag01(_api.Entity.LocalPlayerIndex, value);
                }
            }

            /// <summary>
            /// Gets or sets render flag 2 for the local player.
            /// </summary>
            public uint Render0002
            {
                get
                {
                    return _api.Entity.GetLocalPlayer().Render0002;
                }
                set
                {
                    _api.Entity.SetEntityRenderFlag02(_api.Entity.LocalPlayerIndex, value);
                }
            }

            /// <summary>
            /// Gets or sets render flag 3 for the local player.
            /// </summary>
            public uint Render0003
            {
                get
                {
                    return _api.Entity.GetLocalPlayer().Render0003;
                }
                set
                {
                    _api.Entity.SetEntityRenderFlag03(_api.Entity.LocalPlayerIndex, value);
                }
            }

            /// <summary>
            /// Gets or sets render flag 4 for the local player.
            /// </summary>
            public uint Render0004
            {
                get
                {
                    return _api.Entity.GetLocalPlayer().Render0004;
                }
                set
                {
                    _api.Entity.SetEntityRenderFlag04(_api.Entity.LocalPlayerIndex, value);
                }
            }

            /// <summary>
            /// Gets the local player's current HP from the first party slot.
            /// </summary>
            public uint HP
            {
                get
                {
                    return _api.Party.GetPartyMember(0).CurrentHP;
                }
            }

            /// <summary>
            /// Gets the local player's current MP from the first party slot.
            /// </summary>
            public uint MP
            {
                get
                {
                    return _api.Party.GetPartyMember(0).CurrentMP;
                }
            }

            /// <summary>
            /// Gets the local player's current HP percentage (0..100) from the first party slot.
            /// </summary>
            public uint HPP
            {
                get
                {
                    return _api.Party.GetPartyMember(0).CurrentHPP;
                }
            }

            /// <summary>
            /// Gets the local player's current MP percentage (0..100) from the first party slot.
            /// </summary>
            public uint MPP
            {
                get
                {
                    return _api.Party.GetPartyMember(0).CurrentMPP;
                }
            }

            /// <summary>
            /// Gets the local player's current TP from the first party slot.
            /// </summary>
            public uint TP
            {
                get
                {
                    return _api.Party.GetPartyMember(0).CurrentTP;
                }
            }

            /// <summary>
            /// Gets the local player's maximum HP.
            /// </summary>
            public uint HPMax
            {
                get
                {
                    return RequirePlayerInfo().HPMax;
                }
            }

            /// <summary>
            /// Gets the local player's maximum MP.
            /// </summary>
            public uint MPMax
            {
                get
                {
                    return RequirePlayerInfo().MPMax;
                }
            }

            /// <summary>
            /// Gets the local player's main job id.
            /// </summary>
            public byte MainJob
            {
                get
                {
                    return RequirePlayerInfo().MainJob;
                }
            }

            /// <summary>
            /// Gets the local player's main job level.
            /// </summary>
            public byte MainJobLevel
            {
                get
                {
                    return RequirePlayerInfo().MainJobLevel;
                }
            }

            /// <summary>
            /// Gets the local player's sub job id.
            /// </summary>
            public byte SubJob
            {
                get
                {
                    return RequirePlayerInfo().SubJob;
                }
            }

            /// <summary>
            /// Gets the local player's sub job level.
            /// </summary>
            public byte SubJobLevel
            {
                get
                {
                    return RequirePlayerInfo().SubJobLevel;
                }
            }

            /// <summary>
            /// Gets the local player's current experience points toward the next level.
            /// </summary>
            public ushort ExpCurrent
            {
                get
                {
                    return RequirePlayerInfo().ExpCurrent;
                }
            }

            /// <summary>
            /// Gets the experience points needed for the local player to level.
            /// </summary>
            public ushort ExpNeeded
            {
                get
                {
                    return RequirePlayerInfo().ExpNeeded;
                }
            }

            /// <summary>
            /// Gets the local player's base stats.
            /// </summary>
            public PlayerStats Stats
            {
                get
                {
                    return RequirePlayerInfo().Stats;
                }
            }

            /// <summary>
            /// Gets the local player's equipment and ability stat modifiers.
            /// </summary>
            public PlayerStats StatsModifiers
            {
                get
                {
                    return RequirePlayerInfo().StatsModifiers;
                }
            }

            /// <summary>
            /// Gets the local player's attack value.
            /// </summary>
            public short Attack
            {
                get
                {
                    return RequirePlayerInfo().Attack;
                }
            }

            /// <summary>
            /// Gets the local player's defense value.
            /// </summary>
            public short Defense
            {
                get
                {
                    return RequirePlayerInfo().Defense;
                }
            }

            /// <summary>
            /// Gets the local player's elemental resistance and bonus values.
            /// </summary>
            public PlayerElements Elements
            {
                get
                {
                    return RequirePlayerInfo().Elements;
                }
            }

            /// <summary>
            /// Gets the local player's current title id.
            /// </summary>
            public ushort Title
            {
                get
                {
                    return RequirePlayerInfo().Title;
                }
            }

            /// <summary>
            /// Gets the local player's current rank.
            /// </summary>
            public ushort Rank
            {
                get
                {
                    return RequirePlayerInfo().Rank;
                }
            }

            /// <summary>
            /// Gets the local player's current rank points.
            /// </summary>
            public ushort RankPoints
            {
                get
                {
                    return RequirePlayerInfo().RankPoints;
                }
            }

            /// <summary>
            /// Gets the local player's nation id.
            /// </summary>
            public byte Nation
            {
                get
                {
                    return RequirePlayerInfo().Nation;
                }
            }

            /// <summary>
            /// Gets the local player's residence id.
            /// </summary>
            public byte Residence
            {
                get
                {
                    return RequirePlayerInfo().Residence;
                }
            }

            /// <summary>
            /// Gets the local player's homepoint id.
            /// </summary>
            public uint Homepoint
            {
                get
                {
                    return RequirePlayerInfo().Homepoint;
                }
            }

            /// <summary>
            /// Gets the local player's combat skill levels.
            /// </summary>
            public PlayerCombatSkills CombatSkills
            {
                get
                {
                    return RequirePlayerInfo().CombatSkills;
                }
            }

            /// <summary>
            /// Gets the local player's craft skill levels.
            /// </summary>
            public PlayerCraftSkills CraftSkills
            {
                get
                {
                    return RequirePlayerInfo().CraftSkills;
                }
            }

            /// <summary>
            /// Gets the local player's current limit points.
            /// </summary>
            public ushort LimitPoints
            {
                get
                {
                    return RequirePlayerInfo().LimitPoints;
                }
            }

            /// <summary>
            /// Gets the local player's remaining merit points.
            /// </summary>
            public byte MeritPoints
            {
                get
                {
                    return RequirePlayerInfo().MeritPoints;
                }
            }

            /// <summary>
            /// Gets the local player's limit mode flag.
            /// </summary>
            public byte LimitMode
            {
                get
                {
                    return RequirePlayerInfo().LimitMode;
                }
            }

            /// <summary>
            /// Gets the local player's active status effect ids (32 entries; 0x00FF indicates empty).
            /// </summary>
            public short[] Buffs
            {
                get
                {
                    return RequirePlayerInfo().Buffs;
                }
            }

            /// <summary>
            /// Reads the local player's active status effects and exact remaining times.
            /// Returns null when the client buff block is unavailable; an empty array is
            /// a valid empty buff list. Duplicate ids retain their independent timers.
            /// </summary>
            public BuffTimeRemaining[] GetBuffTimes()
            {
                return FFXI.Memory.Engine.Native.GetBuffTimes(_instance);
            }

            /// <summary>
            /// Gets the player's login state (0 = logged out, 2 = in game).
            /// </summary>
            public int LoginStatus
            {
                get
                {
                    return GetPlayerLoginStatus(_instance);
                }
            }

            /// <summary>
            /// Gets the master level (0-50) for a job id (1-22). The main job's master
            /// level raises the sub-job level cap beyond 49: cap = 49 + ML(main).
            /// </summary>
            public int GetMasterLevel(int jobId)
            {
                return EliteAPI.GetMasterLevel(_instance, jobId);
            }

            /// <summary>
            /// Reads one allocated merit rank for a job. Group II BRD indices include
            /// Nightingale = 0 and Troubadour = 1.
            /// </summary>
            /// <param name="jobId">Job id (1 = WAR .. 22 = RUN).</param>
            /// <param name="meritGroup">Merit group (1 or 2).</param>
            /// <param name="meritIndex">Zero-based merit index within the job's group.</param>
            /// <returns>The allocated rank, or 0 when unallocated, invalid, or unreadable.</returns>
            public int GetMeritRank(int jobId, int meritGroup, int meritIndex)
            {
                return EliteAPI.GetMeritRank(_instance, jobId, meritGroup, meritIndex);
            }

            /// <summary>
            /// Reads the level of every job: returns 24 bytes, index = job id
            /// (slot 0 unused, jobs 1..22), or <c>null</c> when the player struct
            /// is unreadable.
            /// </summary>
            public byte[] GetJobLevels()
            {
                byte[] buffer = new byte[24];
                return EliteAPI.GetJobLevels(_instance, buffer) ? buffer : null;
            }

            /// <summary>Gets the master level of the player's current main job.</summary>
            public int MainJobMasterLevel
            {
                get
                {
                    return EliteAPI.GetMasterLevel(_instance, MainJob);
                }
            }

            /// <summary>
            /// Exemplar points the current main job has into its current master level.
            /// Tracks the main job only and goes stale on a non-mastered main job —
            /// gate on 2100 spent job points. 0 when unreadable.
            /// </summary>
            public uint ExemplarPoints
            {
                get
                {
                    return EliteAPI.GetExemplarInfo(_instance, out uint current, out _) ? current : 0;
                }
            }

            /// <summary>
            /// Exemplar points the current main job needs for its next master level
            /// (at ML 50 this is the cap gauge). Same staleness caveat as
            /// <see cref="ExemplarPoints"/>. 0 when unreadable.
            /// </summary>
            public uint ExemplarPointsNeeded
            {
                get
                {
                    return EliteAPI.GetExemplarInfo(_instance, out _, out uint needed) ? needed : 0;
                }
            }

            /// <summary>
            /// Gets the local player's server-assigned character id from the party block.
            /// </summary>
            public int ServerId
            {
                get
                {
                    return GetPlayerServerId(_instance);
                }
            }

            /// <summary>
            /// Gets the camera view mode: 0 = third person, 1 = first person.
            /// Read from the client's own first-person flag; 0 when it cannot be read.
            /// Setting 1 switches to first person; other values are ignored. Read the value
            /// back to confirm, as nothing is written when the flag was not located.
            /// </summary>
            public int ViewMode
            {
                get
                {
                    return GetPlayerViewMode(_instance);
                }
                set
                {
                    SetPlayerViewMode(_instance, value);
                }
            }

            /// <summary>
            /// Gets the current zone id.
            /// </summary>
            public int ZoneId
            {
                get
                {
                    return GetPlayerZone(_instance);
                }
            }

            /// <summary>
            /// Gets the pet's current TP (0..3000). Returns 0 when no pet is out.
            /// </summary>
            public uint PetTP
            {
                get
                {
                    return GetPetTP(_instance);
                }
            }

            /// <summary>
            /// Initializes a new instance of the <see cref="PlayerTools"/> class.
            /// </summary>
            /// <param name="apiObject">The native API instance handle.</param>
            /// <param name="api">The owning <see cref="EliteAPI"/> wrapper.</param>
            public PlayerTools(IntPtr apiObject, EliteAPI api)
            {
                _instance = apiObject;
                _api = api;
            }

            private PlayerInfo RequirePlayerInfo()
            {
                PlayerInfo info = GetPlayerInfo();
                if (info == null)
                {
                    throw new InvalidOperationException("The local player record is temporarily unreadable.");
                }

                return info;
            }

            /// <summary>
            /// Reads the full <see cref="PlayerInfo"/> struct from game memory.
            /// </summary>
            /// <returns>A populated <see cref="PlayerInfo"/>, or null when the player record is unreadable.</returns>
            public PlayerInfo GetPlayerInfo()
            {
                byte[] array = new byte[Marshal.SizeOf(typeof(PlayerInfo))];
                if (!EliteAPI.GetPlayerInfo(_instance, array))
                {
                    return null;
                }

                IntPtr intPtr = Marshal.AllocHGlobal(array.Length);
                try
                {
                    Marshal.Copy(array, 0, intPtr, array.Length);
                    return (PlayerInfo)Marshal.PtrToStructure(intPtr, typeof(PlayerInfo));
                }
                finally
                {
                    Marshal.FreeHGlobal(intPtr);
                }
            }

            /// <summary>
            /// Reads the job-point record for the specified job.
            /// </summary>
            /// <param name="jobId">Job id (1..22).</param>
            /// <returns>The job-point record, or <c>null</c> if the read fails.</returns>
            public PlayerJobPoints GetJobPoints(int jobId)
            {
                try
                {
                    byte[] array = new byte[Marshal.SizeOf(typeof(PlayerJobPoints))];
                    EliteAPI.GetJobPoints(_instance, jobId, array);
                    IntPtr intPtr = Marshal.AllocHGlobal(array.Length);
                    Marshal.Copy(array, 0, intPtr, array.Length);
                    PlayerJobPoints result = (PlayerJobPoints)Marshal.PtrToStructure(intPtr, typeof(PlayerJobPoints));
                    Marshal.FreeHGlobal(intPtr);
                    return result;
                }
                catch
                {
                    return null;
                }
            }

            /// <summary>
            /// Gets the indices of blue magic spells currently set, one byte per slot as (spell id - 512), zero-padded.
            /// Returns all zeros when the player is not on blue mage main job.
            /// </summary>
            /// <returns>A 20-byte array.</returns>
            public byte[] GetSetBlueMagicSpells()
            {
                byte[] array = new byte[20];
                EliteAPI.GetSetBlueMagicSpells(_instance, array);
                return array;
            }

            /// <summary>
            /// Determines whether the specified blue magic spell is set.
            /// </summary>
            /// <param name="spellId">The spell id.</param>
            /// <returns><c>true</c> if the spell is set; otherwise, <c>false</c>.</returns>
            public bool HasBlueMagicSpellSet(int spellId)
            {
                byte[] setBlueMagicSpells = GetSetBlueMagicSpells();
                int spell = spellId - 512;
                return setBlueMagicSpells.Any((byte s) => s == spell);
            }

            /// <summary>
            /// Determines whether the player has the specified key item.
            /// </summary>
            /// <param name="id">The key item id.</param>
            /// <returns><c>true</c> if the key item is owned; otherwise, <c>false</c>.</returns>
            public bool HasKeyItem(uint id)
            {
                return EliteAPI.HasKeyItem(_instance, id);
            }

            /// <summary>
            /// Determines whether the player has learned the specified ability.
            /// </summary>
            /// <param name="id">Job ability number as used by Windower, or the resource id (number + 512).</param>
            /// <returns><c>true</c> if the ability is learned; otherwise, <c>false</c>.</returns>
            public bool HasAbility(uint id)
            {
                return EliteAPI.HasAbility(_instance, id);
            }

            /// <summary>
            /// Determines whether the player has learned the specified spell.
            /// </summary>
            /// <param name="id">The spell id.</param>
            /// <returns><c>true</c> if the spell is learned; otherwise, <c>false</c>.</returns>
            public bool HasSpell(uint id)
            {
                return EliteAPI.HasSpell(_instance, id);
            }

            /// <summary>
            /// Determines whether the current jobs have the specified trait.
            /// </summary>
            /// <param name="id">Trait number (0..511), or the native id (number + 1536).</param>
            /// <returns><c>true</c> if the trait is active; otherwise, <c>false</c>.</returns>
            public bool HasTrait(uint id)
            {
                return EliteAPI.HasTrait(_instance, id);
            }

            /// <summary>
            /// Determines whether the specified blood pact or Ready move is available now. Other pet commands, such as Deploy
            /// or Fight, are job abilities: use <see cref="HasAbility"/>.
            /// </summary>
            /// <param name="id">Number (0..511), which is the Windower id minus 512, or the native id (number + 1024).</param>
            /// <returns><c>true</c> if the command is available; otherwise, <c>false</c>.</returns>
            public bool HasPetCommand(uint id)
            {
                return EliteAPI.HasPetCommand(_instance, id);
            }

            /// <summary>
            /// Determines whether the specified weapon skill is available with the current jobs and weapon.
            /// </summary>
            /// <param name="id">The weapon skill id.</param>
            /// <returns><c>true</c> if the weapon skill is learned; otherwise, <c>false</c>.</returns>
            public bool HasWeaponSkill(uint id)
            {
                return EliteAPI.HasWeaponSkill(_instance, id);
            }
        }
    }
}

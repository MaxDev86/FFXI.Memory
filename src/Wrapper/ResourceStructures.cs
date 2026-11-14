using System.Runtime.InteropServices;

namespace FFXI.Memory
{
    /// <summary>
    /// Top-level API instance (partial declaration). See EliteAPI.cs for the main class documentation.
    /// </summary>
    public partial class EliteAPI
    {
        /// <summary>
        /// Resource ability entry returned by the embedded resource database.
        /// </summary>
        [StructLayout(LayoutKind.Sequential)]
        public class IAbility
        {
            /// <summary>
            /// Ability id.
            /// </summary>
            public ushort ID;

            /// <summary>
            /// Ability category type.
            /// </summary>
            public byte Type;

            /// <summary>
            /// Element associated with this ability.
            /// </summary>
            public byte Element;

            /// <summary>
            /// Icon id used in the ability list UI.
            /// </summary>
            public ushort ListIconID;

            /// <summary>
            /// MP cost to use this ability.
            /// </summary>
            public ushort MP;

            /// <summary>
            /// Recast timer id.
            /// </summary>
            public ushort TimerID;

            /// <summary>
            /// Bitmask of valid target types.
            /// </summary>
            public ushort ValidTargets;

            /// <summary>
            /// TP cost to use this ability.
            /// </summary>
            public short TP;

            /// <summary>
            /// Unknown byte.
            /// </summary>
            public byte Unknown0000;

            /// <summary>
            /// Monster level required for this ability.
            /// </summary>
            public byte MonsterLevel;

            /// <summary>
            /// Range of this ability.
            /// </summary>
            public char Range;

            /// <summary>
            /// Unknown padding bytes.
            /// </summary>
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 30)]
            public byte[] Unknown0001;

            /// <summary>
            /// Unknown byte labeled EOE.
            /// </summary>
            public byte EOE;

            /// <summary>
            /// Ability name in three languages.
            /// </summary>
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3, ArraySubType = UnmanagedType.LPStr)]
            public string[] Name;

            /// <summary>
            /// Ability description in three languages.
            /// </summary>
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3, ArraySubType = UnmanagedType.LPStr)]
            public string[] Description;
        }

        /// <summary>
        /// Resource spell entry returned by the embedded resource database.
        /// </summary>
        [StructLayout(LayoutKind.Sequential)]
        public class ISpell
        {
            /// <summary>
            /// The real spell id — key for the known-spell bitmask (HasSpell) and the
            /// recast array (GetSpellRecast). Matches Windower's spells.lua id.
            /// </summary>
            public ushort Index;

            /// <summary>
            /// Magic type id (white magic, black magic, etc.).
            /// </summary>
            public ushort MagicType;

            /// <summary>
            /// Element associated with this spell.
            /// </summary>
            public ushort Element;

            /// <summary>
            /// Bitmask of valid target types.
            /// </summary>
            public ushort ValidTargets;

            /// <summary>
            /// Magic skill id required to cast this spell.
            /// </summary>
            public ushort Skill;

            /// <summary>
            /// MP cost to cast this spell.
            /// </summary>
            public ushort MPCost;

            /// <summary>
            /// Cast time.
            /// </summary>
            public byte CastTime;

            /// <summary>
            /// Recast delay.
            /// </summary>
            public byte RecastDelay;

            /// <summary>
            /// Required job levels. 24 entries (main and sub job level pairs).
            /// </summary>
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 24)]
            public short[] LevelRequired;

            /// <summary>
            /// Spell-list id — a SECOND identifier that differs from <see cref="Index"/> for
            /// songs (e.g. Valor Minuet V: Index 398, ID 763). Do NOT use for HasSpell or
            /// recast lookups; those are keyed by <see cref="Index"/>.
            /// </summary>
            public ushort ID;

            /// <summary>
            /// First list icon id.
            /// </summary>
            public ushort ListIcon1;

            /// <summary>
            /// Second list icon id.
            /// </summary>
            public ushort ListIcon2;

            /// <summary>
            /// Spell requirement flags.
            /// </summary>
            public byte Requirements;

            /// <summary>
            /// Range of this spell.
            /// </summary>
            public byte Range;

            /// <summary>
            /// Unknown padding bytes.
            /// </summary>
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 17)]
            public byte[] Unknown0000;

            /// <summary>
            /// Unknown byte labeled EOE.
            /// </summary>
            public byte EOE;

            /// <summary>
            /// Spell name in three languages.
            /// </summary>
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3, ArraySubType = UnmanagedType.LPStr)]
            public string[] Name;

            /// <summary>
            /// Spell description in three languages.
            /// </summary>
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3, ArraySubType = UnmanagedType.LPStr)]
            public string[] Description;
        }

        /// <summary>
        /// Monipulator ability entry embedded in an item resource.
        /// </summary>
        public struct MonAbility
        {
            /// <summary>
            /// Monipulator move id.
            /// </summary>
            public ushort Move;

            /// <summary>
            /// Level at which the move is available.
            /// </summary>
            public byte Level;

            /// <summary>
            /// Unknown byte.
            /// </summary>
            public byte Unknown0000;
        }

        /// <summary>
        /// Resource item entry returned by the embedded resource database.
        /// </summary>
        [StructLayout(LayoutKind.Sequential)]
        public class IItem
        {
            /// <summary>
            /// Item id.
            /// </summary>
            public uint ItemID;

            /// <summary>
            /// Item flags bitmask.
            /// </summary>
            public ushort Flags;

            /// <summary>
            /// Maximum stack size.
            /// </summary>
            public ushort StackSize;

            /// <summary>
            /// Item type category.
            /// </summary>
            public ushort ItemType;

            /// <summary>
            /// Resource id used for additional lookups.
            /// </summary>
            public ushort ResourceID;

            /// <summary>
            /// Bitmask of valid target types.
            /// </summary>
            public ushort ValidTargets;

            /// <summary>
            /// Level requirement to equip or use this item.
            /// </summary>
            public ushort Level;

            /// <summary>
            /// Equipment slot bitmask.
            /// </summary>
            public ushort Slots;

            /// <summary>
            /// Race bitmask indicating which races can equip this item.
            /// </summary>
            public ushort Races;

            /// <summary>
            /// Job bitmask indicating which jobs can equip this item.
            /// </summary>
            public uint Jobs;

            /// <summary>
            /// Superior equipment level.
            /// </summary>
            public byte SuperiorLevel;

            /// <summary>
            /// Shield size for shield items.
            /// </summary>
            public ushort ShieldSize;

            /// <summary>
            /// Maximum number of charges for usable items.
            /// </summary>
            public byte MaxCharges;

            /// <summary>
            /// Cast time.
            /// </summary>
            public ushort CastTime;

            /// <summary>
            /// Cast delay.
            /// </summary>
            public ushort CastDelay;

            /// <summary>
            /// Recast delay.
            /// </summary>
            public uint RecastDelay;

            /// <summary>
            /// Item level.
            /// </summary>
            public ushort ItemLevel;

            /// <summary>
            /// Base damage for weapons.
            /// </summary>
            public ushort Damage;

            /// <summary>
            /// Weapon delay.
            /// </summary>
            public ushort Delay;

            /// <summary>
            /// Damage per second value.
            /// </summary>
            public ushort DPS;

            /// <summary>
            /// Combat or craft skill id associated with this item.
            /// </summary>
            public byte Skill;

            /// <summary>
            /// Jug size for beastmaster jug pets.
            /// </summary>
            public byte JugSize;

            /// <summary>
            /// Monipulator instinct cost.
            /// </summary>
            public ushort InstinctCost;

            /// <summary>
            /// Monipulator id for monipulator items.
            /// </summary>
            public ushort MonipulatorID;

            /// <summary>
            /// Monipulator name bytes.
            /// </summary>
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
            public byte[] MonipulatorName;

            /// <summary>
            /// Monipulator abilities available from this item.
            /// </summary>
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 16, ArraySubType = UnmanagedType.Struct)]
            public MonAbility[] MonipulatorAbilities;

            /// <summary>
            /// Automaton puppet slot.
            /// </summary>
            public ushort PuppetSlot;

            /// <summary>
            /// Automaton element affinity bitmask.
            /// </summary>
            public uint PuppetElements;

            /// <summary>
            /// Item name in three languages.
            /// </summary>
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3, ArraySubType = UnmanagedType.LPStr)]
            public string[] Name;

            /// <summary>
            /// Item description in three languages.
            /// </summary>
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3, ArraySubType = UnmanagedType.LPStr)]
            public string[] Description;

            /// <summary>
            /// Singular log name in three languages.
            /// </summary>
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3, ArraySubType = UnmanagedType.LPStr)]
            public string[] LogNameSingular;

            /// <summary>
            /// Plural log name in three languages.
            /// </summary>
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3, ArraySubType = UnmanagedType.LPStr)]
            public string[] LogNamePlural;

            /// <summary>
            /// Size of the item image data.
            /// </summary>
            public uint ImageSize;

            /// <summary>
            /// Type of the item image.
            /// </summary>
            public byte ImageType;

            /// <summary>
            /// Item image name bytes.
            /// </summary>
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
            public byte[] ImageName;

            /// <summary>
            /// Item bitmap bytes.
            /// </summary>
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2424)]
            public byte[] Bitmap;
        }
    }
}

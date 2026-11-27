using System.Runtime.InteropServices;

namespace FFXI.Memory
{
    public partial class EliteAPI
    {
        /// <summary>
        /// A raw entity record as returned by <see cref="EliteAPI.GetEntity"/>.
        /// </summary>
        [StructLayout(LayoutKind.Sequential)]
        public class EntityEntry
        {
            /// <summary>
            /// Server id of the entity this entry is targeting.
            /// </summary>
            public uint TargetID;

            /// <summary>
            /// Server-assigned entity id.
            /// </summary>
            public uint ServerID;

            /// <summary>
            /// Server id of the entity that has claim on this entity.
            /// </summary>
            public uint ClaimID;

            /// <summary>
            /// Entity index of the targeter (source offset 0x1F8).
            /// </summary>
            public ushort TargetingIndex;

            /// <summary>
            /// Display name, up to 24 characters plus a null terminator.
            /// </summary>
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 25)]
            public string Name;

            /// <summary>
            /// Current HP percentage (0..100).
            /// </summary>
            public byte HealthPercent;

            /// <summary>
            /// Current MP percentage (0..100). Often junk for player characters.
            /// </summary>
            public byte ManaPercent;

            /// <summary>
            /// World X coordinate.
            /// </summary>
            public float X;

            /// <summary>
            /// World Y coordinate.
            /// </summary>
            public float Y;

            /// <summary>
            /// World Z coordinate.
            /// </summary>
            public float Z;

            /// <summary>
            /// Heading in radians. The ground plane is X/Z (Y is height); a facing
            /// bearing from point A to point B is -atan2(Bz-Az, Bx-Ax)
            /// (live-calibrated from movement vectors on the current client).
            /// </summary>
            public float H;

            /// <summary>
            /// Distance to this entity from the local player.
            /// </summary>
            public float Distance;

            /// <summary>
            /// Movement speed value.
            /// </summary>
            public float Speed;

            /// <summary>
            /// Animation-related speed value.
            /// </summary>
            public float SpeedAnimation;

            /// <summary>
            /// Entity status dword (source offset 0x16C). For mobs, live-verified:
            /// 0 = idle, 1 = engaged, 2 = dormant/inactive, 3 = dead (corpse lingers
            /// with a valid ServerID for seconds after death — always check this or
            /// HealthPercent before treating an entity as a valid target).
            /// </summary>
            public uint Status;

            /// <summary>
            /// Warp/movement pointer value (source offset 0xA0).
            /// </summary>
            public uint WarpPointer;

            /// <summary>
            /// Server id of the owner when this entity is the local player's verified pet; otherwise zero.
            /// </summary>
            public uint PetOwnerID;

            /// <summary>
            /// Pet entity index (0..2303 in the client entity array).
            /// </summary>
            public ushort PetIndex;

            /// <summary>
            /// Entity type byte.
            /// </summary>
            public byte Type;

            /// <summary>
            /// Spawn flags.
            /// </summary>
            public int SpawnFlags;

            /// <summary>
            /// Race id.
            /// </summary>
            public byte Race;

            /// <summary>
            /// Face model id.
            /// </summary>
            public ushort Face;

            /// <summary>
            /// Head equipment item id.
            /// </summary>
            public ushort Head;

            /// <summary>
            /// Body equipment item id.
            /// </summary>
            public ushort Body;

            /// <summary>
            /// Hands equipment item id.
            /// </summary>
            public ushort Hands;

            /// <summary>
            /// Legs equipment item id.
            /// </summary>
            public ushort Legs;

            /// <summary>
            /// Feet equipment item id.
            /// </summary>
            public ushort Feet;

            /// <summary>
            /// Main weapon item id.
            /// </summary>
            public ushort Main;

            /// <summary>
            /// Sub weapon/shield item id.
            /// </summary>
            public ushort Sub;

            /// <summary>
            /// Ranged weapon item id.
            /// </summary>
            public ushort Ranged;

            /// <summary>
            /// Model scale.
            /// </summary>
            public float ModelSize;

            /// <summary>
            /// Costume id.
            /// </summary>
            public ushort CostumeID;

            /// <summary>
            /// Render flag 0.
            /// </summary>
            public uint Render0000;

            /// <summary>
            /// Render flag 1.
            /// </summary>
            public uint Render0001;

            /// <summary>
            /// Render flag 2.
            /// </summary>
            public uint Render0002;

            /// <summary>
            /// Render flag 3.
            /// </summary>
            public uint Render0003;

            /// <summary>
            /// Render flag 4.
            /// </summary>
            public uint Render0004;

            /// <summary>
            /// Action timer 1.
            /// </summary>
            public ushort ActionTimer1;

            /// <summary>
            /// Action timer 2.
            /// </summary>
            public ushort ActionTimer2;

            /// <summary>
            /// Fishing timer.
            /// </summary>
            public ushort FishingTimer;

            /// <summary>
            /// Animation state bytes.
            /// </summary>
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 40)]
            public byte[] Animations;
        }

        /// <summary>
        /// An item record from an inventory container.
        /// </summary>
        [StructLayout(LayoutKind.Sequential)]
        public class InventoryItem
        {
            /// <summary>
            /// Item id.
            /// </summary>
            public ushort Id;

            /// <summary>
            /// Item index within its container.
            /// </summary>
            public ushort Index;

            /// <summary>
            /// Stack count or charge count.
            /// </summary>
            public uint Count;

            /// <summary>
            /// Item flags.
            /// </summary>
            public uint Flag;

            /// <summary>
            /// Bazaar or shop price.
            /// </summary>
            public uint Price;

            /// <summary>
            /// Augment/extra data bytes.
            /// </summary>
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 28)]
            public byte[] Extra;
        }

        /// <summary>
        /// The seven base character attributes.
        /// </summary>
        [StructLayout(LayoutKind.Sequential)]
        public class PlayerStats
        {
            /// <summary>
            /// Strength.
            /// </summary>
            public short Strength;

            /// <summary>
            /// Dexterity.
            /// </summary>
            public short Dexterity;

            /// <summary>
            /// Vitality.
            /// </summary>
            public short Vitality;

            /// <summary>
            /// Agility.
            /// </summary>
            public short Agility;

            /// <summary>
            /// Intelligence.
            /// </summary>
            public short Intelligence;

            /// <summary>
            /// Mind.
            /// </summary>
            public short Mind;

            /// <summary>
            /// Charisma.
            /// </summary>
            public short Charisma;
        }

        /// <summary>
        /// Elemental resistance and bonus values.
        /// </summary>
        [StructLayout(LayoutKind.Sequential)]
        public class PlayerElements
        {
            /// <summary>
            /// Fire.
            /// </summary>
            public short Fire;

            /// <summary>
            /// Ice.
            /// </summary>
            public short Ice;

            /// <summary>
            /// Wind.
            /// </summary>
            public short Wind;

            /// <summary>
            /// Earth.
            /// </summary>
            public short Earth;

            /// <summary>
            /// Lightning.
            /// </summary>
            public short Lightning;

            /// <summary>
            /// Water.
            /// </summary>
            public short Water;

            /// <summary>
            /// Light.
            /// </summary>
            public short Light;

            /// <summary>
            /// Dark.
            /// </summary>
            public short Dark;
        }

        /// <summary>
        /// A packed combat skill value with decoded accessors.
        /// </summary>
        [StructLayout(LayoutKind.Sequential)]
        public class PlayerCombatSkill
        {
            /// <summary>
            /// Raw packed skill word.
            /// </summary>
            public ushort RawSkill;

            /// <summary>
            /// Gets the skill level (bits 0..14 of <see cref="RawSkill"/>).
            /// </summary>
            public ushort Skill
            {
                get
                {
                    return (ushort)(RawSkill & 0x7FFF);
                }
            }

            /// <summary>
            /// Gets a value indicating whether the skill is capped (bit 15 of <see cref="RawSkill"/>).
            /// </summary>
            public bool Capped
            {
                get
                {
                    return (RawSkill & 0x8000) != 0;
                }
            }
        }

        /// <summary>
        /// Collection of combat skill levels.
        /// </summary>
        [StructLayout(LayoutKind.Sequential)]
        public class PlayerCombatSkills
        {
            /// <summary>
            /// Unknown combat skill slot.
            /// </summary>
            public PlayerCombatSkill Unknown;

            /// <summary>
            /// Hand-to-Hand skill level.
            /// </summary>
            public PlayerCombatSkill HandToHand;

            /// <summary>
            /// Dagger skill level.
            /// </summary>
            public PlayerCombatSkill Dagger;

            /// <summary>
            /// Sword skill level.
            /// </summary>
            public PlayerCombatSkill Sword;

            /// <summary>
            /// Great Sword skill level.
            /// </summary>
            public PlayerCombatSkill GreatSword;

            /// <summary>
            /// Axe skill level.
            /// </summary>
            public PlayerCombatSkill Axe;

            /// <summary>
            /// Great Axe skill level.
            /// </summary>
            public PlayerCombatSkill GreatAxe;

            /// <summary>
            /// Scythe skill level.
            /// </summary>
            public PlayerCombatSkill Scythe;

            /// <summary>
            /// Polearm skill level.
            /// </summary>
            public PlayerCombatSkill Polearm;

            /// <summary>
            /// Katana skill level.
            /// </summary>
            public PlayerCombatSkill Katana;

            /// <summary>
            /// Great Katana skill level.
            /// </summary>
            public PlayerCombatSkill GreatKatana;

            /// <summary>
            /// Club skill level.
            /// </summary>
            public PlayerCombatSkill Club;

            /// <summary>
            /// Staff skill level.
            /// </summary>
            public PlayerCombatSkill Staff;

            /// <summary>
            /// Unused combat skill slot.
            /// </summary>
            public PlayerCombatSkill Unused0000;

            /// <summary>
            /// Unused combat skill slot.
            /// </summary>
            public PlayerCombatSkill Unused0001;

            /// <summary>
            /// Unused combat skill slot.
            /// </summary>
            public PlayerCombatSkill Unused0002;

            /// <summary>
            /// Unused combat skill slot.
            /// </summary>
            public PlayerCombatSkill Unused0003;

            /// <summary>
            /// Unused combat skill slot.
            /// </summary>
            public PlayerCombatSkill Unused0004;

            /// <summary>
            /// Unused combat skill slot.
            /// </summary>
            public PlayerCombatSkill Unused0005;

            /// <summary>
            /// Unused combat skill slot.
            /// </summary>
            public PlayerCombatSkill Unused0006;

            /// <summary>
            /// Unused combat skill slot.
            /// </summary>
            public PlayerCombatSkill Unused0007;

            /// <summary>
            /// Unused combat skill slot.
            /// </summary>
            public PlayerCombatSkill Unused0008;

            /// <summary>
            /// Unused combat skill slot.
            /// </summary>
            public PlayerCombatSkill Unused0009;

            /// <summary>
            /// Unused combat skill slot.
            /// </summary>
            public PlayerCombatSkill Unused0010;

            /// <summary>
            /// Unused combat skill slot.
            /// </summary>
            public PlayerCombatSkill Unused0011;

            /// <summary>
            /// Archery skill level.
            /// </summary>
            public PlayerCombatSkill Archery;

            /// <summary>
            /// Marksmanship skill level.
            /// </summary>
            public PlayerCombatSkill Marksmanship;

            /// <summary>
            /// Throwing skill level.
            /// </summary>
            public PlayerCombatSkill Throwing;

            /// <summary>
            /// Guarding skill level.
            /// </summary>
            public PlayerCombatSkill Guarding;

            /// <summary>
            /// Evasion skill level.
            /// </summary>
            public PlayerCombatSkill Evasion;

            /// <summary>
            /// Shield skill level.
            /// </summary>
            public PlayerCombatSkill Shield;

            /// <summary>
            /// Parrying skill level.
            /// </summary>
            public PlayerCombatSkill Parrying;

            /// <summary>
            /// Divine magic skill level.
            /// </summary>
            public PlayerCombatSkill Divine;

            /// <summary>
            /// Healing magic skill level.
            /// </summary>
            public PlayerCombatSkill Healing;

            /// <summary>
            /// Enhancing magic skill level.
            /// </summary>
            public PlayerCombatSkill Enhancing;

            /// <summary>
            /// Enfeebling magic skill level.
            /// </summary>
            public PlayerCombatSkill Enfeebling;

            /// <summary>
            /// Elemental magic skill level.
            /// </summary>
            public PlayerCombatSkill Elemental;

            /// <summary>
            /// Dark magic skill level.
            /// </summary>
            public PlayerCombatSkill Dark;

            /// <summary>
            /// Summoning magic skill level.
            /// </summary>
            public PlayerCombatSkill Summon;

            /// <summary>
            /// Ninjutsu skill level.
            /// </summary>
            public PlayerCombatSkill Ninjitsu;

            /// <summary>
            /// Singing skill level.
            /// </summary>
            public PlayerCombatSkill Singing;

            /// <summary>
            /// String instrument skill level.
            /// </summary>
            public PlayerCombatSkill String;

            /// <summary>
            /// Wind instrument skill level.
            /// </summary>
            public PlayerCombatSkill Wind;

            /// <summary>
            /// Blue Magic skill level.
            /// </summary>
            public PlayerCombatSkill BlueMagic;

            /// <summary>
            /// Unused combat skill slot.
            /// </summary>
            public PlayerCombatSkill Unused0012;

            /// <summary>
            /// Unused combat skill slot.
            /// </summary>
            public PlayerCombatSkill Unused0013;

            /// <summary>
            /// Unused combat skill slot.
            /// </summary>
            public PlayerCombatSkill Unused0014;

            /// <summary>
            /// Unused combat skill slot.
            /// </summary>
            public PlayerCombatSkill Unused0015;
        }

        /// <summary>
        /// A packed craft skill value with decoded accessors.
        /// </summary>
        [StructLayout(LayoutKind.Sequential)]
        public class PlayerCraftSkill
        {
            /// <summary>
            /// Raw packed craft skill word.
            /// </summary>
            public ushort RawSkill;

            /// <summary>
            /// Gets a value indicating whether the craft skill is capped (bit 15 of <see cref="RawSkill"/>).
            /// </summary>
            public bool Capped
            {
                get
                {
                    return (RawSkill & 0x8000) != 0;
                }
            }

            /// <summary>
            /// Gets the craft rank id (bits 0..4 of <see cref="RawSkill"/>).
            /// </summary>
            public ushort Rank
            {
                get
                {
                    return (ushort)(RawSkill & 0x1F);
                }
            }

            /// <summary>
            /// Gets the craft skill level (bits 5..12 of <see cref="RawSkill"/>).
            /// </summary>
            public ushort Skill
            {
                get
                {
                    return (ushort)((RawSkill & 0x1FE0) >> 5);
                }
            }
        }

        /// <summary>
        /// Collection of craft skill levels.
        /// </summary>
        [StructLayout(LayoutKind.Sequential)]
        public class PlayerCraftSkills
        {
            /// <summary>
            /// Fishing skill level.
            /// </summary>
            public PlayerCraftSkill Fishing;

            /// <summary>
            /// Woodworking skill level.
            /// </summary>
            public PlayerCraftSkill Woodworking;

            /// <summary>
            /// Smithing skill level.
            /// </summary>
            public PlayerCraftSkill Smithing;

            /// <summary>
            /// Goldsmithing skill level.
            /// </summary>
            public PlayerCraftSkill Goldsmithing;

            /// <summary>
            /// Clothcraft skill level.
            /// </summary>
            public PlayerCraftSkill Clothcraft;

            /// <summary>
            /// Leathercraft skill level.
            /// </summary>
            public PlayerCraftSkill Leathercraft;

            /// <summary>
            /// Bonecraft skill level.
            /// </summary>
            public PlayerCraftSkill Bonecraft;

            /// <summary>
            /// Alchemy skill level.
            /// </summary>
            public PlayerCraftSkill Alchemy;

            /// <summary>
            /// Cooking skill level.
            /// </summary>
            public PlayerCraftSkill Cooking;

            /// <summary>
            /// Synergy skill level.
            /// </summary>
            public PlayerCraftSkill Synergy;

            /// <summary>
            /// Riding skill level.
            /// </summary>
            public PlayerCraftSkill Riding;

            /// <summary>
            /// Unused craft skill slot.
            /// </summary>
            public PlayerCraftSkill Unused0000;

            /// <summary>
            /// Unused craft skill slot.
            /// </summary>
            public PlayerCraftSkill Unused0001;

            /// <summary>
            /// Unused craft skill slot.
            /// </summary>
            public PlayerCraftSkill Unused0002;

            /// <summary>
            /// Unused craft skill slot.
            /// </summary>
            public PlayerCraftSkill Unused0003;
        }

        /// <summary>
        /// Complete player character information.
        /// </summary>
        [StructLayout(LayoutKind.Sequential)]
        public class PlayerInfo
        {
            /// <summary>
            /// Maximum HP.
            /// </summary>
            public uint HPMax;

            /// <summary>
            /// Maximum MP.
            /// </summary>
            public uint MPMax;

            /// <summary>
            /// Main job id.
            /// </summary>
            public byte MainJob;

            /// <summary>
            /// Main job level.
            /// </summary>
            public byte MainJobLevel;

            /// <summary>
            /// Sub job id.
            /// </summary>
            public byte SubJob;

            /// <summary>
            /// Sub job level.
            /// </summary>
            public byte SubJobLevel;

            /// <summary>
            /// Current experience points toward the next level.
            /// </summary>
            public ushort ExpCurrent;

            /// <summary>
            /// Experience points needed to level.
            /// </summary>
            public ushort ExpNeeded;

            /// <summary>
            /// Base stats.
            /// </summary>
            public PlayerStats Stats;

            /// <summary>
            /// Equipment and ability stat modifiers.
            /// </summary>
            public PlayerStats StatsModifiers;

            /// <summary>
            /// Attack value.
            /// </summary>
            public short Attack;

            /// <summary>
            /// Defense value.
            /// </summary>
            public short Defense;

            /// <summary>
            /// Elemental resistance and bonus values.
            /// </summary>
            public PlayerElements Elements;

            /// <summary>
            /// Current title id.
            /// </summary>
            public ushort Title;

            /// <summary>
            /// Current rank.
            /// </summary>
            public ushort Rank;

            /// <summary>
            /// Current rank points.
            /// </summary>
            public ushort RankPoints;

            /// <summary>
            /// Nation id.
            /// </summary>
            public byte Nation;

            /// <summary>
            /// Residence id.
            /// </summary>
            public byte Residence;

            /// <summary>
            /// Homepoint id.
            /// </summary>
            public uint Homepoint;

            /// <summary>
            /// Combat skill levels.
            /// </summary>
            public PlayerCombatSkills CombatSkills;

            /// <summary>
            /// Craft skill levels.
            /// </summary>
            public PlayerCraftSkills CraftSkills;

            /// <summary>
            /// Current limit points.
            /// </summary>
            public ushort LimitPoints;

            /// <summary>
            /// Remaining merit points.
            /// </summary>
            public byte MeritPoints;

            /// <summary>
            /// Limit mode flag.
            /// </summary>
            public byte LimitMode;

            /// <summary>
            /// Active status effect ids (32 entries; 0x00FF indicates empty).
            /// </summary>
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
            public short[] Buffs;
        }

        /// <summary>
        /// One local-player status effect and its remaining whole seconds.
        /// Duplicate ids are retained because song families can occupy multiple slots.
        /// </summary>
        public sealed class BuffTimeRemaining
        {
            /// <summary>Status effect id.</summary>
            public short BuffId;

            /// <summary>Remaining whole seconds, rounded down and clamped to zero.</summary>
            public int Seconds;
        }

        /// <summary>
        /// Job point totals for a single job.
        /// </summary>
        [StructLayout(LayoutKind.Sequential)]
        public class PlayerJobPoints
        {
            /// <summary>
            /// Current capacity points.
            /// </summary>
            public ushort CapacityPoints;

            /// <summary>
            /// Available job points.
            /// </summary>
            public ushort JobPoints;

            /// <summary>
            /// Total job points spent.
            /// </summary>
            public ushort SpentJobPoints;
        }

        /// <summary>
        /// Alliance and party visibility information.
        /// </summary>
        [StructLayout(LayoutKind.Sequential)]
        public class AllianceInfo
        {
            /// <summary>
            /// Server id of the alliance leader.
            /// </summary>
            public int AllianceLeaderId;

            /// <summary>
            /// Server id of party 0's leader.
            /// </summary>
            public int Party0LeaderId;

            /// <summary>
            /// Server id of party 1's leader.
            /// </summary>
            public int Party1LeaderId;

            /// <summary>
            /// Server id of party 2's leader.
            /// </summary>
            public int Party2LeaderId;

            /// <summary>
            /// Non-zero when party 0 is visible in the alliance.
            /// </summary>
            public byte Party0Visible;

            /// <summary>
            /// Non-zero when party 1 is visible in the alliance.
            /// </summary>
            public byte Party1Visible;

            /// <summary>
            /// Non-zero when party 2 is visible in the alliance.
            /// </summary>
            public byte Party2Visible;

            /// <summary>
            /// Number of visible members in party 0.
            /// </summary>
            public byte Party0Count;

            /// <summary>
            /// Number of visible members in party 1.
            /// </summary>
            public byte Party1Count;

            /// <summary>
            /// Number of visible members in party 2.
            /// </summary>
            public byte Party2Count;

            /// <summary>
            /// Non-zero when the player has a pending alliance invitation.
            /// </summary>
            public byte Invited;
        }

        /// <summary>
        /// A party or alliance member record.
        /// </summary>
        [StructLayout(LayoutKind.Sequential)]
        public class PartyMember
        {
            /// <summary>
            /// Internal party-list ordinal (not the entity-array slot — live-verified:
            /// values run 0..17 in struct order and do not match entity indices).
            /// </summary>
            public byte Index;

            /// <summary>
            /// Member's zero-based position within the full party/alliance list (0..17).
            /// </summary>
            public byte MemberNumber;

            /// <summary>
            /// Display name, up to 17 characters plus a null terminator.
            /// </summary>
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 18)]
            public string Name;

            /// <summary>
            /// Server-assigned character id.
            /// </summary>
            public uint ID;

            /// <summary>
            /// The member's OWN entity-array index (0..2303) — live-verified on the
            /// current client: every member's TargetIndex matched their entity slot,
            /// not their combat target. Despite the legacy name, use this for
            /// distance/entity lookups on the member.
            /// </summary>
            public uint TargetIndex;

            /// <summary>
            /// Current HP.
            /// </summary>
            public uint CurrentHP;

            /// <summary>
            /// Current MP.
            /// </summary>
            public uint CurrentMP;

            /// <summary>
            /// Current TP.
            /// </summary>
            public uint CurrentTP;

            /// <summary>
            /// Current HP percentage (0..100).
            /// </summary>
            public byte CurrentHPP;

            /// <summary>
            /// Current MP percentage (0..100).
            /// </summary>
            public byte CurrentMPP;

            /// <summary>
            /// Current zone id.
            /// </summary>
            public ushort Zone;

            /// <summary>
            /// Party member flag mask.
            /// </summary>
            public uint FlagMask;

            /// <summary>
            /// Main job id.
            /// </summary>
            public byte MainJob;

            /// <summary>
            /// Main job level.
            /// </summary>
            public byte MainJobLvl;

            /// <summary>
            /// Sub job id.
            /// </summary>
            public byte SubJob;

            /// <summary>
            /// Sub job level.
            /// </summary>
            public byte SubJobLvl;

            /// <summary>
            /// Non-zero when this party slot is active.
            /// </summary>
            public byte Active;
        }

        /// <summary>
        /// Current target and sub-target information.
        /// </summary>
        [StructLayout(LayoutKind.Sequential)]
        public class TargetInfo
        {
            /// <summary>
            /// Main target entity index (0..2303 in the client entity array).
            /// </summary>
            public uint TargetIndex;

            /// <summary>
            /// Main target server id.
            /// </summary>
            public uint TargetId;

            /// <summary>
            /// Main target entity pointer.
            /// </summary>
            public uint TargetEntryPointer;

            /// <summary>
            /// Main target display name, up to 24 characters plus a null terminator.
            /// </summary>
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 25)]
            public string TargetName;

            /// <summary>
            /// Main target HP percentage (0..100).
            /// </summary>
            public byte TargetHealthPercent;

            /// <summary>
            /// Sub-target entity index (0..2303 in the client entity array).
            /// </summary>
            public uint SubTargetIndex;

            /// <summary>
            /// Sub-target server id.
            /// </summary>
            public uint SubTargetId;

            /// <summary>
            /// Sub-target entity pointer.
            /// </summary>
            public uint SubTargetEntryPointer;

            /// <summary>
            /// Sub-target display name, up to 24 characters plus a null terminator.
            /// </summary>
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 25)]
            public string SubTargetName;

            /// <summary>
            /// Sub-target HP percentage (0..100).
            /// </summary>
            public byte SubTargetHealthPercent;

            /// <summary>
            /// <c>true</c> when a sub-target is active.
            /// </summary>
            [MarshalAs(UnmanagedType.I1)]
            public bool HasSubTarget;

            /// <summary>
            /// <c>true</c> when locked on to the target. Always <c>false</c> on the current client (lock-on flag location unknown).
            /// </summary>
            [MarshalAs(UnmanagedType.I1)]
            public bool LockedOn;
        }
    }
}

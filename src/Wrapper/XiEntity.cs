using System;

namespace FFXI.Memory
{
    /// <summary>
    /// Top-level API instance (partial declaration). See EliteAPI.cs for the main class documentation.
    /// </summary>
    public partial class EliteAPI
    {
        /// <summary>
        /// Wrapper around a single entry in the client's entity array (entity index 0..2303).
        /// </summary>
        public class XiEntity
        {
            private readonly IntPtr _instance;

            private readonly EliteAPI _api;

            private readonly int _index;

            /// <summary>
            /// Gets the server id of this entity's current target.
            /// </summary>
            public uint TargetID
            {
                get
                {
                    return _api.Entity.GetStaticEntity(_index).TargetID;
                }
            }

            /// <summary>
            /// Gets the server-assigned entity id (stable across the entity's lifetime).
            /// </summary>
            public uint ServerID
            {
                get
                {
                    return _api.Entity.GetStaticEntity(_index).ServerID;
                }
            }

            /// <summary>
            /// Gets the server id of the player or alliance that has claim on this entity.
            /// </summary>
            public uint ClaimID
            {
                get
                {
                    return _api.Entity.GetStaticEntity(_index).ClaimID;
                }
            }

            /// <summary>
            /// Gets the entity array index of the actor that is currently targeting this entity.
            /// </summary>
            public ushort TargetingIndex
            {
                get
                {
                    return _api.Entity.GetStaticEntity(_index).TargetingIndex;
                }
            }

            /// <summary>
            /// Gets the display name of this entity.
            /// </summary>
            public string Name
            {
                get
                {
                    return _api.Entity.GetStaticEntity(_index).Name;
                }
            }

            /// <summary>
            /// Gets the health percentage of this entity (0..100).
            /// </summary>
            public byte HealthPercent
            {
                get
                {
                    return _api.Entity.GetStaticEntity(_index).HealthPercent;
                }
            }

            /// <summary>
            /// Gets the mana percentage of this entity (0..100). Reads junk for player characters in practice.
            /// </summary>
            public byte ManaPercent
            {
                get
                {
                    return _api.Entity.GetStaticEntity(_index).ManaPercent;
                }
            }

            /// <summary>
            /// Gets or sets the world X coordinate of this entity.
            /// </summary>
            public float X
            {
                get
                {
                    return _api.Entity.GetStaticEntity(_index).X;
                }
                set
                {
                    _api.Entity.SetEntityXPosition(_index, value);
                }
            }

            /// <summary>
            /// Gets or sets the world Y coordinate (height) of this entity.
            /// </summary>
            public float Y
            {
                get
                {
                    return _api.Entity.GetStaticEntity(_index).Y;
                }
                set
                {
                    _api.Entity.SetEntityYPosition(_index, value);
                }
            }

            /// <summary>
            /// Gets or sets the world Z coordinate of this entity.
            /// </summary>
            public float Z
            {
                get
                {
                    return _api.Entity.GetStaticEntity(_index).Z;
                }
                set
                {
                    _api.Entity.SetEntityZPosition(_index, value);
                }
            }

            /// <summary>
            /// Gets or sets the heading (rotation) of this entity in radians.
            /// </summary>
            public float H
            {
                get
                {
                    return _api.Entity.GetStaticEntity(_index).H;
                }
                set
                {
                    _api.Entity.SetEntityHPosition(_index, value);
                }
            }

            /// <summary>
            /// Gets the distance from the local player to this entity, in world units.
            /// </summary>
            public float Distance
            {
                get
                {
                    return _api.Entity.GetStaticEntity(_index).Distance;
                }
            }

            /// <summary>
            /// Gets or sets the movement speed value of this entity (offset 0x15C in the entity struct).
            /// </summary>
            public float Speed
            {
                get
                {
                    return _api.Entity.GetStaticEntity(_index).Speed;
                }
                set
                {
                    _api.Entity.SetEntitySpeed(_index, value);
                }
            }

            /// <summary>
            /// Gets the animation speed multiplier of this entity (offset 0x9C in the entity struct).
            /// </summary>
            public float SpeedAnimation
            {
                get
                {
                    return _api.Entity.GetStaticEntity(_index).SpeedAnimation;
                }
            }

            /// <summary>
            /// Gets or sets the status value of this entity (e.g. idle, engaged, dead).
            /// </summary>
            public uint Status
            {
                get
                {
                    return _api.Entity.GetStaticEntity(_index).Status;
                }
                set
                {
                    _api.Entity.SetEntityStatus(_index, value);
                }
            }

            /// <summary>
            /// Gets the pointer to the entity's movement/position control structure (offset 0xA0 in the entity struct).
            /// </summary>
            public uint WarpPointer
            {
                get
                {
                    return _api.Entity.GetStaticEntity(_index).WarpPointer;
                }
            }

            /// <summary>
            /// Gets the server id of this entity's owner when it is the local player's verified pet or summon.
            /// Returns zero when no owner is available or the entity belongs to another player.
            /// </summary>
            /// <remarks>Pet index, pet id, owner index, owner id, and the owner's reverse pet index must all agree.</remarks>
            public uint PetOwnerID
            {
                get
                {
                    return _api.Entity.GetStaticEntity(_index).PetOwnerID;
                }
            }

            /// <summary>
            /// Gets the entity array index of this entity's pet or summon; 0 when the entity has no pet.
            /// For the local player's pet, use <c>Player.PetIndex</c> (the pet's own index) rather than <c>Player.Pet.PetIndex</c>.
            /// </summary>
            public ushort PetIndex
            {
                get
                {
                    return _api.Entity.GetStaticEntity(_index).PetIndex;
                }
            }

            /// <summary>
            /// Gets the entity type value (player, NPC, elevator, airship, etc.).
            /// </summary>
            public byte Type
            {
                get
                {
                    return _api.Entity.GetStaticEntity(_index).Type;
                }
            }

            /// <summary>
            /// Gets the spawn flags bitmask for this entity (player, NPC, party, alliance, monster, object, local player).
            /// </summary>
            public int SpawnFlags
            {
                get
                {
                    return _api.Entity.GetStaticEntity(_index).SpawnFlags;
                }
            }

            /// <summary>
            /// Gets or sets the race id of this entity.
            /// </summary>
            public byte Race
            {
                get
                {
                    return _api.Entity.GetStaticEntity(_index).Race;
                }
                set
                {
                    _api.Entity.SetEntityRace(_index, value);
                }
            }

            /// <summary>
            /// Gets or sets the face model id of this entity.
            /// </summary>
            public ushort Face
            {
                get
                {
                    return _api.Entity.GetStaticEntity(_index).Face;
                }
                set
                {
                    _api.Entity.SetEntityFace(_index, value);
                }
            }

            /// <summary>
            /// Gets or sets the head equipment model id of this entity.
            /// </summary>
            public ushort Head
            {
                get
                {
                    return _api.Entity.GetStaticEntity(_index).Head;
                }
                set
                {
                    _api.Entity.SetEntityHead(_index, value);
                }
            }

            /// <summary>
            /// Gets or sets the body equipment model id of this entity.
            /// </summary>
            public ushort Body
            {
                get
                {
                    return _api.Entity.GetStaticEntity(_index).Body;
                }
                set
                {
                    _api.Entity.SetEntityBody(_index, value);
                }
            }

            /// <summary>
            /// Gets or sets the hands equipment model id of this entity.
            /// </summary>
            public ushort Hands
            {
                get
                {
                    return _api.Entity.GetStaticEntity(_index).Hands;
                }
                set
                {
                    _api.Entity.SetEntityHands(_index, value);
                }
            }

            /// <summary>
            /// Gets or sets the legs equipment model id of this entity.
            /// </summary>
            public ushort Legs
            {
                get
                {
                    return _api.Entity.GetStaticEntity(_index).Legs;
                }
                set
                {
                    _api.Entity.SetEntityLegs(_index, value);
                }
            }

            /// <summary>
            /// Gets or sets the feet equipment model id of this entity.
            /// </summary>
            public ushort Feet
            {
                get
                {
                    return _api.Entity.GetStaticEntity(_index).Feet;
                }
                set
                {
                    _api.Entity.SetEntityFeet(_index, value);
                }
            }

            /// <summary>
            /// Gets or sets the main weapon model id of this entity.
            /// </summary>
            public ushort Main
            {
                get
                {
                    return _api.Entity.GetStaticEntity(_index).Main;
                }
                set
                {
                    _api.Entity.SetEntityMain(_index, value);
                }
            }

            /// <summary>
            /// Gets or sets the sub weapon/shield model id of this entity.
            /// </summary>
            public ushort Sub
            {
                get
                {
                    return _api.Entity.GetStaticEntity(_index).Sub;
                }
                set
                {
                    _api.Entity.SetEntitySub(_index, value);
                }
            }

            /// <summary>
            /// Gets or sets the ranged weapon model id of this entity.
            /// </summary>
            public ushort Ranged
            {
                get
                {
                    return _api.Entity.GetStaticEntity(_index).Ranged;
                }
                set
                {
                    _api.Entity.SetEntityRanged(_index, value);
                }
            }

            /// <summary>
            /// Gets or sets the model size/scale of this entity.
            /// </summary>
            public float ModelSize
            {
                get
                {
                    return _api.Entity.GetStaticEntity(_index).ModelSize;
                }
                set
                {
                    _api.Entity.SetEntityModelSize(_index, value);
                }
            }

            /// <summary>
            /// Gets or sets the costume id of this entity.
            /// </summary>
            public ushort CostumeID
            {
                get
                {
                    return _api.Entity.GetStaticEntity(_index).CostumeID;
                }
                set
                {
                    _api.Entity.SetEntityCostumeId(_index, value);
                }
            }

            /// <summary>
            /// Gets or sets the first render flag dword of this entity (offset 0x120 in the entity struct).
            /// </summary>
            public uint Render0000
            {
                get
                {
                    return _api.Entity.GetStaticEntity(_index).Render0000;
                }
                set
                {
                    _api.Entity.SetEntityRenderFlag00(_index, value);
                }
            }

            /// <summary>
            /// Gets or sets the second render flag dword of this entity (offset 0x124 in the entity struct).
            /// </summary>
            public uint Render0001
            {
                get
                {
                    return _api.Entity.GetStaticEntity(_index).Render0001;
                }
                set
                {
                    _api.Entity.SetEntityRenderFlag01(_index, value);
                }
            }

            /// <summary>
            /// Gets or sets the third render flag dword of this entity (offset 0x128 in the entity struct).
            /// </summary>
            public uint Render0002
            {
                get
                {
                    return _api.Entity.GetStaticEntity(_index).Render0002;
                }
                set
                {
                    _api.Entity.SetEntityRenderFlag02(_index, value);
                }
            }

            /// <summary>
            /// Gets or sets the fourth render flag dword of this entity (offset 0x12C in the entity struct).
            /// </summary>
            public uint Render0003
            {
                get
                {
                    return _api.Entity.GetStaticEntity(_index).Render0003;
                }
                set
                {
                    _api.Entity.SetEntityRenderFlag03(_index, value);
                }
            }

            /// <summary>
            /// Gets or sets the fifth render flag dword of this entity (offset 0x130 in the entity struct).
            /// </summary>
            public uint Render0004
            {
                get
                {
                    return _api.Entity.GetStaticEntity(_index).Render0004;
                }
                set
                {
                    _api.Entity.SetEntityRenderFlag04(_index, value);
                }
            }

            /// <summary>
            /// Gets or sets the first action timer of this entity (offset 0x11C in the entity struct).
            /// </summary>
            public ushort ActionTimer1
            {
                get
                {
                    return _api.Entity.GetStaticEntity(_index).ActionTimer1;
                }
                set
                {
                    _api.Entity.SetEntityActionTimer1(_index, value);
                }
            }

            /// <summary>
            /// Gets or sets the second action timer of this entity (offset 0x11E in the entity struct).
            /// </summary>
            public ushort ActionTimer2
            {
                get
                {
                    return _api.Entity.GetStaticEntity(_index).ActionTimer2;
                }
                set
                {
                    _api.Entity.SetEntityActionTimer2(_index, value);
                }
            }

            /// <summary>
            /// Gets or sets the fishing timer of this entity (offset 0x1DC in the entity struct).
            /// </summary>
            public ushort FishingTimer
            {
                get
                {
                    return _api.Entity.GetStaticEntity(_index).FishingTimer;
                }
                set
                {
                    _api.Entity.SetEntityFishingTimer(_index, value);
                }
            }

            /// <summary>
            /// Gets the 40-byte animation state array of this entity.
            /// </summary>
            public byte[] Animations
            {
                get
                {
                    return _api.Entity.GetStaticEntity(_index).Animations;
                }
            }

            /// <summary>
            /// Initializes a new instance of the <see cref="XiEntity"/> class for the given entity array index.
            /// </summary>
            /// <param name="instance">The native API instance pointer.</param>
            /// <param name="api">The owning <see cref="EliteAPI"/> instance.</param>
            /// <param name="index">The entity array index (0..2303).</param>
            public XiEntity(IntPtr instance, EliteAPI api, int index)
            {
                _api = api;
                _index = index;
                _instance = instance;
            }
        }
    }
}

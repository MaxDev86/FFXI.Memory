using System;
using System.Runtime.InteropServices;

namespace FFXI.Memory
{
    /// <summary>
    /// Top-level API instance for reading Final Fantasy XI game memory (entity portion).
    /// </summary>
    public partial class EliteAPI
    {
        /// <summary>
        /// Reads and writes entity data from the client's live entity array.
        /// </summary>
        public class EntityTools
        {
            private readonly IntPtr _instance;

            private readonly EliteAPI _api;

            /// <summary>
            /// Gets the local player's entity index in the client's entity array (0..2303).
            /// Live-verified on the current client.
            /// </summary>
            public int LocalPlayerIndex
            {
                get
                {
                    return GetPlayerIndex(_instance);
                }
            }

            /// <summary>
            /// Creates a new EntityTools wrapper for the specified API instance.
            /// </summary>
            /// <param name="apiObject">The opaque API instance handle.</param>
            /// <param name="api">The parent <see cref="EliteAPI"/> instance.</param>
            public EntityTools(IntPtr apiObject, EliteAPI api)
            {
                _instance = apiObject;
                _api = api;
            }

            /// <summary>
            /// Reads the full <see cref="EntityEntry"/> struct for the specified entity index.
            /// Live-verified on the current client.
            /// </summary>
            /// <param name="index">Entity index in the client's entity array (0..2303).</param>
            /// <returns>The entity entry, or an empty entry on failure.</returns>
            public EntityEntry GetStaticEntity(int index)
            {
                byte[] array = new byte[Marshal.SizeOf(typeof(EntityEntry))];
                if (!EliteAPI.GetEntity(_instance, index, array))
                {
                    return new EntityEntry();
                }

                IntPtr intPtr = Marshal.AllocHGlobal(array.Length);
                Marshal.Copy(array, 0, intPtr, array.Length);
                EntityEntry entityEntry = (EntityEntry)Marshal.PtrToStructure(intPtr, typeof(EntityEntry));
                Marshal.FreeHGlobal(intPtr);
                entityEntry.Distance = (float)Math.Sqrt(entityEntry.Distance);
                return entityEntry;
            }

            /// <summary>
            /// Creates a live-bound <see cref="XiEntity"/> accessor for the specified entity index.
            /// Live-verified on the current client.
            /// </summary>
            /// <param name="index">Entity index in the client's entity array (0..2303).</param>
            /// <returns>A live entity accessor.</returns>
            public XiEntity GetEntity(int index)
            {
                return new XiEntity(_instance, _api, index);
            }

            /// <summary>
            /// Reads the raw entity struct pointer for the specified entity index.
            /// Live-verified on the current client.
            /// </summary>
            /// <param name="index">Entity index in the client's entity array (0..2303).</param>
            /// <returns>The entity pointer value, or 0 if none.</returns>
            public int GetEntityPointer(int index)
            {
                return EliteAPI.GetEntityPointer(_instance, index);
            }

            /// <summary>
            /// Creates a live-bound <see cref="XiEntity"/> accessor for the local player.
            /// Live-verified on the current client.
            /// </summary>
            /// <returns>A live entity accessor for the local player.</returns>
            public XiEntity GetLocalPlayer()
            {
                return GetEntity(LocalPlayerIndex);
            }

            /// <summary>
            /// Reads arbitrary bytes from the entity struct at <paramref name="index"/> plus <paramref name="offset"/>.
            /// Live-verified on the current client.
            /// </summary>
            /// <param name="index">Entity index in the client's entity array (0..2303).</param>
            /// <param name="offset">Byte offset within the entity struct.</param>
            /// <param name="buffer">Output buffer to receive the bytes.</param>
            /// <param name="size">Number of bytes to read.</param>
            /// <returns>true on success; otherwise false.</returns>
            public bool GetEntityData(int index, int offset, byte[] buffer, int size)
            {
                return EliteAPI.GetEntityData(_instance, index, offset, buffer, size);
            }

            /// <summary>
            /// Writes arbitrary bytes to the entity struct at <paramref name="index"/> plus <paramref name="offset"/>.
            /// Live-verified on the current client.
            /// </summary>
            /// <param name="index">Entity index in the client's entity array (0..2303).</param>
            /// <param name="offset">Byte offset within the entity struct.</param>
            /// <param name="buffer">Buffer containing the bytes to write.</param>
            /// <param name="size">Number of bytes to write.</param>
            /// <returns>true on success; otherwise false.</returns>
            public bool SetEntityData(int index, int offset, byte[] buffer, int size)
            {
                return EliteAPI.SetEntityData(_instance, index, offset, buffer, size);
            }

            /// <summary>
            /// Writes the entity's speed value at entity offset 0x15C.
            /// Live-verified on the current client.
            /// </summary>
            /// <param name="index">Entity index in the client's entity array (0..2303).</param>
            /// <param name="speed">Speed value to write.</param>
            /// <returns>true on success; otherwise false.</returns>
            public bool SetEntitySpeed(int index, float speed)
            {
                return SetSpeed(_instance, index, speed);
            }

            /// <summary>
            /// Writes the entity's status dword at entity offset 0x16C.
            /// Live-verified on the current client.
            /// </summary>
            /// <param name="index">Entity index in the client's entity array (0..2303).</param>
            /// <param name="status">Status value to write.</param>
            /// <returns>true on success; otherwise false.</returns>
            public bool SetEntityStatus(int index, uint status)
            {
                return SetStatus(_instance, index, status);
            }

            /// <summary>
            /// Currently returns false (race source offset unknown on the current game client).
            /// </summary>
            /// <param name="index">Entity index in the client's entity array (0..2303).</param>
            /// <param name="raceId">Race id to write.</param>
            /// <returns>true on success; otherwise false.</returns>
            public bool SetEntityRace(int index, byte raceId)
            {
                return SetRace(_instance, index, raceId);
            }

            /// <summary>
            /// Writes the entity's face equipment id at entity offset 0xFC.
            /// Live-verified on the current client.
            /// </summary>
            /// <param name="index">Entity index in the client's entity array (0..2303).</param>
            /// <param name="faceId">Face equipment id to write.</param>
            /// <returns>true on success; otherwise false.</returns>
            public bool SetEntityFace(int index, ushort faceId)
            {
                return SetFace(_instance, index, faceId);
            }

            /// <summary>
            /// Writes the entity's head equipment id at entity offset 0xFE.
            /// Live-verified on the current client.
            /// </summary>
            /// <param name="index">Entity index in the client's entity array (0..2303).</param>
            /// <param name="headId">Head equipment id to write.</param>
            /// <returns>true on success; otherwise false.</returns>
            public bool SetEntityHead(int index, ushort headId)
            {
                return SetHead(_instance, index, headId);
            }

            /// <summary>
            /// Writes the entity's body equipment id at entity offset 0x100.
            /// Live-verified on the current client.
            /// </summary>
            /// <param name="index">Entity index in the client's entity array (0..2303).</param>
            /// <param name="bodyId">Body equipment id to write.</param>
            /// <returns>true on success; otherwise false.</returns>
            public bool SetEntityBody(int index, ushort bodyId)
            {
                return SetBody(_instance, index, bodyId);
            }

            /// <summary>
            /// Writes the entity's hands equipment id at entity offset 0x102.
            /// Live-verified on the current client.
            /// </summary>
            /// <param name="index">Entity index in the client's entity array (0..2303).</param>
            /// <param name="handsId">Hands equipment id to write.</param>
            /// <returns>true on success; otherwise false.</returns>
            public bool SetEntityHands(int index, ushort handsId)
            {
                return SetHands(_instance, index, handsId);
            }

            /// <summary>
            /// Writes the entity's legs equipment id at entity offset 0x104.
            /// Live-verified on the current client.
            /// </summary>
            /// <param name="index">Entity index in the client's entity array (0..2303).</param>
            /// <param name="legsId">Legs equipment id to write.</param>
            /// <returns>true on success; otherwise false.</returns>
            public bool SetEntityLegs(int index, ushort legsId)
            {
                return SetLegs(_instance, index, legsId);
            }

            /// <summary>
            /// Writes the entity's feet equipment id at entity offset 0x106.
            /// Live-verified on the current client.
            /// </summary>
            /// <param name="index">Entity index in the client's entity array (0..2303).</param>
            /// <param name="feetId">Feet equipment id to write.</param>
            /// <returns>true on success; otherwise false.</returns>
            public bool SetEntityFeet(int index, ushort feetId)
            {
                return SetFeet(_instance, index, feetId);
            }

            /// <summary>
            /// Writes the entity's main weapon equipment id at entity offset 0x108.
            /// Live-verified on the current client.
            /// </summary>
            /// <param name="index">Entity index in the client's entity array (0..2303).</param>
            /// <param name="mainId">Main weapon equipment id to write.</param>
            /// <returns>true on success; otherwise false.</returns>
            public bool SetEntityMain(int index, ushort mainId)
            {
                return SetMain(_instance, index, mainId);
            }

            /// <summary>
            /// Writes the entity's sub weapon equipment id at entity offset 0x10A.
            /// Live-verified on the current client.
            /// </summary>
            /// <param name="index">Entity index in the client's entity array (0..2303).</param>
            /// <param name="subId">Sub weapon equipment id to write.</param>
            /// <returns>true on success; otherwise false.</returns>
            public bool SetEntitySub(int index, ushort subId)
            {
                return SetSub(_instance, index, subId);
            }

            /// <summary>
            /// Writes the entity's ranged weapon equipment id at entity offset 0x10C.
            /// Live-verified on the current client.
            /// </summary>
            /// <param name="index">Entity index in the client's entity array (0..2303).</param>
            /// <param name="rangedId">Ranged weapon equipment id to write.</param>
            /// <returns>true on success; otherwise false.</returns>
            public bool SetEntityRanged(int index, ushort rangedId)
            {
                return SetRanged(_instance, index, rangedId);
            }

            /// <summary>
            /// Writes the entity's model size scalar at entity offset 0x204.
            /// Live-verified on the current client.
            /// </summary>
            /// <param name="index">Entity index in the client's entity array (0..2303).</param>
            /// <param name="size">Model size value to write.</param>
            /// <returns>true on success; otherwise false.</returns>
            public bool SetEntityModelSize(int index, float size)
            {
                return SetModelSize(_instance, index, size);
            }

            /// <summary>
            /// Writes the entity's costume id at entity offset 0x166.
            /// Live-verified on the current client.
            /// </summary>
            /// <param name="index">Entity index in the client's entity array (0..2303).</param>
            /// <param name="costumeId">Costume id to write.</param>
            /// <returns>true on success; otherwise false.</returns>
            public bool SetEntityCostumeId(int index, ushort costumeId)
            {
                return SetCostumeId(_instance, index, costumeId);
            }

            /// <summary>
            /// Writes render flag 0 at entity offset 0x120.
            /// Live-verified on the current client.
            /// </summary>
            /// <param name="index">Entity index in the client's entity array (0..2303).</param>
            /// <param name="flag">Flag value to write.</param>
            /// <returns>true on success; otherwise false.</returns>
            public bool SetEntityRenderFlag00(int index, uint flag)
            {
                return SetRenderFlag00(_instance, index, flag);
            }

            /// <summary>
            /// Writes render flag 1 at entity offset 0x124.
            /// Live-verified on the current client.
            /// </summary>
            /// <param name="index">Entity index in the client's entity array (0..2303).</param>
            /// <param name="flag">Flag value to write.</param>
            /// <returns>true on success; otherwise false.</returns>
            public bool SetEntityRenderFlag01(int index, uint flag)
            {
                return SetRenderFlag01(_instance, index, flag);
            }

            /// <summary>
            /// Writes render flag 2 at entity offset 0x128.
            /// Live-verified on the current client.
            /// </summary>
            /// <param name="index">Entity index in the client's entity array (0..2303).</param>
            /// <param name="flag">Flag value to write.</param>
            /// <returns>true on success; otherwise false.</returns>
            public bool SetEntityRenderFlag02(int index, uint flag)
            {
                return SetRenderFlag02(_instance, index, flag);
            }

            /// <summary>
            /// Writes render flag 3 at entity offset 0x12C.
            /// Live-verified on the current client.
            /// </summary>
            /// <param name="index">Entity index in the client's entity array (0..2303).</param>
            /// <param name="flag">Flag value to write.</param>
            /// <returns>true on success; otherwise false.</returns>
            public bool SetEntityRenderFlag03(int index, uint flag)
            {
                return SetRenderFlag03(_instance, index, flag);
            }

            /// <summary>
            /// Writes render flag 4 at entity offset 0x130.
            /// Live-verified on the current client.
            /// </summary>
            /// <param name="index">Entity index in the client's entity array (0..2303).</param>
            /// <param name="flag">Flag value to write.</param>
            /// <returns>true on success; otherwise false.</returns>
            public bool SetEntityRenderFlag04(int index, uint flag)
            {
                return SetRenderFlag04(_instance, index, flag);
            }

            /// <summary>
            /// Writes action timer 1 at entity offset 0x11C.
            /// Live-verified on the current client.
            /// </summary>
            /// <param name="index">Entity index in the client's entity array (0..2303).</param>
            /// <param name="timer">Timer value to write.</param>
            /// <returns>true on success; otherwise false.</returns>
            public bool SetEntityActionTimer1(int index, ushort timer)
            {
                return SetActionTimer1(_instance, index, timer);
            }

            /// <summary>
            /// Writes action timer 2 at entity offset 0x11E.
            /// Live-verified on the current client.
            /// </summary>
            /// <param name="index">Entity index in the client's entity array (0..2303).</param>
            /// <param name="timer">Timer value to write.</param>
            /// <returns>true on success; otherwise false.</returns>
            public bool SetEntityActionTimer2(int index, ushort timer)
            {
                return SetActionTimer2(_instance, index, timer);
            }

            /// <summary>
            /// Writes the fishing timer at entity offset 0x1DC.
            /// Live-verified on the current client.
            /// </summary>
            /// <param name="index">Entity index in the client's entity array (0..2303).</param>
            /// <param name="timer">Timer value to write.</param>
            /// <returns>true on success; otherwise false.</returns>
            public bool SetEntityFishingTimer(int index, ushort timer)
            {
                return SetFishingTimer(_instance, index, timer);
            }

            /// <summary>
            /// Writes the entity's X world coordinate through the position sub-struct.
            /// Refused when the client layout is not the expected one. Not yet live-verified.
            /// </summary>
            /// <param name="index">Entity index in the client's entity array (0..2303).</param>
            /// <param name="pos">X coordinate to write.</param>
            /// <returns>true on success; otherwise false.</returns>
            public bool SetEntityXPosition(int index, float pos)
            {
                return SetXPosition(_instance, index, pos);
            }

            /// <summary>
            /// Writes the entity's Y world coordinate through the position sub-struct.
            /// Refused when the client layout is not the expected one. Not yet live-verified.
            /// </summary>
            /// <param name="index">Entity index in the client's entity array (0..2303).</param>
            /// <param name="pos">Y coordinate to write.</param>
            /// <returns>true on success; otherwise false.</returns>
            public bool SetEntityYPosition(int index, float pos)
            {
                return SetYPosition(_instance, index, pos);
            }

            /// <summary>
            /// Writes the entity's Z world coordinate through the position sub-struct.
            /// Refused when the client layout is not the expected one. Not yet live-verified.
            /// </summary>
            /// <param name="index">Entity index in the client's entity array (0..2303).</param>
            /// <param name="pos">Z coordinate to write.</param>
            /// <returns>true on success; otherwise false.</returns>
            public bool SetEntityZPosition(int index, float pos)
            {
                return SetZPosition(_instance, index, pos);
            }

            /// <summary>
            /// Writes the entity's heading value through the position sub-struct.
            /// Refused when the client layout is not the expected one. Live-verified for the local player.
            /// </summary>
            /// <param name="index">Entity index in the client's entity array (0..2303).</param>
            /// <param name="pos">Heading value to write.</param>
            /// <returns>true on success; otherwise false.</returns>
            public bool SetEntityHPosition(int index, float pos)
            {
                return SetHPosition(_instance, index, pos);
            }
        }
    }
}

using System;
using System.Text;

namespace FFXI.Memory
{
    /// <summary>
    /// Low-level static entry points that mirror the original EliteMMO.API.dll P/Invoke
    /// exports. Most consumers use the high-level wrapper properties on <see cref="EliteAPI"/>;
    /// these methods are exposed for callers that pinvoke-style call the API directly.
    /// </summary>
    public partial class EliteAPI
    {
        /// <summary>
        /// Creates a new API instance handle for the specified process.
        /// </summary>
        /// <param name="processId">The Windows process id to attach to.</param>
        /// <returns>An opaque instance handle, or <see cref="IntPtr.Zero"/> on failure.</returns>
        public static IntPtr CreateInstance(int processId)
        {
            return FFXI.Memory.Engine.Native.CreateInstance(processId);
        }

        /// <summary>
        /// Re-initializes an existing API instance handle for a new process id.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle returned by <see cref="CreateInstance"/>.</param>
        /// <param name="processId">The Windows process id to re-attach to.</param>
        /// <returns>true on success; otherwise false.</returns>
        public static bool Reinitialize(IntPtr apiObject, int processId)
        {
            return FFXI.Memory.Engine.Native.Reinitialize(apiObject, processId);
        }

        /// <summary>
        /// Releases an API instance handle and detaches from the process.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle to release.</param>
        public static void DeleteInstance(IntPtr apiObject)
        {
            FFXI.Memory.Engine.Native.DeleteInstance(apiObject);
        }

        /// <summary>
        /// Currently returns 0 (no data source located on the current game client).
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <returns>The number of auction house items reported as loaded.</returns>
        public static int GetAHItemCountLoaded(IntPtr apiObject)
        {
            return FFXI.Memory.Engine.Native.GetAHItemCountLoaded(apiObject);
        }

        /// <summary>
        /// Currently returns 0 (no data source located on the current game client).
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <returns>The number of auction house items.</returns>
        public static int GetAHItemCount(IntPtr apiObject)
        {
            return FFXI.Memory.Engine.Native.GetAHItemCount(apiObject);
        }

        /// <summary>
        /// Currently returns true (no data source located on the current game client).
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <returns>true if the auction house item list is reported as done loading; otherwise false.</returns>
        public static bool IsAHDoneLoadingItems(IntPtr apiObject)
        {
            return FFXI.Memory.Engine.Native.IsAHDoneLoadingItems(apiObject);
        }

        /// <summary>
        /// Currently returns false (no data source located on the current game client).
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="lpBuffer">Output buffer to receive item ids.</param>
        /// <returns>true on success; otherwise false.</returns>
        public static bool GetAHItemIds(IntPtr apiObject, byte[] lpBuffer)
        {
            return FFXI.Memory.Engine.Native.GetAHItemIds(apiObject, lpBuffer);
        }

        /// <summary>
        /// Reads whether the local player is currently auto-following a target.
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <returns>true if auto-follow is active; otherwise false.</returns>
        public static bool IsAutoFollowing(IntPtr apiObject)
        {
            return FFXI.Memory.Engine.Native.IsAutoFollowing(apiObject);
        }

        /// <summary>
        /// Reads the auto-follow target entity index (0..2303).
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <returns>The target entity index, or 0 if none.</returns>
        public static uint GetAutoFollowTargetIndex(IntPtr apiObject)
        {
            return FFXI.Memory.Engine.Native.GetAutoFollowTargetIndex(apiObject);
        }

        /// <summary>
        /// Reads the auto-follow target server id.
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <returns>The target server id, or 0 if none.</returns>
        public static uint GetAutoFollowTargetId(IntPtr apiObject)
        {
            return FFXI.Memory.Engine.Native.GetAutoFollowTargetId(apiObject);
        }

        /// <summary>
        /// Reads the auto-follow follow entity index (0..2303).
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <returns>The follow entity index, or 0 if none.</returns>
        public static uint GetAutoFollowFollowIndex(IntPtr apiObject)
        {
            return FFXI.Memory.Engine.Native.GetAutoFollowFollowIndex(apiObject);
        }

        /// <summary>
        /// Reads the auto-follow follow server id.
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <returns>The follow server id, or 0 if none.</returns>
        public static uint GetAutoFollowFollowId(IntPtr apiObject)
        {
            return FFXI.Memory.Engine.Native.GetAutoFollowFollowId(apiObject);
        }

        /// <summary>
        /// Writes the auto-follow state struct target/follow index and id fields.
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="tIndex">Target entity index (0..2303).</param>
        /// <param name="tId">Target server id.</param>
        /// <param name="fIndex">Follow entity index (0..2303).</param>
        /// <param name="fId">Follow server id.</param>
        /// <returns>true on success; otherwise false.</returns>
        public static bool SetAutoFollowInfo(IntPtr apiObject, uint tIndex, uint tId, uint fIndex, uint fId)
        {
            return FFXI.Memory.Engine.Native.SetAutoFollowInfo(apiObject, tIndex, tId, fIndex, fId);
        }

        /// <summary>
        /// Writes the auto-follow destination X/Y/Z world coordinates.
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="fX">World X coordinate.</param>
        /// <param name="fY">World Y coordinate.</param>
        /// <param name="fZ">World Z coordinate.</param>
        /// <returns>true on success; otherwise false.</returns>
        public static bool SetAutoFollowCoords(IntPtr apiObject, float fX, float fY, float fZ)
        {
            return FFXI.Memory.Engine.Native.SetAutoFollowCoords(apiObject, fX, fY, fZ);
        }

        /// <summary>
        /// Sets the auto-follow active flag.
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="follow">true to enable auto-follow; false to disable.</param>
        /// <returns>true on success; otherwise false.</returns>
        public static bool SetAutoFollow(IntPtr apiObject, bool follow)
        {
            return FFXI.Memory.Engine.Native.SetAutoFollow(apiObject, follow);
        }

        /// <summary>
        /// Currently returns 0 (no data source located on the current game client).
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <returns>The cast bar maximum value.</returns>
        public static float GetCastBarMax(IntPtr apiObject)
        {
            return FFXI.Memory.Engine.Native.GetCastBarMax(apiObject);
        }

        /// <summary>
        /// Currently returns 0 (no data source located on the current game client).
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <returns>The cast bar current value.</returns>
        public static float GetCastBarCount(IntPtr apiObject)
        {
            return FFXI.Memory.Engine.Native.GetCastBarCount(apiObject);
        }

        /// <summary>
        /// Currently returns 1 (no data source located on the current game client).
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <returns>The cast bar percentage.</returns>
        public static float GetCastBarPercent(IntPtr apiObject)
        {
            return FFXI.Memory.Engine.Native.GetCastBarPercent(apiObject);
        }

        /// <summary>
        /// Reads the number of chat lines currently available through the built-in UDP feed.
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <returns>The chat line count.</returns>
        public static int GetChatLineCount(IntPtr apiObject)
        {
            return FFXI.Memory.Engine.Native.GetChatLineCount(apiObject);
        }

        /// <summary>
        /// Copies the raw bytes of a chat line into the supplied buffer.
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="index">Zero-based chat line index.</param>
        /// <param name="buffer">Output buffer to receive the raw line bytes.</param>
        /// <param name="size">Size of the output buffer in bytes.</param>
        /// <returns>true on success; otherwise false.</returns>
        public static bool GetChatLineRaw(IntPtr apiObject, int index, byte[] buffer, int size)
        {
            return FFXI.Memory.Engine.Native.GetChatLineRaw(apiObject, index, buffer, size);
        }

        /// <summary>
        /// Reads whether the synthesis window is open.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <returns>true if the craft menu is open; otherwise false.</returns>
        public static bool IsCraftMenuOpen(IntPtr apiObject)
        {
            return FFXI.Memory.Engine.Native.IsCraftMenuOpen(apiObject);
        }

        /// <summary>
        /// Reads the item id in a synthesis ingredient slot (0..7). 0 while the window is closed.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="index">Craft slot index.</param>
        /// <returns>The item id in the specified craft slot.</returns>
        public static ushort GetCraftItemId(IntPtr apiObject, int index)
        {
            return FFXI.Memory.Engine.Native.GetCraftItemId(apiObject, index);
        }

        /// <summary>
        /// Reads the inventory position of the item in a synthesis ingredient slot (0..7). 0 while the window is closed.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="index">Craft slot index.</param>
        /// <returns>The inventory index in the specified craft slot.</returns>
        public static byte GetCraftItemIndex(IntPtr apiObject, int index)
        {
            return FFXI.Memory.Engine.Native.GetCraftItemIndex(apiObject, index);
        }

        /// <summary>
        /// Reads the amount in a synthesis ingredient slot (0..7). 0 while the window is closed.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="index">Craft slot index.</param>
        /// <returns>The item count in the specified craft slot.</returns>
        public static byte GetCraftItemCount(IntPtr apiObject, int index)
        {
            return FFXI.Memory.Engine.Native.GetCraftItemCount(apiObject, index);
        }

        /// <summary>
        /// Fills a synthesis ingredient slot (0..7), or clears it when all three values are 0. Fails while the window is closed.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="index">Craft slot index.</param>
        /// <param name="itemId">Item id to write.</param>
        /// <param name="itemIndex">Inventory index to write.</param>
        /// <param name="itemCount">Item count to write.</param>
        /// <returns>true on success; otherwise false.</returns>
        public static bool SetCraftItem(IntPtr apiObject, int index, ushort itemId, byte itemIndex, byte itemCount)
        {
            return FFXI.Memory.Engine.Native.SetCraftItem(apiObject, index, itemId, itemIndex, itemCount);
        }

        /// <summary>
        /// Reads whether a synthesis is running.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <returns>true if the player is crafting; otherwise false.</returns>
        public static bool IsCrafting(IntPtr apiObject)
        {
            return FFXI.Memory.Engine.Native.IsCrafting(apiObject);
        }

        /// <summary>
        /// Reads a value that is the same whenever the same dialog opens (text width and question length, not a real id). 0 while no dialog is open.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <returns>The dialog id.</returns>
        public static int GetDialogId(IntPtr apiObject)
        {
            return FFXI.Memory.Engine.Native.GetDialogId(apiObject);
        }

        /// <summary>
        /// Reads the number of options shown in the open event dialog.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <returns>The number of dialog options.</returns>
        public static int GetDialogOptionCount(IntPtr apiObject)
        {
            return FFXI.Memory.Engine.Native.GetDialogOptionCount(apiObject);
        }

        /// <summary>
        /// Reads the 0-based index of the highlighted option in the open event dialog.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <returns>The selected dialog option index.</returns>
        public static ushort GetDialogIndex(IntPtr apiObject)
        {
            return FFXI.Memory.Engine.Native.GetDialogIndex(apiObject);
        }

        /// <summary>
        /// Copies the raw text of the open event dialog into the supplied buffer.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="lpBuffer">Output buffer to receive the dialog string.</param>
        /// <param name="size">Size of the output buffer in bytes.</param>
        /// <returns>true on success; otherwise false.</returns>
        public static bool GetDialogString(IntPtr apiObject, byte[] lpBuffer, int size)
        {
            return FFXI.Memory.Engine.Native.GetDialogString(apiObject, lpBuffer, size);
        }

        /// <summary>
        /// Reads the local player's entity index in the client's entity array (0..2303).
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <returns>The local player entity index.</returns>
        public static int GetPlayerIndex(IntPtr apiObject)
        {
            return FFXI.Memory.Engine.Native.GetPlayerIndex(apiObject);
        }

        /// <summary>
        /// Copies the live <see cref="EntityEntry"/> bytes for the specified entity index into the supplied buffer.
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="index">Entity index in the client's entity array (0..2303).</param>
        /// <param name="lpBuffer">Output buffer to receive the <see cref="EntityEntry"/> bytes.</param>
        /// <returns>true on success; otherwise false.</returns>
        public static bool GetEntity(IntPtr apiObject, int index, byte[] lpBuffer)
        {
            return FFXI.Memory.Engine.Native.GetEntity(apiObject, index, lpBuffer);
        }

        /// <summary>
        /// Reads the raw entity struct pointer for the specified entity index.
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="index">Entity index in the client's entity array (0..2303).</param>
        /// <returns>The entity pointer value, or 0 if none.</returns>
        public static int GetEntityPointer(IntPtr apiObject, int index)
        {
            return FFXI.Memory.Engine.Native.GetEntityPointer(apiObject, index);
        }

        /// <summary>
        /// Reads arbitrary bytes from the entity struct at <paramref name="index"/> plus <paramref name="offset"/>
        /// into the supplied buffer.
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="index">Entity index in the client's entity array (0..2303).</param>
        /// <param name="offset">Byte offset within the entity struct.</param>
        /// <param name="lpBuffer">Output buffer to receive the bytes.</param>
        /// <param name="size">Number of bytes to read.</param>
        /// <returns>true on success; otherwise false.</returns>
        public static bool GetEntityData(IntPtr apiObject, int index, int offset, byte[] lpBuffer, int size)
        {
            return FFXI.Memory.Engine.Native.GetEntityData(apiObject, index, offset, lpBuffer, size);
        }

        /// <summary>
        /// Writes arbitrary bytes to the entity struct at <paramref name="index"/> plus <paramref name="offset"/>.
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="index">Entity index in the client's entity array (0..2303).</param>
        /// <param name="offset">Byte offset within the entity struct.</param>
        /// <param name="lpBuffer">Buffer containing the bytes to write.</param>
        /// <param name="size">Number of bytes to write.</param>
        /// <returns>true on success; otherwise false.</returns>
        public static bool SetEntityData(IntPtr apiObject, int index, int offset, byte[] lpBuffer, int size)
        {
            return FFXI.Memory.Engine.Native.SetEntityData(apiObject, index, offset, lpBuffer, size);
        }

        /// <summary>
        /// Writes the entity's speed value at entity offset 0x15C.
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="index">Entity index in the client's entity array (0..2303).</param>
        /// <param name="speed">Speed value to write.</param>
        /// <returns>true on success; otherwise false.</returns>
        public static bool SetSpeed(IntPtr apiObject, int index, float speed)
        {
            return FFXI.Memory.Engine.Native.SetSpeed(apiObject, index, speed);
        }

        /// <summary>
        /// Writes the entity's status dword at entity offset 0x16C.
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="index">Entity index in the client's entity array (0..2303).</param>
        /// <param name="status">Status value to write.</param>
        /// <returns>true on success; otherwise false.</returns>
        public static bool SetStatus(IntPtr apiObject, int index, uint status)
        {
            return FFXI.Memory.Engine.Native.SetStatus(apiObject, index, status);
        }

        /// <summary>
        /// Currently returns false (race source offset unknown on the current game client).
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="index">Entity index in the client's entity array (0..2303).</param>
        /// <param name="raceId">Race id to write.</param>
        /// <returns>true on success; otherwise false.</returns>
        public static bool SetRace(IntPtr apiObject, int index, byte raceId)
        {
            return FFXI.Memory.Engine.Native.SetRace(apiObject, index, raceId);
        }

        /// <summary>
        /// Writes the entity's face equipment id at entity offset 0xFC.
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="index">Entity index in the client's entity array (0..2303).</param>
        /// <param name="faceId">Face equipment id to write.</param>
        /// <returns>true on success; otherwise false.</returns>
        public static bool SetFace(IntPtr apiObject, int index, ushort faceId)
        {
            return FFXI.Memory.Engine.Native.SetFace(apiObject, index, faceId);
        }

        /// <summary>
        /// Writes the entity's head equipment id at entity offset 0xFE.
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="index">Entity index in the client's entity array (0..2303).</param>
        /// <param name="headId">Head equipment id to write.</param>
        /// <returns>true on success; otherwise false.</returns>
        public static bool SetHead(IntPtr apiObject, int index, ushort headId)
        {
            return FFXI.Memory.Engine.Native.SetHead(apiObject, index, headId);
        }

        /// <summary>
        /// Writes the entity's body equipment id at entity offset 0x100.
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="index">Entity index in the client's entity array (0..2303).</param>
        /// <param name="bodyId">Body equipment id to write.</param>
        /// <returns>true on success; otherwise false.</returns>
        public static bool SetBody(IntPtr apiObject, int index, ushort bodyId)
        {
            return FFXI.Memory.Engine.Native.SetBody(apiObject, index, bodyId);
        }

        /// <summary>
        /// Writes the entity's hands equipment id at entity offset 0x102.
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="index">Entity index in the client's entity array (0..2303).</param>
        /// <param name="handsId">Hands equipment id to write.</param>
        /// <returns>true on success; otherwise false.</returns>
        public static bool SetHands(IntPtr apiObject, int index, ushort handsId)
        {
            return FFXI.Memory.Engine.Native.SetHands(apiObject, index, handsId);
        }

        /// <summary>
        /// Writes the entity's legs equipment id at entity offset 0x104.
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="index">Entity index in the client's entity array (0..2303).</param>
        /// <param name="legsId">Legs equipment id to write.</param>
        /// <returns>true on success; otherwise false.</returns>
        public static bool SetLegs(IntPtr apiObject, int index, ushort legsId)
        {
            return FFXI.Memory.Engine.Native.SetLegs(apiObject, index, legsId);
        }

        /// <summary>
        /// Writes the entity's feet equipment id at entity offset 0x106.
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="index">Entity index in the client's entity array (0..2303).</param>
        /// <param name="feetId">Feet equipment id to write.</param>
        /// <returns>true on success; otherwise false.</returns>
        public static bool SetFeet(IntPtr apiObject, int index, ushort feetId)
        {
            return FFXI.Memory.Engine.Native.SetFeet(apiObject, index, feetId);
        }

        /// <summary>
        /// Writes the entity's main weapon equipment id at entity offset 0x108.
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="index">Entity index in the client's entity array (0..2303).</param>
        /// <param name="mainId">Main weapon equipment id to write.</param>
        /// <returns>true on success; otherwise false.</returns>
        public static bool SetMain(IntPtr apiObject, int index, ushort mainId)
        {
            return FFXI.Memory.Engine.Native.SetMain(apiObject, index, mainId);
        }

        /// <summary>
        /// Writes the entity's sub weapon equipment id at entity offset 0x10A.
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="index">Entity index in the client's entity array (0..2303).</param>
        /// <param name="subId">Sub weapon equipment id to write.</param>
        /// <returns>true on success; otherwise false.</returns>
        public static bool SetSub(IntPtr apiObject, int index, ushort subId)
        {
            return FFXI.Memory.Engine.Native.SetSub(apiObject, index, subId);
        }

        /// <summary>
        /// Writes the entity's ranged weapon equipment id at entity offset 0x10C.
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="index">Entity index in the client's entity array (0..2303).</param>
        /// <param name="rangedId">Ranged weapon equipment id to write.</param>
        /// <returns>true on success; otherwise false.</returns>
        public static bool SetRanged(IntPtr apiObject, int index, ushort rangedId)
        {
            return FFXI.Memory.Engine.Native.SetRanged(apiObject, index, rangedId);
        }

        /// <summary>
        /// Writes the entity's model size scalar at entity offset 0x204.
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="index">Entity index in the client's entity array (0..2303).</param>
        /// <param name="size">Model size value to write.</param>
        /// <returns>true on success; otherwise false.</returns>
        public static bool SetModelSize(IntPtr apiObject, int index, float size)
        {
            return FFXI.Memory.Engine.Native.SetModelSize(apiObject, index, size);
        }

        /// <summary>
        /// Writes the entity's costume id at entity offset 0x166.
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="index">Entity index in the client's entity array (0..2303).</param>
        /// <param name="costumeId">Costume id to write.</param>
        /// <returns>true on success; otherwise false.</returns>
        public static bool SetCostumeId(IntPtr apiObject, int index, ushort costumeId)
        {
            return FFXI.Memory.Engine.Native.SetCostumeId(apiObject, index, costumeId);
        }

        /// <summary>
        /// Writes render flag 0 at entity offset 0x120.
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="index">Entity index in the client's entity array (0..2303).</param>
        /// <param name="flag">Flag value to write.</param>
        /// <returns>true on success; otherwise false.</returns>
        public static bool SetRenderFlag00(IntPtr apiObject, int index, uint flag)
        {
            return FFXI.Memory.Engine.Native.SetRenderFlag00(apiObject, index, flag);
        }

        /// <summary>
        /// Writes render flag 1 at entity offset 0x124.
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="index">Entity index in the client's entity array (0..2303).</param>
        /// <param name="flag">Flag value to write.</param>
        /// <returns>true on success; otherwise false.</returns>
        public static bool SetRenderFlag01(IntPtr apiObject, int index, uint flag)
        {
            return FFXI.Memory.Engine.Native.SetRenderFlag01(apiObject, index, flag);
        }

        /// <summary>
        /// Writes render flag 2 at entity offset 0x128.
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="index">Entity index in the client's entity array (0..2303).</param>
        /// <param name="flag">Flag value to write.</param>
        /// <returns>true on success; otherwise false.</returns>
        public static bool SetRenderFlag02(IntPtr apiObject, int index, uint flag)
        {
            return FFXI.Memory.Engine.Native.SetRenderFlag02(apiObject, index, flag);
        }

        /// <summary>
        /// Writes render flag 3 at entity offset 0x12C.
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="index">Entity index in the client's entity array (0..2303).</param>
        /// <param name="flag">Flag value to write.</param>
        /// <returns>true on success; otherwise false.</returns>
        public static bool SetRenderFlag03(IntPtr apiObject, int index, uint flag)
        {
            return FFXI.Memory.Engine.Native.SetRenderFlag03(apiObject, index, flag);
        }

        /// <summary>
        /// Writes render flag 4 at entity offset 0x130.
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="index">Entity index in the client's entity array (0..2303).</param>
        /// <param name="flag">Flag value to write.</param>
        /// <returns>true on success; otherwise false.</returns>
        public static bool SetRenderFlag04(IntPtr apiObject, int index, uint flag)
        {
            return FFXI.Memory.Engine.Native.SetRenderFlag04(apiObject, index, flag);
        }

        /// <summary>
        /// Writes action timer 1 at entity offset 0x11C.
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="index">Entity index in the client's entity array (0..2303).</param>
        /// <param name="timer">Timer value to write.</param>
        /// <returns>true on success; otherwise false.</returns>
        public static bool SetActionTimer1(IntPtr apiObject, int index, ushort timer)
        {
            return FFXI.Memory.Engine.Native.SetActionTimer1(apiObject, index, timer);
        }

        /// <summary>
        /// Writes action timer 2 at entity offset 0x11E.
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="index">Entity index in the client's entity array (0..2303).</param>
        /// <param name="timer">Timer value to write.</param>
        /// <returns>true on success; otherwise false.</returns>
        public static bool SetActionTimer2(IntPtr apiObject, int index, ushort timer)
        {
            return FFXI.Memory.Engine.Native.SetActionTimer2(apiObject, index, timer);
        }

        /// <summary>
        /// Writes the fishing timer at entity offset 0x1DC.
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="index">Entity index in the client's entity array (0..2303).</param>
        /// <param name="timer">Timer value to write.</param>
        /// <returns>true on success; otherwise false.</returns>
        public static bool SetFishingTimer(IntPtr apiObject, int index, ushort timer)
        {
            return FFXI.Memory.Engine.Native.SetFishingTimer(apiObject, index, timer);
        }

        /// <summary>
        /// Writes the entity's X world coordinate through the position sub-struct.
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="index">Entity index in the client's entity array (0..2303).</param>
        /// <param name="pos">X coordinate to write.</param>
        /// <returns>true on success; otherwise false.</returns>
        public static bool SetXPosition(IntPtr apiObject, int index, float pos)
        {
            return FFXI.Memory.Engine.Native.SetXPosition(apiObject, index, pos);
        }

        /// <summary>
        /// Writes the entity's Y world coordinate through the position sub-struct.
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="index">Entity index in the client's entity array (0..2303).</param>
        /// <param name="pos">Y coordinate to write.</param>
        /// <returns>true on success; otherwise false.</returns>
        public static bool SetYPosition(IntPtr apiObject, int index, float pos)
        {
            return FFXI.Memory.Engine.Native.SetYPosition(apiObject, index, pos);
        }

        /// <summary>
        /// Writes the entity's Z world coordinate through the position sub-struct.
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="index">Entity index in the client's entity array (0..2303).</param>
        /// <param name="pos">Z coordinate to write.</param>
        /// <returns>true on success; otherwise false.</returns>
        public static bool SetZPosition(IntPtr apiObject, int index, float pos)
        {
            return FFXI.Memory.Engine.Native.SetZPosition(apiObject, index, pos);
        }

        /// <summary>
        /// Writes the entity's heading value through the position sub-struct.
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="index">Entity index in the client's entity array (0..2303).</param>
        /// <param name="pos">Heading value to write.</param>
        /// <returns>true on success; otherwise false.</returns>
        public static bool SetHPosition(IntPtr apiObject, int index, float pos)
        {
            return FFXI.Memory.Engine.Native.SetHPosition(apiObject, index, pos);
        }

        /// <summary>
        /// Reads whether a fish is on the line. Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <returns>true if a fish is on the line; otherwise false.</returns>
        public static bool HasFishOnLine(IntPtr apiObject)
        {
            return FFXI.Memory.Engine.Native.HasFishOnLine(apiObject);
        }

        /// <summary>
        /// Reads the stamina left of the hooked fish. 0 outside a fight.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <returns>The fish stamina value.</returns>
        public static int GetFishStamina(IntPtr apiObject)
        {
            return FFXI.Memory.Engine.Native.GetFishStamina(apiObject);
        }

        /// <summary>
        /// Always refused and returns false: the client could free the fish record during the write.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="stamina">Stamina value to write.</param>
        /// <returns>true on success; otherwise false.</returns>
        public static bool SetFishStamina(IntPtr apiObject, int stamina)
        {
            return FFXI.Memory.Engine.Native.SetFishStamina(apiObject, stamina);
        }

        /// <summary>
        /// Reads the starting stamina of the hooked fish. 0 outside a fight.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <returns>The fish maximum stamina value.</returns>
        public static int GetFishMaxStamina(IntPtr apiObject)
        {
            return FFXI.Memory.Engine.Native.GetFishMaxStamina(apiObject);
        }

        /// <summary>
        /// Reads the time left in the fight, in 1/60 s, counting down. 0 outside a fight.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <returns>The fish fight time value.</returns>
        public static short GetFishFightTime(IntPtr apiObject)
        {
            return FFXI.Memory.Engine.Native.GetFishFightTime(apiObject);
        }

        /// <summary>
        /// Always refused and returns false: the client could free the fish record during the write.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="time">Fight time value to write.</param>
        /// <returns>true on success; otherwise false.</returns>
        public static bool SetFishFightTime(IntPtr apiObject, short time)
        {
            return FFXI.Memory.Engine.Native.SetFishFightTime(apiObject, time);
        }

        /// <summary>
        /// Reads the first parameter of the hooked fish (movement frequency). Not an item id. 0 outside a fight.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <returns>The first fish id.</returns>
        public static int GetFishId1(IntPtr apiObject)
        {
            return FFXI.Memory.Engine.Native.GetFishId1(apiObject);
        }

        /// <summary>
        /// Reads the second parameter of the hooked fish (damage per correct arrow). Not an item id. 0 outside a fight.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <returns>The second fish id.</returns>
        public static int GetFishId2(IntPtr apiObject)
        {
            return FFXI.Memory.Engine.Native.GetFishId2(apiObject);
        }

        /// <summary>
        /// Reads the third parameter of the hooked fish (arrow delay). Not an item id. 0 outside a fight.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <returns>The third fish id.</returns>
        public static int GetFishId3(IntPtr apiObject)
        {
            return FFXI.Memory.Engine.Native.GetFishId3(apiObject);
        }

        /// <summary>
        /// Reads the fourth parameter of the hooked fish (stamina regained for pressing the wrong direction). Not an item id. 0 outside a fight.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <returns>The fourth fish id.</returns>
        public static int GetFishId4(IntPtr apiObject)
        {
            return FFXI.Memory.Engine.Native.GetFishId4(apiObject);
        }

        /// <summary>
        /// Currently returns false: the field the original library wrote has not been identified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <returns>true on success; otherwise false.</returns>
        public static bool FightFish(IntPtr apiObject)
        {
            return FFXI.Memory.Engine.Native.FightFish(apiObject);
        }

        /// <summary>
        /// Reads the number of occupied slots in the specified inventory container.
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="containerId">0-based container id (bag id).</param>
        /// <returns>The number of items, or 0 if the container is not enabled.</returns>
        public static int GetContainerCount(IntPtr apiObject, int containerId)
        {
            return FFXI.Memory.Engine.Native.GetContainerCount(apiObject, containerId);
        }

        /// <summary>
        /// Reads the maximum slot count of the specified inventory container.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="containerId">0-based container id (bag id).</param>
        /// <returns>The number of usable slots (80 for a full-size bag), or 0 if the player does not have the container.</returns>
        public static int GetContainerMaxCount(IntPtr apiObject, int containerId)
        {
            return FFXI.Memory.Engine.Native.GetContainerMaxCount(apiObject, containerId);
        }

        /// <summary>
        /// Copies the item data for the specified container slot into the supplied buffer.
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="containerId">0-based container id (bag id).</param>
        /// <param name="itemIndex">Zero-based slot index within the container.</param>
        /// <param name="lpBuffer">Output buffer to receive the item struct bytes.</param>
        /// <returns>true on success; otherwise false.</returns>
        public static bool GetContainerItem(IntPtr apiObject, int containerId, int itemIndex, byte[] lpBuffer)
        {
            return FFXI.Memory.Engine.Native.GetContainerItem(apiObject, containerId, itemIndex, lpBuffer);
        }

        /// <summary>
        /// Reads the item equipped in the specified equipment slot. Live-verified on the current game client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="slotId">Equipment slot id (0-based <see cref="EquipmentSlot"/> value).</param>
        /// <param name="lpBuffer">Output buffer to receive the item struct bytes (zeroed for an empty slot).</param>
        /// <returns>true on success (including empty slots); false when the equipment table is unavailable.</returns>
        public static bool GetEquippedItem(IntPtr apiObject, int slotId, byte[] lpBuffer)
        {
            return FFXI.Memory.Engine.Native.GetEquippedItem(apiObject, slotId, lpBuffer);
        }

        /// <summary>
        /// Writes the amount in the open gil entry window. Fails while it is closed or when the amount is above its maximum.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="price">Bazaar price to write.</param>
        /// <returns>true on success; otherwise false.</returns>
        public static bool SetBazaarPrice(IntPtr apiObject, int price)
        {
            return FFXI.Memory.Engine.Native.SetBazaarPrice(apiObject, price);
        }

        /// <summary>
        /// Reads the English name of the item whose description is on screen, from the embedded resources.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="lpBuffer">Output buffer to receive the selected item name.</param>
        /// <param name="nSize">Size of the output buffer.</param>
        /// <returns>The length of the selected item name, or 0.</returns>
        public static uint GetSelectedItemName(IntPtr apiObject, StringBuilder lpBuffer, int nSize)
        {
            return FFXI.Memory.Engine.Native.GetSelectedItemName(apiObject, lpBuffer, nSize);
        }

        /// <summary>
        /// Reads the id of the item whose description is on screen. 0 while none is shown.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <returns>The selected item id.</returns>
        public static uint GetSelectedItemId(IntPtr apiObject)
        {
            return FFXI.Memory.Engine.Native.GetSelectedItemId(apiObject);
        }

        /// <summary>
        /// Reads the bag position of the item whose description is on screen. 0 while none is shown.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <returns>The selected item inventory index.</returns>
        public static uint GetSelectedItemIndex(IntPtr apiObject)
        {
            return FFXI.Memory.Engine.Native.GetSelectedItemIndex(apiObject);
        }

        /// <summary>
        /// Reads the amount in the open quantity window. 0 while it is closed.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <returns>The shop item count.</returns>
        public static uint GetShopItemCount(IntPtr apiObject)
        {
            return FFXI.Memory.Engine.Native.GetShopItemCount(apiObject);
        }

        /// <summary>
        /// Writes the amount in the open quantity window, limited to 1..maximum. Does nothing while it is closed.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="value">Shop item count value to write.</param>
        public static void SetShopItemCount(IntPtr apiObject, byte value)
        {
            FFXI.Memory.Engine.Native.SetShopItemCount(apiObject, value);
        }

        /// <summary>
        /// Reads the largest amount the open quantity window accepts. 0 while it is closed.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <returns>The maximum shop item count.</returns>
        public static uint GetShopItemCountMax(IntPtr apiObject)
        {
            return FFXI.Memory.Engine.Native.GetShopItemCountMax(apiObject);
        }

        /// <summary>
        /// Reads whether any in-game menu is currently open.
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <returns>true if a menu is open; otherwise false.</returns>
        public static bool IsMenuOpen(IntPtr apiObject)
        {
            return FFXI.Memory.Engine.Native.IsMenuOpen(apiObject);
        }

        /// <summary>
        /// Currently returns 0 (no data source located on the current game client).
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <returns>The number of items in the current menu.</returns>
        public static int GetMenuItemsCount(IntPtr apiObject)
        {
            return FFXI.Memory.Engine.Native.GetMenuItemsCount(apiObject);
        }

        /// <summary>
        /// Currently returns 0 (no data source located on the current game client).
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <returns>The currently selected menu index.</returns>
        public static int GetMenuIndex(IntPtr apiObject)
        {
            return FFXI.Memory.Engine.Native.GetMenuIndex(apiObject);
        }

        /// <summary>
        /// Currently returns false (no data source located on the current game client).
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="index">Menu index to select.</param>
        /// <returns>true on success; otherwise false.</returns>
        public static bool SetMenuIndex(IntPtr apiObject, int index)
        {
            return FFXI.Memory.Engine.Native.SetMenuIndex(apiObject, index);
        }

        /// <summary>
        /// Copies the current menu name string into the supplied buffer.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="lpBuffer">Output buffer to receive the string bytes.</param>
        /// <param name="size">Size of the output buffer in bytes.</param>
        /// <returns>true on success; otherwise false.</returns>
        public static bool GetMenuName(IntPtr apiObject, byte[] lpBuffer, int size)
        {
            return FFXI.Memory.Engine.Native.GetMenuName(apiObject, lpBuffer, size);
        }

        /// <summary>
        /// Copies the current menu help name string into the supplied buffer.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="lpBuffer">Output buffer to receive the string bytes.</param>
        /// <param name="size">Size of the output buffer in bytes.</param>
        /// <returns>true on success; otherwise false.</returns>
        public static bool GetMenuHelpName(IntPtr apiObject, byte[] lpBuffer, int size)
        {
            return FFXI.Memory.Engine.Native.GetMenuHelpName(apiObject, lpBuffer, size);
        }

        /// <summary>
        /// Currently returns false (no data source located on the current game client).
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="lpBuffer">Output buffer to receive the help string bytes.</param>
        /// <param name="size">Size of the output buffer in bytes.</param>
        /// <returns>true on success; otherwise false.</returns>
        public static bool GetMenuHelpString(IntPtr apiObject, byte[] lpBuffer, int size)
        {
            return FFXI.Memory.Engine.Native.GetMenuHelpString(apiObject, lpBuffer, size);
        }

        /// <summary>
        /// Copies alliance leader ids and derived party visibility/count bytes into the supplied buffer.
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="lpBuffer">Output buffer to receive the alliance info bytes.</param>
        /// <returns>true on success; otherwise false.</returns>
        public static bool GetAllianceInfo(IntPtr apiObject, byte[] lpBuffer)
        {
            return FFXI.Memory.Engine.Native.GetAllianceInfo(apiObject, lpBuffer);
        }

        /// <summary>
        /// Copies the live party member records into the supplied buffer.
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="lpBuffer">Output buffer to receive the party member bytes.</param>
        /// <returns>true on success; otherwise false.</returns>
        public static bool GetPartyMembers(IntPtr apiObject, byte[] lpBuffer)
        {
            return FFXI.Memory.Engine.Native.GetPartyMembers(apiObject, lpBuffer);
        }

        /// <summary>
        /// Copies the live player info struct into the supplied buffer.
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="lpBuffer">Output buffer to receive the player info bytes.</param>
        /// <returns>true on success; otherwise false.</returns>
        public static bool GetPlayerInfo(IntPtr apiObject, byte[] lpBuffer)
        {
            return FFXI.Memory.Engine.Native.GetPlayerInfo(apiObject, lpBuffer);
        }

        /// <summary>
        /// Reads the local player's current zone id.
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <returns>The zone id.</returns>
        public static int GetPlayerZone(IntPtr apiObject)
        {
            return FFXI.Memory.Engine.Native.GetPlayerZone(apiObject);
        }

        /// <summary>
        /// Gets the camera view mode; 0 when it cannot be read.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <returns>0 = third person, 1 = first person.</returns>
        public static int GetPlayerViewMode(IntPtr apiObject)
        {
            return FFXI.Memory.Engine.Native.GetPlayerViewMode(apiObject);
        }

        /// <summary>
        /// Switches the camera to first person.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="viewMode">1 = first person. Other values are refused.</param>
        /// <returns>true on success; otherwise false.</returns>
        public static bool SetPlayerViewMode(IntPtr apiObject, int viewMode)
        {
            return FFXI.Memory.Engine.Native.SetPlayerViewMode(apiObject, viewMode);
        }

        /// <summary>
        /// Reads the local player's server-assigned entity id.
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <returns>The player server id.</returns>
        public static int GetPlayerServerId(IntPtr apiObject)
        {
            return FFXI.Memory.Engine.Native.GetPlayerServerId(apiObject);
        }

        /// <summary>
        /// Reads the local player's login status (0 = logged out, 2 = in game).
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <returns>The login status value.</returns>
        public static int GetPlayerLoginStatus(IntPtr apiObject)
        {
            return FFXI.Memory.Engine.Native.GetPlayerLoginStatus(apiObject);
        }

        /// <summary>
        /// Reads the master level (0-50) for a job id (1-22).
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="jobId">Job id (1 = WAR .. 22 = RUN).</param>
        /// <returns>The master level, or 0 when unreadable/not mastered.</returns>
        public static int GetMasterLevel(IntPtr apiObject, int jobId)
        {
            return FFXI.Memory.Engine.Native.GetMasterLevel(apiObject, jobId);
        }

        /// <summary>
        /// Reads one allocated merit rank from the local player's job merit records.
        /// Live-verified on the current client through Windower/LuaCore.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="jobId">Job id (1 = WAR .. 22 = RUN).</param>
        /// <param name="meritGroup">Merit group (1 or 2).</param>
        /// <param name="meritIndex">Zero-based merit index within the job's group.</param>
        /// <returns>The allocated rank, or 0 when unallocated, invalid, or unreadable.</returns>
        public static int GetMeritRank(IntPtr apiObject, int jobId, int meritGroup, int meritIndex)
        {
            return FFXI.Memory.Engine.Native.GetMeritRank(apiObject, jobId, meritGroup, meritIndex);
        }

        /// <summary>
        /// Reads the current main job's exemplar point progress: points into the current
        /// master level and points needed for the next. Tracks the main job only and goes
        /// stale on a non-mastered main job — gate on 2100 spent job points.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="current">Points into the current master level.</param>
        /// <param name="needed">Points required for the next master level.</param>
        /// <returns>True when the read succeeded.</returns>
        public static bool GetExemplarInfo(IntPtr apiObject, out uint current, out uint needed)
        {
            return FFXI.Memory.Engine.Native.GetExemplarInfo(apiObject, out current, out needed);
        }

        /// <summary>
        /// Reads the joblevels[24] array from the player struct: level per job,
        /// index = job id (slot 0 unused, jobs 1..22).
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="buffer">Output buffer (at least 24 bytes).</param>
        /// <returns>true when the player struct was readable; otherwise false.</returns>
        public static bool GetJobLevels(IntPtr apiObject, byte[] buffer)
        {
            return FFXI.Memory.Engine.Native.GetJobLevels(apiObject, buffer);
        }

        /// <summary>
        /// Tests whether the specified key item id is set in the key-item bitmask.
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="id">Key item id to test.</param>
        /// <returns>true if the key item is possessed; otherwise false.</returns>
        public static bool HasKeyItem(IntPtr apiObject, uint id)
        {
            return FFXI.Memory.Engine.Native.HasKeyItem(apiObject, id);
        }

        /// <summary>
        /// Tests whether the specified ability id is learned.
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="id">Ability id to test; accepts both the raw id (Windower's
        /// job_abilities id, e.g. 163 for Nightingale) and the resource <see cref="IAbility.ID"/>
        /// (raw id + 512, e.g. 675) — the two are mapped to the same mask bit.</param>
        /// <returns>true if the ability is learned; otherwise false.</returns>
        public static bool HasAbility(IntPtr apiObject, uint id)
        {
            return FFXI.Memory.Engine.Native.HasAbility(apiObject, id);
        }

        /// <summary>
        /// Tests whether the specified spell id is learned.
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="id">Spell id to test.</param>
        /// <returns>true if the spell is learned; otherwise false.</returns>
        public static bool HasSpell(IntPtr apiObject, uint id)
        {
            return FFXI.Memory.Engine.Native.HasSpell(apiObject, id);
        }

        /// <summary>
        /// Tests whether the current jobs have the specified trait.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="id">Trait number (0..511), or the native id (number + 1536).</param>
        /// <returns>true if the trait is learned; otherwise false.</returns>
        public static bool HasTrait(IntPtr apiObject, uint id)
        {
            return FFXI.Memory.Engine.Native.HasTrait(apiObject, id);
        }

        /// <summary>
        /// Tests whether the specified blood pact or Ready move is available now. Other pet commands, such as Deploy or
        /// Fight, are job abilities.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="id">Number (0..511), which is the Windower id minus 512, or the native id (number + 1024).</param>
        /// <returns>true if the command is available; otherwise false.</returns>
        public static bool HasPetCommand(IntPtr apiObject, uint id)
        {
            return FFXI.Memory.Engine.Native.HasPetCommand(apiObject, id);
        }

        /// <summary>
        /// Tests whether the specified weapon skill is available with the current jobs and weapon.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="id">Weapon skill id to test.</param>
        /// <returns>true if the weapon skill is learned; otherwise false.</returns>
        public static bool HasWeaponSkill(IntPtr apiObject, uint id)
        {
            return FFXI.Memory.Engine.Native.HasWeaponSkill(apiObject, id);
        }

        /// <summary>
        /// Copies the 6-byte job-points record for the specified job into the supplied buffer.
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="jobId">Job id (1..22).</param>
        /// <param name="buffer">Output buffer (at least 6 bytes) to receive CapacityPoints, JobPoints, and SpentJobPoints.</param>
        /// <returns>true on success; otherwise false.</returns>
        public static bool GetJobPoints(IntPtr apiObject, int jobId, byte[] buffer)
        {
            return FFXI.Memory.Engine.Native.GetJobPoints(apiObject, jobId, buffer);
        }

        /// <summary>
        /// Currently returns 0 (no data source located on the current game client).
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <returns>The pet TP value.</returns>
        public static uint GetPetTP(IntPtr apiObject)
        {
            return FFXI.Memory.Engine.Native.GetPetTP(apiObject);
        }

        /// <summary>
        /// Currently returns false (no data source located on the current game client).
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="buffer">Output buffer to receive the blue magic spell set bytes.</param>
        /// <returns>true on success; otherwise false.</returns>
        public static bool GetSetBlueMagicSpells(IntPtr apiObject, byte[] buffer)
        {
            return FFXI.Memory.Engine.Native.GetSetBlueMagicSpells(apiObject, buffer);
        }

        /// <summary>
        /// Reads the ability id mapped to the specified recast slot index.
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="index">Recast slot index.</param>
        /// <returns>The ability id, or 0 if none.</returns>
        public static int GetAbilityId(IntPtr apiObject, int index)
        {
            return FFXI.Memory.Engine.Native.GetAbilityId(apiObject, index);
        }

        /// <summary>
        /// Reads the remaining recast time in seconds for the ability at the specified slot.
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="index">Recast slot index.</param>
        /// <returns>Remaining recast time in seconds, or 0 if ready.</returns>
        public static int GetAbilityRecast(IntPtr apiObject, int index)
        {
            return FFXI.Memory.Engine.Native.GetAbilityRecast(apiObject, index);
        }

        /// <summary>
        /// Reads the remaining recast time in seconds for the spell at the specified slot.
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="index">Recast slot index.</param>
        /// <returns>Remaining recast time in seconds, or 0 if ready.</returns>
        public static int GetSpellRecast(IntPtr apiObject, int index)
        {
            return FFXI.Memory.Engine.Native.GetSpellRecast(apiObject, index);
        }

        /// <summary>
        /// Copies the live target and sub-target information into the supplied buffer.
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="lpBuffer">Output buffer to receive the target info bytes.</param>
        /// <returns>true on success; otherwise false.</returns>
        public static bool GetTargetInfo(IntPtr apiObject, byte[] lpBuffer)
        {
            return FFXI.Memory.Engine.Native.GetTargetInfo(apiObject, lpBuffer);
        }

        /// <summary>
        /// Sets (or with index 0, clears) the main target by calling the game's own
        /// target setter via remote thread. Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="index">Entity index (0..2303) to target; 0 clears the target.</param>
        /// <returns>true on success; otherwise false.</returns>
        public static bool SetTarget(IntPtr apiObject, int index)
        {
            return FFXI.Memory.Engine.Native.SetTarget(apiObject, index);
        }

        // NB: the target picker/setter DETOURS (InstallTargetPicker, SetTargetOverride,
        // stats) moved to the separate FFXI.Hooks assembly — FFXI.Memory never patches
        // game code.

        /// <summary>
        /// Reads whether the NPC trade window is open.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <returns>true if the trade menu is open; otherwise false.</returns>
        public static bool IsTradeMenuOpen(IntPtr apiObject)
        {
            return FFXI.Memory.Engine.Native.IsTradeMenuOpen(apiObject);
        }

        /// <summary>
        /// Reads the item id in an NPC trade slot (0..7). 0 while the window is closed.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="index">Trade slot index.</param>
        /// <returns>The item id in the specified trade slot.</returns>
        public static ushort GetTradeItemId(IntPtr apiObject, int index)
        {
            return FFXI.Memory.Engine.Native.GetTradeItemId(apiObject, index);
        }

        /// <summary>
        /// Reads the inventory position of the item in an NPC trade slot (0..7). 0 while the window is closed.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="index">Trade slot index.</param>
        /// <returns>The inventory index in the specified trade slot.</returns>
        public static byte GetTradeItemIndex(IntPtr apiObject, int index)
        {
            return FFXI.Memory.Engine.Native.GetTradeItemIndex(apiObject, index);
        }

        /// <summary>
        /// Reads the amount in an NPC trade slot (0..7). 0 while the window is closed.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="index">Trade slot index.</param>
        /// <returns>The item count in the specified trade slot.</returns>
        public static byte GetTradeItemCount(IntPtr apiObject, int index)
        {
            return FFXI.Memory.Engine.Native.GetTradeItemCount(apiObject, index);
        }

        /// <summary>
        /// Fills an NPC trade slot (0..7), or clears it when all three values are 0. Fails while the window is closed.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="index">Trade slot index.</param>
        /// <param name="itemId">Item id to write.</param>
        /// <param name="itemIndex">Inventory index to write.</param>
        /// <param name="itemCount">Item count to write.</param>
        /// <returns>true on success; otherwise false.</returns>
        public static bool SetTradeItem(IntPtr apiObject, int index, ushort itemId, byte itemIndex, byte itemCount)
        {
            return FFXI.Memory.Engine.Native.SetTradeItem(apiObject, index, itemId, itemIndex, itemCount);
        }

        /// <summary>
        /// Reads the current weather id.
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <returns>The weather id.</returns>
        public static int GetCurrentWeather(IntPtr apiObject)
        {
            return FFXI.Memory.Engine.Native.GetCurrentWeather(apiObject);
        }

        /// <summary>
        /// Looks up an ability resource by id from the embedded database.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="id">Ability id.</param>
        /// <returns>A pointer to the ability resource struct, or a pointer to a zeroed struct if not found.</returns>
        public static IntPtr GetAbilityById(IntPtr apiObject, uint id)
        {
            return FFXI.Memory.Engine.Native.GetAbilityById(apiObject, id);
        }

        /// <summary>
        /// Looks up an ability resource by name from the embedded database.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="name">Ability name.</param>
        /// <param name="languageId">Language id for the lookup.</param>
        /// <returns>A pointer to the ability resource struct, or a pointer to a zeroed struct if not found.</returns>
        public static IntPtr GetAbilityByName(IntPtr apiObject, string name, int languageId)
        {
            return FFXI.Memory.Engine.Native.GetAbilityByName(apiObject, name, languageId);
        }

        /// <summary>
        /// Looks up an ability resource by timer id from the embedded database.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="id">Ability timer id.</param>
        /// <returns>A pointer to the ability resource struct, or a pointer to a zeroed struct if not found.</returns>
        public static IntPtr GetAbilityByTimerId(IntPtr apiObject, uint id)
        {
            return FFXI.Memory.Engine.Native.GetAbilityByTimerId(apiObject, id);
        }

        /// <summary>
        /// Looks up a spell resource by id from the embedded database.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="id">Spell id.</param>
        /// <returns>A pointer to the spell resource struct, or a pointer to a zeroed struct if not found.</returns>
        public static IntPtr GetSpellById(IntPtr apiObject, uint id)
        {
            return FFXI.Memory.Engine.Native.GetSpellById(apiObject, id);
        }

        /// <summary>
        /// Looks up a spell resource by name from the embedded database.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="name">Spell name.</param>
        /// <param name="languageId">Language id for the lookup.</param>
        /// <returns>A pointer to the spell resource struct, or a pointer to a zeroed struct if not found.</returns>
        public static IntPtr GetSpellByName(IntPtr apiObject, string name, int languageId)
        {
            return FFXI.Memory.Engine.Native.GetSpellByName(apiObject, name, languageId);
        }

        /// <summary>
        /// Looks up an item resource by id from the embedded database.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="id">Item id.</param>
        /// <returns>A pointer to the item resource struct, or a pointer to a zeroed struct if not found.</returns>
        public static IntPtr GetItemById(IntPtr apiObject, uint id)
        {
            return FFXI.Memory.Engine.Native.GetItemById(apiObject, id);
        }

        /// <summary>
        /// Looks up an item resource by name from the embedded database.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="name">Item name.</param>
        /// <param name="languageId">Language id for the lookup.</param>
        /// <returns>A pointer to the item resource struct, or a pointer to a zeroed struct if not found.</returns>
        public static IntPtr GetItemByName(IntPtr apiObject, string name, int languageId)
        {
            return FFXI.Memory.Engine.Native.GetItemByName(apiObject, name, languageId);
        }

        /// <summary>
        /// Currently returns <see cref="IntPtr.Zero"/> (no data source located on the current game client).
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="table">String table name.</param>
        /// <param name="index">String table index.</param>
        /// <param name="languageId">Language id for the lookup.</param>
        /// <returns>A pointer to the string, or <see cref="IntPtr.Zero"/>.</returns>
        public static IntPtr GetString(IntPtr apiObject, string table, uint index, int languageId)
        {
            return FFXI.Memory.Engine.Native.GetString(apiObject, table, index, languageId);
        }

        /// <summary>
        /// Currently returns 0 (no data source located on the current game client).
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="table">String table name.</param>
        /// <param name="name">String to search for.</param>
        /// <param name="languageId">Language id for the lookup.</param>
        /// <returns>The string table index, or 0 if not found.</returns>
        public static uint GetStringIndex(IntPtr apiObject, string table, string name, int languageId)
        {
            return FFXI.Memory.Engine.Native.GetStringIndex(apiObject, table, name, languageId);
        }

        /// <summary>
        /// Currently does nothing (text-object overlay not ported; no data source located on the current game client).
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="name">Text object name.</param>
        public static void CreateTextObject(IntPtr apiObject, string name)
        {
            FFXI.Memory.Engine.Native.CreateTextObject(apiObject, name);
        }

        /// <summary>
        /// Currently does nothing (text-object overlay not ported; no data source located on the current game client).
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="name">Text object name.</param>
        public static void DeleteTextObject(IntPtr apiObject, string name)
        {
            FFXI.Memory.Engine.Native.DeleteTextObject(apiObject, name);
        }

        /// <summary>
        /// Currently does nothing (text-object overlay not ported; no data source located on the current game client).
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="name">Text object name.</param>
        /// <param name="text">Text to display.</param>
        public static void SetText(IntPtr apiObject, string name, string text)
        {
            FFXI.Memory.Engine.Native.SetText(apiObject, name, text);
        }

        /// <summary>
        /// Currently does nothing (text-object overlay not ported; no data source located on the current game client).
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="name">Text object name.</param>
        /// <param name="visible">true to show; false to hide.</param>
        public static void SetVisibility(IntPtr apiObject, string name, bool visible)
        {
            FFXI.Memory.Engine.Native.SetVisibility(apiObject, name, visible);
        }

        /// <summary>
        /// Currently does nothing (text-object overlay not ported; no data source located on the current game client).
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="name">Text object name.</param>
        /// <param name="font">Font name.</param>
        /// <param name="height">Font height.</param>
        public static void SetFont(IntPtr apiObject, string name, string font, int height)
        {
            FFXI.Memory.Engine.Native.SetFont(apiObject, name, font, height);
        }

        /// <summary>
        /// Currently does nothing (text-object overlay not ported; no data source located on the current game client).
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="name">Text object name.</param>
        /// <param name="a">Alpha component.</param>
        /// <param name="r">Red component.</param>
        /// <param name="g">Green component.</param>
        /// <param name="b">Blue component.</param>
        public static void SetColor(IntPtr apiObject, string name, byte a, byte r, byte g, byte b)
        {
            FFXI.Memory.Engine.Native.SetColor(apiObject, name, a, r, g, b);
        }

        /// <summary>
        /// Currently does nothing (text-object overlay not ported; no data source located on the current game client).
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="name">Text object name.</param>
        /// <param name="x">Screen X coordinate.</param>
        /// <param name="y">Screen Y coordinate.</param>
        public static void SetLocation(IntPtr apiObject, string name, float x, float y)
        {
            FFXI.Memory.Engine.Native.SetLocation(apiObject, name, x, y);
        }

        /// <summary>
        /// Currently does nothing (text-object overlay not ported; no data source located on the current game client).
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="name">Text object name.</param>
        /// <param name="bold">true to enable bold; false to disable.</param>
        public static void SetBold(IntPtr apiObject, string name, bool bold)
        {
            FFXI.Memory.Engine.Native.SetBold(apiObject, name, bold);
        }

        /// <summary>
        /// Currently does nothing (text-object overlay not ported; no data source located on the current game client).
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="name">Text object name.</param>
        /// <param name="italic">true to enable italic; false to disable.</param>
        public static void SetItalic(IntPtr apiObject, string name, bool italic)
        {
            FFXI.Memory.Engine.Native.SetItalic(apiObject, name, italic);
        }

        /// <summary>
        /// Currently does nothing (text-object overlay not ported; no data source located on the current game client).
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="name">Text object name.</param>
        /// <param name="a">Alpha component.</param>
        /// <param name="r">Red component.</param>
        /// <param name="g">Green component.</param>
        /// <param name="b">Blue component.</param>
        public static void SetBGColor(IntPtr apiObject, string name, byte a, byte r, byte g, byte b)
        {
            FFXI.Memory.Engine.Native.SetBGColor(apiObject, name, a, r, g, b);
        }

        /// <summary>
        /// Currently does nothing (text-object overlay not ported; no data source located on the current game client).
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="name">Text object name.</param>
        /// <param name="size">Border size.</param>
        public static void SetBGBorderSize(IntPtr apiObject, string name, float size)
        {
            FFXI.Memory.Engine.Native.SetBGBorderSize(apiObject, name, size);
        }

        /// <summary>
        /// Currently does nothing (text-object overlay not ported; no data source located on the current game client).
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="name">Text object name.</param>
        /// <param name="visible">true to show the background; false to hide.</param>
        public static void SetBGVisibility(IntPtr apiObject, string name, bool visible)
        {
            FFXI.Memory.Engine.Native.SetBGVisibility(apiObject, name, visible);
        }

        /// <summary>
        /// Currently does nothing (text-object overlay not ported; no data source located on the current game client).
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="name">Text object name.</param>
        /// <param name="rightjustified">true to right-justify; false to left-justify.</param>
        public static void SetRightJustified(IntPtr apiObject, string name, bool rightjustified)
        {
            FFXI.Memory.Engine.Native.SetRightJustified(apiObject, name, rightjustified);
        }

        /// <summary>
        /// Currently does nothing (no data source located on the current game client).
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        public static void FlushCommands(IntPtr apiObject)
        {
            FFXI.Memory.Engine.Native.FlushCommands(apiObject);
        }

        /// <summary>
        /// Sends a key up/down event through the Windower shared-memory keyboard section.
        /// The event is dropped without notice when the channel is unavailable or busy; use
        /// <see cref="TrySetKey"/> to find out.
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="key">Virtual key code.</param>
        /// <param name="down">true for key-down; false for key-up.</param>
        public static void SetKey(IntPtr apiObject, byte key, bool down)
        {
            FFXI.Memory.Engine.Native.SetKey(apiObject, key, down);
        }

        /// <summary>
        /// Attempts to queue a key up/down event in the Windower shared-memory keyboard section.
        /// Unlike <see cref="SetKey"/>, reports when the channel is unavailable or busy, so that a
        /// key-up can be sent again instead of leaving the key held.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="key">Virtual key code.</param>
        /// <param name="down">true for key-down; false for key-up.</param>
        /// <param name="error">Reason the event was not queued; null on success.</param>
        /// <returns>True only after the event has been written to the shared-memory channel.</returns>
        public static bool TrySetKey(IntPtr apiObject, byte key, bool down, out string error)
        {
            return FFXI.Memory.Engine.Native.TrySetKey(apiObject, key, down, out error);
        }

        /// <summary>
        /// Blocks or unblocks all keyboard and mouse input to the system via user32 BlockInput.
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="block">true to block input; false to unblock.</param>
        public static void BlockInput(IntPtr apiObject, bool block)
        {
            FFXI.Memory.Engine.Native.BlockInput(apiObject, block);
        }

        /// <summary>
        /// Sends a string to the game client through the Windower shared-memory keyboard section.
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="str">String to send.</param>
        public static void SendString(IntPtr apiObject, string str)
        {
            FFXI.Memory.Engine.Native.SendString(apiObject, str);
        }

        /// <summary>
        /// Attempts to queue a string in the Windower shared-memory keyboard section.
        /// Unlike <see cref="SendString"/>, reports when the channel is unavailable or busy.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="str">String to send.</param>
        /// <param name="error">Reason the command was not queued; null on success.</param>
        /// <returns>True only after the command has been written to the shared-memory channel.</returns>
        public static bool TrySendString(IntPtr apiObject, string str, out string error)
        {
            return FFXI.Memory.Engine.Native.TrySendString(apiObject, str, out error);
        }

        /// <summary>
        /// Reads whether a new console command is available from the Windower shared-memory console section.
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <returns>1 if a new command is available; otherwise 0.</returns>
        public static int ConsoleIsNewCommand(IntPtr apiObject)
        {
            return FFXI.Memory.Engine.Native.ConsoleIsNewCommand(apiObject);
        }

        /// <summary>
        /// Reads the number of arguments in the pending console command.
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <returns>The argument count.</returns>
        public static int ConsoleGetArgCount(IntPtr apiObject)
        {
            return FFXI.Memory.Engine.Native.ConsoleGetArgCount(apiObject);
        }

        /// <summary>
        /// Copies the specified console command argument into the supplied buffer.
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="index">Zero-based argument index.</param>
        /// <param name="lpBuffer">Output buffer to receive the argument bytes.</param>
        /// <param name="size">Size of the output buffer in bytes.</param>
        /// <returns>The argument length, or 0 on failure.</returns>
        public static int ConsoleGetArg(IntPtr apiObject, int index, byte[] lpBuffer, int size)
        {
            return FFXI.Memory.Engine.Native.ConsoleGetArg(apiObject, index, lpBuffer, size);
        }

        /// <summary>
        /// Reads the raw 64-bit Vana'diel time value (Vana'diel seconds since epoch).
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <returns>The raw Vana'diel time value.</returns>
        public static ulong GetRawVanaTime(IntPtr apiObject)
        {
            return FFXI.Memory.Engine.Native.GetRawVanaTime(apiObject);
        }

        /// <summary>
        /// Formats the current Vana'diel time as "HH:MM:SS" and copies it into the supplied StringBuilder.
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <param name="lpBuffer">StringBuilder to receive the formatted time.</param>
        /// <param name="nSize">Maximum size of the output string.</param>
        /// <returns>The length of the formatted string.</returns>
        public static uint GetCurrentTimestamp(IntPtr apiObject, StringBuilder lpBuffer, int nSize)
        {
            return FFXI.Memory.Engine.Native.GetCurrentTimestamp(apiObject, lpBuffer, nSize);
        }

        /// <summary>
        /// Reads the current Vana'diel hour (0..23).
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <returns>The current hour.</returns>
        public static uint GetCurrentHour(IntPtr apiObject)
        {
            return FFXI.Memory.Engine.Native.GetCurrentHour(apiObject);
        }

        /// <summary>
        /// Reads the current Vana'diel minute (0..59).
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <returns>The current minute.</returns>
        public static uint GetCurrentMinute(IntPtr apiObject)
        {
            return FFXI.Memory.Engine.Native.GetCurrentMinute(apiObject);
        }

        /// <summary>
        /// Reads the current Vana'diel second (0..59).
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <returns>The current second.</returns>
        public static uint GetCurrentSecond(IntPtr apiObject)
        {
            return FFXI.Memory.Engine.Native.GetCurrentSecond(apiObject);
        }

        /// <summary>
        /// Reads the current moon phase id (0..11, where 0 = New and 6 = Full).
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <returns>The moon phase id.</returns>
        public static uint GetCurrentMoonPhase(IntPtr apiObject)
        {
            return FFXI.Memory.Engine.Native.GetCurrentMoonPhase(apiObject);
        }

        /// <summary>
        /// Reads the current moon illumination percentage (0..100).
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <returns>The moon percentage.</returns>
        public static uint GetCurrentMoonPercent(IntPtr apiObject)
        {
            return FFXI.Memory.Engine.Native.GetCurrentMoonPercent(apiObject);
        }

        /// <summary>
        /// Reads the current Vana'diel weekday (0 = Firesday .. 7 = Darksday).
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <returns>The weekday id.</returns>
        public static uint GetCurrentWeekDay(IntPtr apiObject)
        {
            return FFXI.Memory.Engine.Native.GetCurrentWeekDay(apiObject);
        }

        /// <summary>
        /// Reads the current Vana'diel day of month (1..30).
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <returns>The day of month.</returns>
        public static uint GetCurrentDay(IntPtr apiObject)
        {
            return FFXI.Memory.Engine.Native.GetCurrentDay(apiObject);
        }

        /// <summary>
        /// Reads the current Vana'diel month (1..12).
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <returns>The month.</returns>
        public static uint GetCurrentMonth(IntPtr apiObject)
        {
            return FFXI.Memory.Engine.Native.GetCurrentMonth(apiObject);
        }

        /// <summary>
        /// Reads the current Vana'diel year (1-based; 1516 on 2026-11-12).
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="apiObject">The opaque instance handle.</param>
        /// <returns>The year.</returns>
        public static uint GetCurrentYear(IntPtr apiObject)
        {
            return FFXI.Memory.Engine.Native.GetCurrentYear(apiObject);
        }

    }
}

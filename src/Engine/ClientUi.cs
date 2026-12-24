// ClientUi: readers and writers for the client's own window objects, the inventory block and the
// fish record. Layouts come from the client's code; see docs/maps.md for provenance and for what
// has and has not been checked in game.
using System;

namespace FFXI.Memory.Engine
{
    internal static class ClientUi
    {
        /// <summary>Slots exposed by the trade and craft APIs. The craft window itself has ten.</summary>
        public const int ITEM_SLOTS = 8;

        /// <summary>
        /// Returns the window object behind a global while its window is open, otherwise 0. The object
        /// outlives the window and keeps old values, so closed windows must never be read.
        /// </summary>
        public static uint OpenWindow(Instance inst, uint slot)
        {
            if (inst == null || slot == 0) return 0;
            uint window = inst.Mem.Read32(slot);
            byte[] header = window != 0 ? inst.Mem.Read(window, 0x0C) : null;
            if (header == null) return 0;
            uint vtable = BitConverter.ToUInt32(header, 0);
            if (vtable < inst.Mem.FxBase || vtable - inst.Mem.FxBase >= inst.Mem.FxSize) return 0;
            return BitConverter.ToUInt32(header, 8) != 0 ? window : 0;
        }

        public static byte ReadU8(Instance inst, uint window, uint offset)
        {
            byte[] b = window != 0 ? inst.Mem.Read(window + offset, 1) : null;
            return b != null ? b[0] : (byte)0;
        }

        public static ushort ReadU16(Instance inst, uint window, uint offset)
        {
            byte[] b = window != 0 ? inst.Mem.Read(window + offset, 2) : null;
            return b != null ? BitConverter.ToUInt16(b, 0) : (ushort)0;
        }

        public static uint ReadU32(Instance inst, uint window, uint offset)
        {
            return window != 0 ? inst.Mem.Read32(window + offset) : 0;
        }

        /// <summary>
        /// An empty slot is all zeros; anything else needs an item, a bag position and an amount.
        /// </summary>
        public static bool ValidItem(ushort itemId, byte itemIndex, byte itemCount)
        {
            if (itemId == 0) return itemIndex == 0 && itemCount == 0;
            return itemId != 0xFFFF && itemIndex >= 1 && itemIndex < DataSources.SLOT_COUNT
                && itemCount >= 1 && itemCount <= 99;
        }

        // ---------- NPC trade window ("handover") ----------
        // +0x18 + slot*4: item id u16, inventory index u8, count u8.
        public const uint TRADE_ITEMS = 0x18;

        // ---------- synthesis window ("tskill1") ----------
        public const uint CRAFT_INDEXES = 0x15;   // u8 each
        public const uint CRAFT_IDS = 0x22;       // u16 each
        public const uint CRAFT_COUNTS = 0x36;    // u8 each

        // ---------- quantity window ("itemctrl") ----------
        public const uint QUANTITY_MAX = 0x22;     // u8
        public const uint QUANTITY_CURRENT = 0x23; // u8, the client keeps it within 1..max

        // ---------- item description window ("iteminfo") ----------
        public const uint ITEMINFO_RECORD = 0x1C; // -> item record
        public const uint ITEMINFO_INDEX = 0x26;  // u8 bag position
        public const uint ITEM_RECORD_ID = 0xB0;  // u16

        // ---------- gil window ("moneyctr") ----------
        public const uint GIL_MAX = 0x24;         // u32
        public const uint GIL_VALUE = 0x28;       // u32

        // ---------- event dialog ("query") ----------
        private const uint DIALOG_FIRST_OPTION = 0x14; // -> list node: +0 next node, +0x10 option
        private const uint OPTION_NODE_DATA = 0x10;
        private const uint OPTION_NUMBER = 0x104;     // u16, 1-based position in the raw text
        private const uint DIALOG_MAX_OPTIONS = 64;
        public const uint DIALOG_OPTION_COUNT = 0x24; // u32, options on screen
        public const uint DIALOG_INDEX = 0x30;        // u16, 0-based
        public const uint DIALOG_ID = 0x34;           // u32, see Native.GetDialogId
        public const int DIALOG_TEXT_SIZE = 0x6EC;    // up to the next global the event code uses

        /// <summary>
        /// Position in the raw text (0-based) of every option on screen, in screen order. The client numbers
        /// all options of the text but only adds those the event allows. Null when the list is unreadable.
        /// </summary>
        public static int[] VisibleOptions(Instance inst, uint window)
        {
            uint count = ReadU32(inst, window, DIALOG_OPTION_COUNT);
            if (window == 0 || count == 0 || count > DIALOG_MAX_OPTIONS) return null;

            var result = new int[count];
            uint node = ReadU32(inst, window, DIALOG_FIRST_OPTION);
            int previous = -1;
            for (int i = 0; i < result.Length; i++)
            {
                uint option = ReadU32(inst, node, OPTION_NODE_DATA);
                int position = ReadU16(inst, option, OPTION_NUMBER) - 1;
                if (position <= previous) return null; // closed node, or the list changed while reading
                result[i] = previous = position;
                node = ReadU32(inst, node, 0);
            }
            return node == 0 ? result : null;
        }

        // ---------- inventory block ----------
        private const uint INVENTORY_BAG_SIZES = 0x19891;   // u8 per bag, includes the unused slot 0
        private const uint INVENTORY_CRAFT_STATE = 0x19DD4; // u32: 1 = request sent, 2 = synthesis running

        private static uint InventoryBlock(Instance inst)
        {
            uint slot = inst != null ? inst.Mem.Anchors.InventoryPointer : 0;
            return slot != 0 ? inst.Mem.Read32(slot) : 0;
        }

        /// <summary>Number of usable slots in a bag, or 0 when the bag is not available or unreadable.</summary>
        public static int BagCapacity(Instance inst, int bag)
        {
            if (bag < 0 || bag >= DataSources.BAG_COUNT) return 0;
            int size = ReadU8(inst, InventoryBlock(inst), INVENTORY_BAG_SIZES + (uint)bag);
            return size >= 1 && size <= DataSources.SLOT_COUNT ? size - 1 : 0;
        }

        public static bool IsCrafting(Instance inst)
        {
            return ReadU32(inst, InventoryBlock(inst), INVENTORY_CRAFT_STATE) == 2;
        }

        // ---------- fish ----------
        public const int FISH_MAX_STAMINA = 0x00;
        public const int FISH_STAMINA = 0x04;
        public const int FISH_ARROW_DELAY = 0x0C;
        public const int FISH_MOVE_FREQUENCY = 0x14;
        public const int FISH_ARROW_DAMAGE = 0x18;
        public const int FISH_ARROW_REGEN = 0x1C;
        public const int FISH_TIME_LEFT = 0x20;

        /// <summary>
        /// Reads the fish record. Returns null outside a fight or when the record is implausible; the
        /// client frees it when the fight ends, so the pointer has to be read again every time.
        /// </summary>
        public static byte[] ReadFish(Instance inst, out uint address)
        {
            address = 0;
            uint slot = inst != null ? inst.Mem.Anchors.FishPointer : 0;
            uint fish = slot != 0 ? inst.Mem.Read32(slot) : 0;
            byte[] record = fish != 0 ? inst.Mem.Read(fish, 0x38) : null;
            if (record == null) return null;

            // Every value below starts as a 16-bit packet field; the time is that times 60.
            int max = BitConverter.ToInt32(record, FISH_MAX_STAMINA);
            int current = BitConverter.ToInt32(record, FISH_STAMINA);
            int time = BitConverter.ToInt32(record, FISH_TIME_LEFT);
            if (max <= 0 || max > 0xFFFF || current > 0xFFFF || time > 0xFFFF * 60) return null;
            address = fish;
            return record;
        }

        public static int FishValue(Instance inst, int offset)
        {
            uint address;
            byte[] record = ReadFish(inst, out address);
            return record != null ? BitConverter.ToInt32(record, offset) : 0;
        }

        public static bool WriteFishValue(Instance inst, int offset, int value)
        {
            // The client can free the record between an external read and write.
            // Refuse writes until the record's lifetime can be protected.
            return false;
        }
    }
}

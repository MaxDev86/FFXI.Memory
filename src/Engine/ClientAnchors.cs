// ClientAnchors: FFXiMain addresses that are resolved once at attach, either from the client's
// own window-name table or from a code signature. There is no fixed-offset fallback: whatever
// does not resolve unambiguously stays 0 and the features behind it report "not available".
// Provenance and structure layouts: docs/maps.md.
using System;
using System.Collections.Generic;
using System.Text;

namespace FFXI.Memory.Engine
{
    internal sealed class ClientAnchors
    {
        // ---- window objects: address of the global that points at the object ----

        /// <summary>"handover": trade window for NPCs.</summary>
        public uint TradeWindow { get; private set; }

        /// <summary>"tskill1": synthesis window.</summary>
        public uint CraftWindow { get; private set; }

        /// <summary>"itemctrl": quantity selector (shops, dropping, splitting stacks).</summary>
        public uint QuantityWindow { get; private set; }

        /// <summary>"iteminfo": description of the highlighted item.</summary>
        public uint ItemInfoWindow { get; private set; }

        /// <summary>"moneyctr": gil amount entry (bazaar price).</summary>
        public uint GilWindow { get; private set; }

        /// <summary>"query": event dialog with selectable options.</summary>
        public uint DialogWindow { get; private set; }

        // ---- other globals ----

        /// <summary>Global that points at the inventory block.</summary>
        public uint InventoryPointer { get; private set; }

        /// <summary>Global that points at the current fish; the pointer is 0 outside a fight.</summary>
        public uint FishPointer { get; private set; }

        /// <summary>Static buffer with the raw text of the last event dialog.</summary>
        public uint DialogText { get; private set; }

        private const string WINDOW_PREFIX = "menu    ";
        private const int WINDOW_ENTRY_SIZE = 0x2C;
        private const int WINDOW_ENTRY_SLOT = 0x20;

        // Inventory cleanup loop: mov eax,[ptr]; lea edx,[eax+ecx*4+items]; mov [eax+edx*4+..],edx; jmp.
        // Same signature as Ashita's "inventory" pointer. Unique at Fx+0xEB695.
        private static readonly byte?[] InventoryPattern =
        {
            0xA1, null, null, null, null,
            0x8D, 0x94, 0x88, null, null, null, null,
            0x89, 0x90, null, null, null, null,
            0xE9,
        };

        // Handler of the 0x115 packet: allocates the bait record and the fish record and stores
        // both pointers. Unique at Fx+0x9FD46.
        private static readonly byte?[] FishPattern =
        {
            0xA3, null, null, null, null,         // mov [bait], eax
            0xE8, null, null, null, null,         // call operator new
            0x8B, 0x0D, null, null, null, null,   // mov ecx, [bait]
            0x83, 0xC4, 0x08,                     // add esp, 8
            0x85, 0xC9,                           // test ecx, ecx
            0xA3, null, null, null, null,         // mov [fish], eax
            0x0F, 0x84, null, null, null, null,   // jz
            0x85, 0xC0,                           // test eax, eax
            0x0F, 0x84,                           // jz
        };

        // Event dialog parser: walks the raw text and fills the "query" window. Unique at Fx+0xB26BA.
        private static readonly byte?[] DialogTextPattern =
        {
            0xBE, null, null, null, null,         // mov esi, rawText
            0x8D, 0x7C, 0x24, 0x2C,               // lea edi, [esp+0x2C]
            0x32, 0xDB,                           // xor bl, bl
            0xE8, null, null, null, null,         // call readOperand
            0x89, 0x44, 0x24, 0x20,               // mov [esp+0x20], eax
            0xC7, 0x44, 0x24, 0x1C, 0x01, 0x00, 0x00, 0x00, // mov dword ptr [esp+0x1C], 1
        };

        public static ClientAnchors Resolve(IntPtr h, uint fx, uint fxSize)
        {
            var result = new ClientAnchors();
            if (fxSize < 0x100000) return result;

            result.ResolveWindows(h, fx, fxSize);
            result.InventoryPointer = ResolveOperand(h, fx, fxSize, InventoryPattern, 1);
            result.DialogText = ResolveOperand(h, fx, fxSize, DialogTextPattern, 1);

            // The bait pointer appears twice in the match; both operands must agree.
            uint baitWrite = ResolveOperand(h, fx, fxSize, FishPattern, 1);
            uint baitRead = ResolveOperand(h, fx, fxSize, FishPattern, 12);
            if (baitWrite != 0 && baitWrite == baitRead)
                result.FishPointer = ResolveOperand(h, fx, fxSize, FishPattern, 22);
            return result;
        }

        /// <summary>
        /// Reads the client's own table of windows. Each 0x2C-byte entry starts with the 16-character
        /// window name and holds the address of the window's global at +0x20. The same names also occur
        /// elsewhere, so an entry only counts when both neighbours are entries too.
        /// </summary>
        private void ResolveWindows(IntPtr h, uint fx, uint fxSize)
        {
            byte[] prefix = Encoding.ASCII.GetBytes(WINDOW_PREFIX);
            var pattern = new byte?[prefix.Length];
            for (int i = 0; i < prefix.Length; i++) pattern[i] = prefix[i];

            List<uint> hits = GameMemory.FindPattern(h, fx, fxSize, pattern);
            var known = new HashSet<uint>(hits);
            var slots = new Dictionary<string, uint>(StringComparer.Ordinal);
            foreach (uint entry in hits)
            {
                if (!known.Contains(entry - WINDOW_ENTRY_SIZE) || !known.Contains(entry + WINDOW_ENTRY_SIZE)) continue;
                byte[] record = GameMemory.ReadRaw(h, entry, WINDOW_ENTRY_SIZE);
                if (record == null) continue;
                uint slot = BitConverter.ToUInt32(record, WINDOW_ENTRY_SLOT);
                if (!InModule(slot, fx, fxSize)) continue;

                string name = Encoding.ASCII.GetString(record, prefix.Length, 8).TrimEnd(' ', '\0');
                uint existing;
                if (slots.TryGetValue(name, out existing) && existing != slot) slot = 0; // ambiguous
                slots[name] = slot;
            }

            TradeWindow = SlotOf(slots, "handover");
            CraftWindow = SlotOf(slots, "tskill1");
            QuantityWindow = SlotOf(slots, "itemctrl");
            ItemInfoWindow = SlotOf(slots, "iteminfo");
            GilWindow = SlotOf(slots, "moneyctr");
            DialogWindow = SlotOf(slots, "query");
        }

        private static uint SlotOf(Dictionary<string, uint> slots, string name)
        {
            uint slot;
            return slots.TryGetValue(name, out slot) ? slot : 0;
        }

        private static uint ResolveOperand(IntPtr h, uint fx, uint fxSize, byte?[] pattern, uint operandOffset)
        {
            List<uint> hits = GameMemory.FindPattern(h, fx, fxSize, pattern);
            if (hits.Count != 1) return 0;
            byte[] operand = GameMemory.ReadRaw(h, hits[0] + operandOffset, 4);
            if (operand == null) return 0;
            uint address = BitConverter.ToUInt32(operand, 0);
            return InModule(address, fx, fxSize) ? address : 0;
        }

        private static bool InModule(uint address, uint fx, uint fxSize)
        {
            return address >= fx && address - fx < fxSize && (address & 3) == 0;
        }
    }
}

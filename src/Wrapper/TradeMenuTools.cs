using System;
using System.Collections.Generic;
using System.Linq;

namespace FFXI.Memory
{
    public partial class EliteAPI
    {
        /// <summary>
        /// Represents an item offered in the trade menu.
        /// </summary>
        public class TradeItem
        {
            /// <summary>
            /// Gets or sets the trade slot index (0..7).
            /// </summary>
            public int Index { get; set; }

            /// <summary>
            /// Gets or sets the inventory/container index of the item.
            /// </summary>
            public byte ItemIndex { get; set; }

            /// <summary>
            /// Gets or sets the item id.
            /// </summary>
            public ushort ItemId { get; set; }

            /// <summary>
            /// Gets or sets the stack count being traded.
            /// </summary>
            public byte ItemCount { get; set; }
        }

        /// <summary>
        /// Provides access to the trade menu. Currently returns safe defaults (no data source located on the current game client).
        /// </summary>
        public class TradeMenuTools
        {
            private readonly IntPtr _instance;

            /// <summary>
            /// Gets whether the trade menu is open. Currently returns <c>false</c> (no data source located on the current game client).
            /// </summary>
            public bool IsTradeMenuOpen
            {
                get
                {
                    return IsTradeMenuOpen(_instance);
                }
            }

            /// <summary>
            /// Initializes a new instance of the <see cref="TradeMenuTools"/> class.
            /// </summary>
            /// <param name="apiObject">The EliteAPI instance pointer.</param>
            public TradeMenuTools(IntPtr apiObject)
            {
                _instance = apiObject;
            }

            /// <summary>
            /// Reads the trade item at the specified slot. Currently returns a zeroed item (no data source located on the current game client).
            /// </summary>
            /// <param name="index">Trade slot index (0..7).</param>
            /// <returns>A <see cref="TradeItem"/> describing the slot.</returns>
            public TradeItem GetTradeItem(int index)
            {
                return new TradeItem
                {
                    Index = index,
                    ItemIndex = GetTradeItemIndex(_instance, index),
                    ItemId = GetTradeItemId(_instance, index),
                    ItemCount = GetTradeItemCount(_instance, index)
                };
            }

            /// <summary>
            /// Sets the trade item at the specified slot. Currently returns <c>false</c> (no data source located on the current game client).
            /// </summary>
            /// <param name="index">Trade slot index (0..7).</param>
            /// <param name="item">The item to place in the slot.</param>
            /// <returns><c>true</c> if the item was set; otherwise, <c>false</c>.</returns>
            public bool SetTradeItem(int index, TradeItem item)
            {
                return EliteAPI.SetTradeItem(_instance, index, item.ItemId, item.ItemIndex, item.ItemCount);
            }

            /// <summary>
            /// Sets up to eight trade slots from a list. Currently returns <c>false</c> (no data source located on the current game client).
            /// </summary>
            /// <param name="items">List of items to place in the trade slots.</param>
            /// <returns><c>true</c> if all items were set; otherwise, <c>false</c>.</returns>
            public bool SetTradeItems(List<TradeItem> items)
            {
                if (items.Count > 8)
                {
                    return false;
                }

                return !items.Where((TradeItem t, int x) => !SetTradeItem(x, t)).Any();
            }
        }
    }
}

using System;
using System.Collections.Generic;

namespace FFXI.Memory
{
    public partial class EliteAPI
    {
        /// <summary>
        /// Represents an ingredient or result item in the craft menu.
        /// </summary>
        public class CraftItem
        {
            /// <summary>
            /// Gets or sets the item index within the container.
            /// </summary>
            public byte Index { get; set; }

            /// <summary>
            /// Gets or sets the item id.
            /// </summary>
            public ushort ItemId { get; set; }

            /// <summary>
            /// Gets or sets the stack count.
            /// </summary>
            public byte Count { get; set; }
        }

        /// <summary>
        /// Provides access to the craft menu. Currently returns safe defaults (no data source located on the current game client).
        /// </summary>
        public class CraftMenuTools
        {
            private readonly IntPtr _instance;

            /// <summary>
            /// Gets whether the craft menu is open. Currently returns <c>false</c> (no data source located on the current game client).
            /// </summary>
            public bool IsCraftMenuOpen
            {
                get
                {
                    return IsCraftMenuOpen(_instance);
                }
            }

            /// <summary>
            /// Gets whether a crafting action is in progress. Currently returns <c>false</c> (no data source located on the current game client).
            /// </summary>
            public bool IsCrafting
            {
                get
                {
                    return IsCrafting(_instance);
                }
            }

            /// <summary>
            /// Initializes a new instance of the <see cref="CraftMenuTools"/> class.
            /// </summary>
            /// <param name="apiObject">The EliteAPI instance pointer.</param>
            public CraftMenuTools(IntPtr apiObject)
            {
                _instance = apiObject;
            }

            /// <summary>
            /// Reads the craft item at the specified menu slot. Currently returns a zeroed item (no data source located on the current game client).
            /// </summary>
            /// <param name="index">Menu slot index (0..7).</param>
            /// <returns>A <see cref="CraftItem"/> describing the slot.</returns>
            public CraftItem GetCraftItem(int index)
            {
                return new CraftItem
                {
                    Index = GetCraftItemIndex(_instance, index),
                    ItemId = GetCraftItemId(_instance, index),
                    Count = GetCraftItemCount(_instance, index)
                };
            }

            /// <summary>
            /// Reads all eight craft menu slots. Currently returns eight zeroed items (no data source located on the current game client).
            /// </summary>
            /// <returns>A list of <see cref="CraftItem"/> values.</returns>
            public List<CraftItem> GetCraftItems()
            {
                List<CraftItem> list = new List<CraftItem>();
                for (int i = 0; i < 8; i++)
                {
                    list.Add(GetCraftItem(i));
                }

                return list;
            }

            /// <summary>
            /// Sets the craft item at the specified menu slot. Currently returns <c>false</c> (no data source located on the current game client).
            /// </summary>
            /// <param name="index">Menu slot index (0..7).</param>
            /// <param name="itemId">Item id to place in the slot.</param>
            /// <param name="itemIndex">Inventory/container index of the item.</param>
            /// <param name="itemCount">Stack count to use.</param>
            /// <returns><c>true</c> if the item was set; otherwise, <c>false</c>.</returns>
            public bool SetCraftItem(int index, ushort itemId, byte itemIndex, byte itemCount)
            {
                return EliteAPI.SetCraftItem(_instance, index, itemId, itemIndex, itemCount);
            }
        }
    }
}

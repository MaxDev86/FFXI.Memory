using System;
using System.Runtime.InteropServices;
using System.Text;

namespace FFXI.Memory
{
    public partial class EliteAPI
    {
        /// <summary>
        /// Provides access to inventory containers, selected items, and shop state.
        /// </summary>
        public class InventoryTools
        {
            private readonly IntPtr _instance;

            /// <summary>
            /// Gets the name of the currently selected item. Currently returns <see cref="string.Empty"/> (no data source located on the current game client).
            /// </summary>
            public string SelectedItemName
            {
                get
                {
                    StringBuilder stringBuilder = new StringBuilder(1024);
                    uint selectedItemName = GetSelectedItemName(_instance, stringBuilder, 1024);
                    return stringBuilder.ToString(0, (int)selectedItemName);
                }
            }

            /// <summary>
            /// Gets the id of the currently selected item. Currently returns 0 (no data source located on the current game client).
            /// </summary>
            public uint SelectedItemId
            {
                get
                {
                    return GetSelectedItemId(_instance);
                }
            }

            /// <summary>
            /// Gets the index of the currently selected item. Currently returns 0 (no data source located on the current game client).
            /// </summary>
            public uint SelectedItemIndex
            {
                get
                {
                    return GetSelectedItemIndex(_instance);
                }
            }

            /// <summary>
            /// Gets the current shop item count. Currently returns 0 (no data source located on the current game client).
            /// </summary>
            public uint ShopItemCount
            {
                get
                {
                    return GetShopItemCount(_instance);
                }
            }

            /// <summary>
            /// Gets or sets the maximum shop item count. Currently returns 0 and ignores writes (no data source located on the current game client).
            /// </summary>
            public uint ShopItemCountMax
            {
                get
                {
                    return GetShopItemCountMax(_instance);
                }
                set
                {
                    SetShopItemCount(_instance, (byte)value);
                }
            }

            /// <summary>
            /// Initializes a new instance of the <see cref="InventoryTools"/> class.
            /// </summary>
            /// <param name="apiObject">The EliteAPI instance pointer.</param>
            public InventoryTools(IntPtr apiObject)
            {
                _instance = apiObject;
            }

            /// <summary>
            /// Gets the number of occupied slots in the specified container. Live-verified on the current game client.
            /// </summary>
            /// <param name="containerId">0-based container id (bag id).</param>
            /// <returns>The number of items in the container, or 0 if the container is disabled or unknown.</returns>
            public int GetContainerCount(int containerId)
            {
                return EliteAPI.GetContainerCount(_instance, containerId);
            }

            /// <summary>
            /// Gets the maximum capacity of the specified container. Live-verified on the current game client.
            /// </summary>
            /// <param name="containerId">0-based container id (bag id).</param>
            /// <returns>The container capacity, or 0 if the container is disabled.</returns>
            public int GetContainerMaxCount(int containerId)
            {
                return EliteAPI.GetContainerMaxCount(_instance, containerId);
            }

            /// <summary>
            /// Reads the item at the specified container slot. Live-verified on the current game client.
            /// </summary>
            /// <param name="containerId">0-based container id (bag id).</param>
            /// <param name="itemIndex">Slot index within the container.</param>
            /// <returns>An <see cref="InventoryItem"/> struct, or a zeroed struct if the slot is empty or unavailable.</returns>
            public InventoryItem GetContainerItem(int containerId, int itemIndex)
            {
                byte[] array = new byte[Marshal.SizeOf(typeof(InventoryItem))];
                EliteAPI.GetContainerItem(_instance, containerId, itemIndex, array);
                IntPtr intPtr = Marshal.AllocHGlobal(array.Length);
                Marshal.Copy(array, 0, intPtr, array.Length);
                InventoryItem result = (InventoryItem)Marshal.PtrToStructure(intPtr, typeof(InventoryItem));
                Marshal.FreeHGlobal(intPtr);
                return result;
            }

            /// <summary>
            /// Reads the item equipped in the specified equipment slot. Live-verified on the current game client.
            /// </summary>
            /// <param name="slotId">Equipment slot id (0-based <see cref="EquipmentSlot"/> value).</param>
            /// <returns>An <see cref="InventoryItem"/> struct, or a zeroed struct if the slot is empty or the equipment table is unavailable.</returns>
            public InventoryItem GetEquippedItem(int slotId)
            {
                byte[] array = new byte[Marshal.SizeOf(typeof(InventoryItem))];
                EliteAPI.GetEquippedItem(_instance, slotId, array);
                IntPtr intPtr = Marshal.AllocHGlobal(array.Length);
                Marshal.Copy(array, 0, intPtr, array.Length);
                InventoryItem result = (InventoryItem)Marshal.PtrToStructure(intPtr, typeof(InventoryItem));
                Marshal.FreeHGlobal(intPtr);
                return result;
            }

            /// <summary>
            /// Sets the bazaar price for the selected item. Currently returns <c>false</c> (no data source located on the current game client).
            /// </summary>
            /// <param name="price">Price in gil.</param>
            /// <returns><c>true</c> if the price was set; otherwise, <c>false</c>.</returns>
            public bool SetBazaarPrice(int price)
            {
                return EliteAPI.SetBazaarPrice(_instance, price);
            }
        }
    }
}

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
            /// Gets the English name of the item whose description is on screen, or <see cref="string.Empty"/>.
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
            /// Gets the id of the item whose description is on screen, or 0.
            /// </summary>
            public uint SelectedItemId
            {
                get
                {
                    return GetSelectedItemId(_instance);
                }
            }

            /// <summary>
            /// Gets the bag position of the item whose description is on screen, or 0.
            /// </summary>
            public uint SelectedItemIndex
            {
                get
                {
                    return GetSelectedItemIndex(_instance);
                }
            }

            /// <summary>
            /// Gets the amount in the open quantity window, or 0 while it is closed.
            /// </summary>
            public uint ShopItemCount
            {
                get
                {
                    return GetShopItemCount(_instance);
                }
            }

            /// <summary>
            /// Gets the largest amount the open quantity window accepts, or 0 while it is closed. As in the original API,
            /// setting this property changes the current amount (<see cref="ShopItemCount"/>), not the maximum.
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
            /// Gets the number of items in the specified container.
            /// </summary>
            /// <param name="containerId">0-based container id (bag id).</param>
            /// <returns>The number of items, or 0 if the container is disabled or unknown. Items can be in any slot, so check slots 1 to 80 to find them all.</returns>
            public int GetContainerCount(int containerId)
            {
                return EliteAPI.GetContainerCount(_instance, containerId);
            }

            /// <summary>
            /// Gets the number of usable slots in the specified container (80 for a full-size bag).
            /// </summary>
            /// <param name="containerId">0-based container id (bag id).</param>
            /// <returns>The container capacity, or 0 if the player does not have the container.</returns>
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
            /// Sets the amount in the open gil entry window, which is where a bazaar price is typed. The price still has to be
            /// confirmed in game. Fails while the window is closed.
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

using System;
using System.Collections.Generic;

namespace FFXI.Memory
{
    public partial class EliteAPI
    {
        /// <summary>
        /// Auction house item listings. Not implemented by design: the original API captured these from packets; the current client keeps listings in a packed reassembled blob, no consumer (CurePlease/EasyFarm) uses them, and AH menu navigation is already available through the Menu API. Returns safe defaults.
        /// </summary>
        public class AuctionHouseTools
        {
            private readonly IntPtr _instance;

            /// <summary>
            /// Gets the reported auction house item count. Always returns 0 (not implemented by design; see class remarks).
            /// </summary>
            public int ItemCount
            {
                get
                {
                    return GetAHItemCount(_instance);
                }
            }

            /// <summary>
            /// Gets the number of auction house items reported as loaded. Always returns 0 (not implemented by design; see class remarks).
            /// </summary>
            public int ItemCountLoaded
            {
                get
                {
                    return GetAHItemCountLoaded(_instance);
                }
            }

            /// <summary>
            /// Gets whether the auction house item list is done loading. Always returns <c>true</c> (not implemented by design; see class remarks).
            /// </summary>
            public bool IsDoneLoading
            {
                get
                {
                    return IsAHDoneLoadingItems(_instance);
                }
            }

            /// <summary>
            /// Initializes a new instance of the <see cref="AuctionHouseTools"/> class.
            /// </summary>
            /// <param name="apiObject">The EliteAPI instance pointer.</param>
            public AuctionHouseTools(IntPtr apiObject)
            {
                _instance = apiObject;
            }

            /// <summary>
            /// Returns the auction house item ids. Always returns an empty list (not implemented by design; see class remarks).
            /// </summary>
            /// <returns>A list of item ids.</returns>
            public List<int> GetItemIds()
            {
                List<int> list = new List<int>();
                int itemCount = ItemCount;
                if (itemCount == 0 || !IsDoneLoading)
                {
                    return list;
                }

                byte[] array = new byte[itemCount * 4];
                if (!GetAHItemIds(_instance, array))
                {
                    return list;
                }

                for (int i = 0; i < itemCount; i++)
                {
                    list.Add(BitConverter.ToInt32(array, 4 * i));
                }

                return list;
            }
        }
    }
}

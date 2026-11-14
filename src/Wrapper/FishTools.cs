using System;

namespace FFXI.Memory
{
    public partial class EliteAPI
    {
        /// <summary>
        /// Provides access to fishing minigame state. <see cref="HasFishOnLine"/> and <see cref="FightTime"/>
        /// are live-verified on the current client; stamina and fish-id members return safe defaults
        /// (no client-side data source located — fish identity is server-side until the catch).
        /// </summary>
        public class FishTools
        {
            private readonly IntPtr _instance;

            /// <summary>
            /// Gets whether a fish is currently on the line (hooked / fighting).
            /// </summary>
            public bool HasFishOnLine
            {
                get
                {
                    return HasFishOnLine(_instance);
                }
            }

            /// <summary>
            /// Gets or sets the fish stamina value. Currently returns 0 and ignores writes (no data source located on the current game client).
            /// </summary>
            public int Stamina
            {
                get
                {
                    return GetFishStamina(_instance);
                }
                set
                {
                    SetFishStamina(_instance, value);
                }
            }

            /// <summary>
            /// Gets the maximum fish stamina. Currently returns 0 (no data source located on the current game client).
            /// </summary>
            public int MaxStamina
            {
                get
                {
                    return GetFishMaxStamina(_instance);
                }
            }

            /// <summary>
            /// Gets the elapsed fish fight time in client update ticks (~30 per second, zeroed when
            /// the fight starts and frozen at catch/escape). Writes are ignored (no setter located).
            /// Divide by 30 for approximate seconds.
            /// </summary>
            public short FightTime
            {
                get
                {
                    return GetFishFightTime(_instance);
                }
                set
                {
                    SetFishFightTime(_instance, value);
                }
            }

            /// <summary>
            /// Gets the first fish identifier. Currently returns 0 (no data source located on the current game client).
            /// </summary>
            public int Id1
            {
                get
                {
                    return GetFishId1(_instance);
                }
            }

            /// <summary>
            /// Gets the second fish identifier. Currently returns 0 (no data source located on the current game client).
            /// </summary>
            public int Id2
            {
                get
                {
                    return GetFishId2(_instance);
                }
            }

            /// <summary>
            /// Gets the third fish identifier. Currently returns 0 (no data source located on the current game client).
            /// </summary>
            public int Id3
            {
                get
                {
                    return GetFishId3(_instance);
                }
            }

            /// <summary>
            /// Gets the fourth fish identifier. Currently returns 0 (no data source located on the current game client).
            /// </summary>
            public int Id4
            {
                get
                {
                    return GetFishId4(_instance);
                }
            }

            /// <summary>
            /// Initializes a new instance of the <see cref="FishTools"/> class.
            /// </summary>
            /// <param name="apiObject">The EliteAPI instance pointer.</param>
            public FishTools(IntPtr apiObject)
            {
                _instance = apiObject;
            }

            /// <summary>
            /// Triggers the fish-fight action. Currently does nothing (no data source located on the current game client).
            /// </summary>
            public void FightFish()
            {
                EliteAPI.FightFish(_instance);
            }
        }
    }
}

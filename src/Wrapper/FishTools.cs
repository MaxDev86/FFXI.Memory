using System;

namespace FFXI.Memory
{
    public partial class EliteAPI
    {
        /// <summary>
        /// Provides access to the fishing minigame. <see cref="HasFishOnLine"/> is live-verified on the current
        /// client. The other values exist only while a fight runs and read 0 at any other time; their layout
        /// comes from the client's code and has not been checked in game yet.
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
            /// Gets the stamina left of the hooked fish. Setting it has no effect: writes are refused, because the client
            /// could free the fish record at the same moment.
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
            /// Gets the starting stamina of the hooked fish.
            /// </summary>
            public int MaxStamina
            {
                get
                {
                    return GetFishMaxStamina(_instance);
                }
            }

            /// <summary>
            /// Gets the time left in the fight, in 1/60 s, counting down (divide by 60 for seconds). Setting it has no
            /// effect, as with <see cref="Stamina"/>.
            /// Earlier versions of this library returned the elapsed time instead.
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
            /// Gets the first identifying parameter of the hooked fish (movement frequency). Not an item id.
            /// </summary>
            public int Id1
            {
                get
                {
                    return GetFishId1(_instance);
                }
            }

            /// <summary>
            /// Gets the second identifying parameter of the hooked fish (damage per correct arrow). Not an item id.
            /// </summary>
            public int Id2
            {
                get
                {
                    return GetFishId2(_instance);
                }
            }

            /// <summary>
            /// Gets the third identifying parameter of the hooked fish (arrow delay). Not an item id.
            /// </summary>
            public int Id3
            {
                get
                {
                    return GetFishId3(_instance);
                }
            }

            /// <summary>
            /// Gets the fourth identifying parameter of the hooked fish (stamina regained for pressing the wrong direction). Not an item id.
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
            /// Triggers the fish-fight action. Currently does nothing: the field the original library wrote has not been identified on the current client.
            /// </summary>
            public void FightFish()
            {
                EliteAPI.FightFish(_instance);
            }
        }
    }
}

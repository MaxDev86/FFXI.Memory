using System;

namespace FFXI.Memory
{
    public partial class EliteAPI
    {
        /// <summary>
        /// Provides access to the spell/ability cast bar. Currently returns safe defaults (no data source located on the current game client).
        /// </summary>
        public class CastBarTools
        {
            private readonly IntPtr _instance;

            /// <summary>
            /// Gets the cast bar maximum value. Always 1.0f on the current client (the gauge stores a normalized fill ratio).
            /// </summary>
            public float Max
            {
                get
                {
                    return GetCastBarMax(_instance);
                }
            }

            /// <summary>
            /// Gets the cast bar current count. Same normalized fill ratio as <see cref="Percent"/> (0..1).
            /// </summary>
            public float Count
            {
                get
                {
                    return GetCastBarCount(_instance);
                }
            }

            /// <summary>
            /// Gets the cast bar percent complete: ramps 0 -> 1 while casting; reads 1.0f when idle.
            /// </summary>
            public float Percent
            {
                get
                {
                    return GetCastBarPercent(_instance);
                }
            }

            /// <summary>
            /// Initializes a new instance of the <see cref="CastBarTools"/> class.
            /// </summary>
            /// <param name="apiObject">The EliteAPI instance pointer.</param>
            public CastBarTools(IntPtr apiObject)
            {
                _instance = apiObject;
            }
        }
    }
}

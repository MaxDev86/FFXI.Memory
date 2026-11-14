using System;
using System.Text;

namespace FFXI.Memory
{
    public partial class EliteAPI
    {
        /// <summary>
        /// Provides access to the current Vana'diel date and time.
        /// </summary>
        public class VanaTimeTools
        {
            private readonly IntPtr _instance;

            /// <summary>
            /// Gets the raw Vana'diel timestamp in seconds since the Vana'diel epoch. Live-verified on the current game client.
            /// </summary>
            public ulong RawTimestamp
            {
                get
                {
                    return GetRawVanaTime(_instance);
                }
            }

            /// <summary>
            /// Gets the current Vana'diel time formatted as "HH:MM:SS". Live-verified on the current game client.
            /// </summary>
            public string CurrentTimestamp
            {
                get
                {
                    StringBuilder stringBuilder = new StringBuilder(1024);
                    uint currentTimestamp = GetCurrentTimestamp(_instance, stringBuilder, 1024);
                    if (currentTimestamp != 0)
                    {
                        return stringBuilder.ToString(0, (int)currentTimestamp);
                    }

                    return string.Empty;
                }
            }

            /// <summary>
            /// Gets the current Vana'diel hour (0..23). Live-verified on the current game client.
            /// </summary>
            public uint CurrentHour
            {
                get
                {
                    return GetCurrentHour(_instance);
                }
            }

            /// <summary>
            /// Gets the current Vana'diel minute (0..59). Live-verified on the current game client.
            /// </summary>
            public uint CurrentMinute
            {
                get
                {
                    return GetCurrentMinute(_instance);
                }
            }

            /// <summary>
            /// Gets the current Vana'diel second (0..59). Live-verified on the current game client.
            /// </summary>
            public uint CurrentSecond
            {
                get
                {
                    return GetCurrentSecond(_instance);
                }
            }

            /// <summary>
            /// Gets the current moon phase id (0..11; 0=New, 6=Full). Live-verified on the current game client.
            /// </summary>
            public uint CurrentMoonPhase
            {
                get
                {
                    return GetCurrentMoonPhase(_instance);
                }
            }

            /// <summary>
            /// Gets the current moon percent illuminated (0..100). Live-verified on the current game client.
            /// </summary>
            public uint CurrentMoonPercent
            {
                get
                {
                    return GetCurrentMoonPercent(_instance);
                }
            }

            /// <summary>
            /// Gets the current weekday id (0..7; 0=Firesday). Live-verified on the current game client.
            /// </summary>
            public uint CurrentWeekDay
            {
                get
                {
                    return GetCurrentWeekDay(_instance);
                }
            }

            /// <summary>
            /// Gets the current Vana'diel day of month (1..30). Live-verified on the current game client.
            /// </summary>
            public uint CurrentDay
            {
                get
                {
                    return GetCurrentDay(_instance);
                }
            }

            /// <summary>
            /// Gets the current Vana'diel month (1..12). Live-verified on the current game client.
            /// </summary>
            public uint CurrentMonth
            {
                get
                {
                    return GetCurrentMonth(_instance);
                }
            }

            /// <summary>
            /// Gets the current Vana'diel year (1-based). Live-verified on the current game client.
            /// </summary>
            public uint CurrentYear
            {
                get
                {
                    return GetCurrentYear(_instance);
                }
            }

            /// <summary>
            /// Initializes a new instance of the <see cref="VanaTimeTools"/> class.
            /// </summary>
            /// <param name="apiObject">The EliteAPI instance pointer.</param>
            public VanaTimeTools(IntPtr apiObject)
            {
                _instance = apiObject;
            }
        }
    }
}

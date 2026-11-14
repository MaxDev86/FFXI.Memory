using System;

namespace FFXI.Memory
{
    public partial class EliteAPI
    {
        /// <summary>
        /// Provides access to the current zone weather.
        /// </summary>
        public class WeatherTools
        {
            private readonly IntPtr _instance;

            /// <summary>
            /// Gets the current weather id. Live-verified on the current game client.
            /// </summary>
            public int CurrentWeather
            {
                get
                {
                    return GetCurrentWeather(_instance);
                }
            }

            /// <summary>
            /// Initializes a new instance of the <see cref="WeatherTools"/> class.
            /// </summary>
            /// <param name="apiObject">The EliteAPI instance pointer.</param>
            public WeatherTools(IntPtr apiObject)
            {
                _instance = apiObject;
            }
        }
    }
}

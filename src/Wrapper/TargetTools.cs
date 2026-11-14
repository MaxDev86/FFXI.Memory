using System;
using System.Runtime.InteropServices;

namespace FFXI.Memory
{
    public partial class EliteAPI
    {
        /// <summary>
        /// Provides access to the current target and sub-target information.
        /// </summary>
        public class TargetTools
        {
            private readonly IntPtr _instance;

            /// <summary>
            /// Initializes a new instance of the <see cref="TargetTools"/> class.
            /// </summary>
            /// <param name="apiObject">The EliteAPI instance pointer.</param>
            public TargetTools(IntPtr apiObject)
            {
                _instance = apiObject;
            }

            /// <summary>
            /// Reads the current main target and sub-target information into a <see cref="TargetInfo"/> struct.
            /// Live-verified on the current game client; <see cref="TargetInfo.LockedOn"/> is always <c>false</c> because the lock-on flag location is unknown.
            /// </summary>
            /// <returns>A <see cref="TargetInfo"/> containing target index, id, name, health percent, and sub-target data.</returns>
            public TargetInfo GetTargetInfo()
            {
                byte[] array = new byte[Marshal.SizeOf(typeof(TargetInfo))];
                EliteAPI.GetTargetInfo(_instance, array);
                IntPtr intPtr = Marshal.AllocHGlobal(array.Length);
                Marshal.Copy(array, 0, intPtr, array.Length);
                TargetInfo result = (TargetInfo)Marshal.PtrToStructure(intPtr, typeof(TargetInfo));
                Marshal.FreeHGlobal(intPtr);
                return result;
            }

            /// <summary>
            /// Sets the current target by entity index. Currently returns <c>false</c> (the original implementation used a remote-thread call into the game and has not been ported).
            /// </summary>
            /// <param name="index">Entity index (0..2303) to target.</param>
            /// <returns><c>true</c> if the target was changed; otherwise, <c>false</c>.</returns>
            public bool SetTarget(int index)
            {
                return EliteAPI.SetTarget(_instance, index);
            }
        }
    }
}

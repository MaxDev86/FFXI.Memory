// FollowTest: live write-verification of the AutoFollow implementation.
// Usage:
//   FollowTest.exe <pid> status
//   FollowTest.exe <pid> follow <x> <y> <z> [targetIndex targetId]
//   FollowTest.exe <pid> stop
using System;
using System.Globalization;
using System.IO;
using FFXI.Memory;

class FollowTest
{
    static int Main(string[] args)
    {
        var log = new StreamWriter(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "FollowTest.log"), true);
        log.AutoFlush = true;
        try
        {
            if (args.Length < 2) { log.WriteLine("usage: FollowTest <pid> status|follow x y z [tidx tid]|stop"); return 1; }
            int pid = int.Parse(args[0]);
            var api = new EliteAPI(pid);
            if (api == null) { log.WriteLine("attach failed"); return 2; }
            string cmd = args[1].ToLowerInvariant();
            log.WriteLine(string.Format("{0:HH:mm:ss} before: isFollowing={1} tIdx={2} tId={3} fIdx={4} fId={5}",
                DateTime.Now, api.AutoFollow.IsAutoFollowing, api.AutoFollow.TargetIndex,
                api.AutoFollow.TargetId, api.AutoFollow.FollowIndex, api.AutoFollow.FollowId));
            if (cmd == "status") { }
            else if (cmd == "follow")
            {
                float x = float.Parse(args[2], CultureInfo.InvariantCulture);
                float y = float.Parse(args[3], CultureInfo.InvariantCulture);
                float z = float.Parse(args[4], CultureInfo.InvariantCulture);
                if (args.Length >= 7)
                {
                    uint tidx = uint.Parse(args[5]);
                    uint tid = uint.Parse(args[6]);
                    bool info = api.AutoFollow.SetAutoFollowInfo(tidx, tid, tidx, tid);
                    log.WriteLine("SetAutoFollowInfo=" + info);
                }
                bool c = api.AutoFollow.SetAutoFollowCoords(x, y, z);
                bool f = api.AutoFollow.IsAutoFollowing = true;
                log.WriteLine(string.Format("SetAutoFollowCoords={0} SetAutoFollow(true)={1}", c, f));
            }
            else if (cmd == "stop")
            {
                bool f = api.AutoFollow.IsAutoFollowing = false;
                log.WriteLine("SetAutoFollow(false)=" + f);
            }
            System.Threading.Thread.Sleep(300);
            log.WriteLine(string.Format("after:  isFollowing={0} tIdx={1} tId={2} fIdx={3} fId={4}",
                api.AutoFollow.IsAutoFollowing, api.AutoFollow.TargetIndex,
                api.AutoFollow.TargetId, api.AutoFollow.FollowIndex, api.AutoFollow.FollowId));
            log.WriteLine("---");
            return 0;
        }
        catch (Exception e) { log.WriteLine("ex: " + e); return 3; }
    }
}

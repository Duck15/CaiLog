using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TShockAPI;

namespace CaiLog
{
    internal static class Logger
    {
        private static readonly StringBuilder LogCache = new ();
        public static void Log(string log,PacketTypes packet, params object[] args)
        {
            LogCache.AppendLine(string.Format("{0} - CaiLog: INFO：[{1}]{2}",
                    DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),packet.ToString(), log.SFormat(args)));
            
        }

        public static void Log(string log, string className, params object[] args)
        {
            LogCache.AppendLine(string.Format("{0} - CaiLog: INFO：[{1}]{2}",
                    DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture), className, log.SFormat(args)));

        }

        public static void Write()
        {
            LogCache.Append(
                $"{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)} - CaiLog: INFO：分段日志结束");
            TShock.Log.Info("分段日志开始\n"+LogCache);
            LogCache.Clear();
        }
    }
}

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
        public static void Log(string log, string tag, params object[] args)
        {
            string currentTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
            LogCache.AppendLine($"{currentTime} - [CaiLog] INFO: [{tag}] {string.Format(log, args)}");
        }

        public static void Log(string log, PacketTypes packet, params object[] args) // 不重复写了 直接用c#神秘小特性（去看看inital提交写的什么石）
            => Log(log, packet.ToString(), args);

        public static void Write()
        {
            if (LogCache.Length == 0) return; // 如果这一分钟啥也没发生，就别写了，省得浪费资源（？
            TShock.Log.Info(LogCache.ToString());
            LogCache.Clear();
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.IO;

namespace Logger
{
    public static class Log
    {
        public static void WriteLogsInFile(string info)
        {
            string filePath = ConfigurationManager.AppSettings["LoggerPath"];
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new InvalidOperationException("LoggerPath is not configured in AppSettings.");
            }

            using (StreamWriter writer = new StreamWriter(filePath, true))
            {
                writer.WriteLine($"{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")} - {info}");
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logger
{
    public static class Program
    {
        static void Main(string[] args)
        {
            Log.WriteLogsInFile("This is a test log entry.");

            try
            {
                int result = 10 / int.Parse("0"); // This will throw an exception
            }
            catch (Exception ex)
            {
                Log.WriteLogsInFile($"An error occurred: {ex.Message}");
            }
            finally
            {
                Console.WriteLine("Logging completed.");
            }
        }
    }
}

using System;
using System.Collections.Generic;
using Your_AI;

namespace File_Scanner
{
    class Program
    {
        public static string Output = "";
        public static List<string> Paths = new List<string>();
        public static List<string> Extentions = new List<string>();
        public static List<string> RemoveTitles = new List<string>();
        public static List<string> RemoveBegginning = new List<string>();

        static int Main(string[] args)
        {
            Console.WriteLine("File Scanner Started");
            
            string arguments = "";
            foreach(string a in args)
            {
                if (a == "")
                {
                    arguments += " ";
                }
                else
                {
                    arguments += a + " ";
                }
                Console.WriteLine("Arg: '" + a + "'" );
            }
            Console.WriteLine("Arguments: '" + arguments+ "'");

            if (arguments.Contains("PATH:\""))
            {
                
            }
            else { return -1; }

            if (arguments.Contains("EXT:\""))
            {

            }
            else { return -1; }

            if (arguments.Contains("OUTPUT:\""))
            {

            }
            else { return -1; }

            return 0;
        }
    }
}

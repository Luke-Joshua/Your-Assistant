using System;
using System.Collections.Generic;
using System.Linq;
using Your_AI.Properties;
using System.IO;

namespace Your_AI
{
    public class Csv
    {
        static string Sep_Records = "\r\n";
        static string Sep_Records_R = "#_New=Line_#";
        static string Sep_Fields = ",";
        static string Sep_Fields_R = "#_.Comma_#";
        public static string FileExtension = ".csv";

        public static string ListToString(List<string[]> Data)
        {
            string ret = "";

            for (int x = 0; x < Data.Count; x++)
            {
                if (x != 0) { ret += Sep_Records; }                

                for (int c = 0; c < Data[x].Count(); c++)
                {
                    if (c < Data[x].Count() -1)
                    {
                        ret += Data[x][c].Replace(Sep_Fields, Sep_Fields_R).Replace(Sep_Records, Sep_Records_R) + Sep_Fields;
                    }
                    else
                    {
                        ret += Data[x][c].Replace(Sep_Fields, Sep_Fields_R).Replace(Sep_Records, Sep_Records_R);
                    }
                }
            }

            return ret;
        }

        public Csv(string loc, string FileName, string Headers, List<string[]> data)
        {
            try
            {
                string save = "";

                if(Headers != "")
                { save = Headers + Sep_Records; }

                save += ListToString(data);

                Directory.CreateDirectory(loc);

                if (loc.EndsWith("\\"))
                {
                    File.WriteAllText(loc +  FileName + FileExtension, save);
                }
                else
                {
                    File.WriteAllText(loc + "\\" + FileName + FileExtension, save);
                }
            }
            catch (Exception ex)
            {
                new ExHandle(ex, "Failed to save variables database, ", true, true);
            }
        }

        public static List<string[]> Load(string Path, string FileName, string Headers, bool IgnoreHeaders)
        {
            try
            {
                List<string[]> ret = new List<string[]>();


                if (File.Exists(Settings.Default.SettingsFolder + FileName + FileExtension))
                {
                    string[] records = File.ReadAllLines(Settings.Default.SettingsFolder + FileName + FileExtension);

                    for (int r = 0; r < records.Length; r++)
                    {
                        if (IgnoreHeaders && r == 0 &&(records[r] == Headers || records[r] == ""))
                        {
                            //Ignore First record, which is the csv header
                        }
                        else
                        {
                            string[] fields = records[r].Split(new string[] { Sep_Fields }, StringSplitOptions.None);
                            List<string> row = new List<string>();
                            //Handle charecter reset
                            foreach(string f in fields)
                            {
                                row.Add(f.Replace(Sep_Fields_R, Sep_Fields).Replace(Sep_Records_R, Sep_Records));
                            }
                            ret.Add(row.ToArray());
                        }
                    }
                }
                else
                {
                    new LogEvent(LogEventTypes.FileMissing,"Csv.cs> Load( " + Path + ", " + FileName + ", " + Headers + ", " + IgnoreHeaders + ")> " + FileName + FileExtension + " does not exist");
                }
                return ret;
            }
            catch (Exception ex)
            {
                new ExHandle(ex, false, false);
                new LogEvent(LogEventTypes.DatabaseLoadingFailure, "Failed to load csv file, " + ex.Message);
                return null;
            }
        }
    }
}
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using Your_AI.Csv_Databases;
using Your_AI.Properties;

namespace Your_AI
{
    public class Vars
    {
        public string SourceOrData;
        public string Auther;
        public string Description;
        public string Name;
        public static List<Vars> Variables;
        public static string FileName = "Varibles_1.0";
        public static string Headers = "Name,Source,Description,Auther";

        public Vars()
        {
            Load();
        }

        public Vars(string _Name, string _Source, string _Description)
        {
            Name = _Name;
            SourceOrData = _Source;
            Description = _Description;
            Auther = Cmd.CommandAuthers.User;
        }

        public Vars(string _Name, string _Source, string _Description, string _Auther)
        {
            Name = _Name;
            SourceOrData = _Source;
            Description = _Description;
            Auther = _Auther;
        }

        public static List<string[]> ToList()
        {
            var ret = new List<string[]>();
            if (Variables != null)
            {
                for (int r = 0; r < Variables.Count; r++)
                {
                    ret.Add(new string[] { Variables[r].Name, Variables[r].SourceOrData, Variables[r].Description, Variables[r].Auther });
                }
            }
            
            List<Vars> Cmds = Cmd.Variables.ToList();
            if (Cmds != null)
            {
                foreach (Vars v in Cmds)
                {
                    ret.Add(new string[] { v.Name, v.SourceOrData, v.Description, v.Auther });
                }
            }
            

            return ret;
        }

        public static void CreateNewVar()
        {
            MessageBox.Show("Create New Variable", "This Function is still in contruction");
            //Uses EIS
        }
        
        public static void ShowVariablesForm()
        {
            new ListForm("Variables", CreateNewVar, new string[] { "Variable", "Source/Value", "Description", "Auther"}, Vars.ToList());
        }

        public static void Save()
        {
            var ret = new List<string[]>();
            if (Variables != null)
            {
                for (int r = 0; r < Variables.Count; r++)
                {
                    ret.Add(new string[] { Variables[r].Name, Variables[r].SourceOrData, Variables[r].Description, Variables[r].Auther });
                }
            }

            new Csv(Settings.Default.SettingsFolder, FileName, Headers, ret);
        }

        public static void Load()
        {
            Variables = new List<Vars>();
            var recs = Csv.Load(Settings.Default.SettingsFolder, FileName, Headers, true);

            if (recs.Count > 0)
            {
                int errs = 0;
                int cols = 0;

                foreach (string[] f in recs)
                {
                    if (f.Length == 4)
                    {
                        Variables.Add(new Vars(f[0], f[1], f[2], f[3]));
                    }
                    else
                    {
                        errs++;
                        cols = f.Length;
                    }
                }

                if (errs == recs.Count)
                {
                    new LogEvent(LogEventTypes.DatabaseConvertionFailure, "I failed to load my variables database, there should only be 4 feilds, not " + cols + ".");
                    Form2.Say("I failed to load my variables database, there should only be 4 feilds.");
                }
                else if (errs > 0)
                {
                    new LogEvent(LogEventTypes.DatabaseConvertionFailure, "I failed to load my variables database, " + errs + " records did not have 4 fields, not " + cols + ".");
                    Form2.Say("I failed to load my variables database, " + errs + " records did not have 4 feilds.");
                }
            }
            else
            {
                //There are no records
            }
        }

        public static string ReplaceVars(string input)
        {
            string ret = Cmd.RemoveVars(input);

            for (int s = 0; s < Variables.Count; s++)
            {
                if (input.Contains(Variables[s].Name))
                {
                    if (Variables[s].SourceOrData.StartsWith("Environment."))
                    {
                        ret.Replace(Variables[s].Name, Environment.GetEnvironmentVariable(Variables[s].SourceOrData.Substring("Environment.".Length)));
                    }
                    else
                    {
                        ret.Replace(Variables[s].Name, Variables[s].SourceOrData);
                    }
                }
            }

            return ret;
        }
    }
}
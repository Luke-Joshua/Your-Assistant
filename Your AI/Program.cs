using System;
using System.Collections.Generic;
using System.IO;
using System.Diagnostics;
using Your_AI.Properties;
using System.Windows.Forms;
using System.Configuration;

namespace Your_AI
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            try
            {
                if (Settings.Default.VC_DuckVolumeIf == 0)
                {
                    //This checks that the settings file is not corrupted
                }
            }
            catch (ConfigurationErrorsException ex)
            {
                string filename = ((ConfigurationErrorsException)ex.InnerException).Filename;

                if (File.Exists(filename))
                {
                    var watcher = new FileSystemWatcher(Path.GetDirectoryName(filename));
                    File.Delete(filename);
                    Directory.Delete(Path.GetDirectoryName(filename), true);
                    if (File.Exists(filename))
                    {
                        MessageBox.Show("Unfortunately a file corrupted containing my settings information, please wait while it deletes and regenerates before I come online.", "Corrupted Configuration File");
                        watcher.WaitForChanged(WatcherChangeTypes.Deleted);
                    }
                }
                else
                {
                    MessageBox.Show("Exception with configuration file: " + ex.Message + ".\r\n\r\nPlease delete this applications configuration file", "Error preventing loading");
                }
                MessageBox.Show("User application settings have been reset and I am about to relaunch. All settings data has been lost dew to a corrupted settings file.", "Your AI - Settings Reset");

                Process.Start(Application.ExecutablePath);

                new LogEvent(LogEventTypes.ErrorLoadingApplicationSettings, "Corrupted file, user application settings reset, all settings data lost.");

                Application.Exit();
                Environment.Exit(0);

            }
            catch (Exception ex)
            {
                MessageBox.Show("Exception with configuration file: " + ex.Message + ".\r\n\r\nPlease delete this applications configuration file", "Error preventing loading");
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(true);
            //Decide what the program will do when it executes
            foreach(string arg in Environment.GetCommandLineArgs())
            {
                
                if (arg == "" || arg == "-fulldisplay" || arg == Environment.CurrentDirectory + "\\Your AI.exe" )
                {
                    new Form2().Show();
                }
                else if (arg.Contains("-smallinterface"))
                {
                    new SmallUI().Show();
                }
                else if (arg.Contains("-eiseditor"))
                {
                    new EIS_Editor();
                }
                else if(File.Exists(arg) && arg.ToLower().EndsWith(".eis"))
                {
                    new EIS_Viewer(arg);
                }
                else
                {
                    Form2.Cw("Unknown command Line Arg: \"" + arg + "\"");
                    new LogEvent(LogEventTypes.App_Startup, "Unknown command Line Arg: \"" + arg + "\"");
                }
            }

            try
            {
                Application.Run();
            }
            catch (Exception ex)
            {
                new ExHandle(false, ex);
                Process.Start(Application.ExecutablePath);
                bool Saved = false;
                try
                {
                    if (Form2.ImLoaded) { Form2.SaveAll(); Saved = true; }
                }
                catch
                {
                    //Failed to save operating settings and commands
                }
                new ExHandle(ex, false, false);
                MessageBox.Show("A horrific bug as struck again, I would have crashed however I am relaunching, managed to save: " + Convert.ToString(Saved) + ".\r\n\r\n" + ex.Message, Settings.Default.MyName);
                new LogEvent(LogEventTypes.BigProblem, "Application.Run() crashed, application relaunched. Saved on relaunch: " + Convert.ToString(Saved) + ". User Told: True");
            }
        }

        
    }
}

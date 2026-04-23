using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using Your_AI.Properties;

namespace Your_AI
{
    public class LogEventTypes
    {
        public static string Exception = "Exception";
        public static string ExceptionRecoveryFailure = "Exception Recovery Failure";
        public static string FileCreated = "File Created";
        public static string FileMissing = "File Missing";
        public static string App_Startup = "App Start up";
        public static string App_ShutDown = "App Shut Down";
        public static string DatabaseImported = "Database Imported";
        public static string DatabaseLoadingFailure = "Database Loading Failure";
        public static string DatabaseSavingFailure = "Database Saving Failure";
        public static string DatabaseConvertionFailure = "Database Convertion Failure";
        public static string DatabaseFailure = "Database Failure";
        public static string ActiveDatabaseIntegrityError = "Active Database Integrity Error";
        public static string BigProblem = "Big Problem";
        public static string UnexpectedProblem = "Unexpected Problem";
        public static string ErrorLoadingMediaData = "Error Loading Media Data";
        public static string ErrorLoadingApplicationSettings = "Error Loading Application Settings";
    }

    class LogEvent
    {
        public static string FileName = "EventsLog.txt";
        public static string RecordSeperator = "\n\r\n\r[";
        public static string FieldSeperator = "]\t»>\t";
        public static string DateTimeTypeSeperator = " - ";
        
        public LogEvent(string LogEventType, string Event)
        {
            bool retry = true;
            Pa:
            try
            {
                string SettingsFolder;
                try
                {
                    SettingsFolder = Settings.Default.SettingsFolder;
                }
                catch
                {
                    SettingsFolder = "";
                }

                if (!File.Exists(SettingsFolder+FileName))
                {
                    File.AppendAllText(SettingsFolder + FileName, RecordSeperator + DateTime.Now.ToLongTimeString() + DateTimeTypeSeperator + DateTime.Now.ToLongDateString() + DateTimeTypeSeperator + LogEventTypes.FileCreated + FieldSeperator + "EventsLog.txt File Created");
                }

                File.AppendAllText(SettingsFolder + FileName, RecordSeperator + DateTime.Now.ToLongTimeString() + DateTimeTypeSeperator + DateTime.Now.ToLongDateString() + DateTimeTypeSeperator + LogEventType + FieldSeperator + Event);
            }
            catch (Exception ex)
            {
                Thread.Sleep(300);
                if (retry)
                { retry = false; goto Pa; }
                else
                { new ExHandle(ex, "Could not save log event"); }
            }
        }

        public static List<LoggedEvent> Events()
        {
            List<LoggedEvent> ret = new List<LoggedEvent>();

            try
            {
                string source = File.ReadAllText(Settings.Default.SettingsFolder + FileName);

                string[] Records = source.Split(new string[] { RecordSeperator }, StringSplitOptions.RemoveEmptyEntries);

                foreach (string record in Records)
                {
                    string[] fields = record.Split(new string[] { FieldSeperator }, StringSplitOptions.None);

                    string[] F1p = fields[0].Split(new string[] { DateTimeTypeSeperator }, StringSplitOptions.None);

                    ret.Add(new LoggedEvent(F1p[0], F1p[1], F1p[2], fields[1]));
                }
            }
            catch (Exception ex)
            {
                new ExHandle(ex, "I failed to load the events database", true, true);
            }

            return ret;
        } 
    }

    public class LoggedEvent
    {
        public string Time = "";
        public string Date = "";
        public string Event = "";
        public string Message = "";

        public LoggedEvent(string _time, string _date, string _event, string _message)
        {
            Time = _time;
            Date = _date;
            Event = _event;
            Message = _message;
        }
    }

    class ExHandle
    {
        public ExHandle(Exception ex)
        {
            Form2.Cw("ExHandle> " + ex.Message + "\r\n\r\nAt: " + ex.StackTrace);

            new LogEvent(LogEventTypes.Exception, "Exception Thrown: " + ex.Message + "\r\n\r\nAt: " + ex.StackTrace + "\r\n\r\nExHandle: Not Annouced");
        }

        public ExHandle(bool print, Exception ex)
        {
            if (print) { Form2.Cw("ExHandle> " + ex.Message + "\r\n\r\nAt: " + ex.StackTrace); }
            
            new LogEvent(LogEventTypes.Exception, "Exception Thrown: " + ex.Message + "\r\n\r\nAt: " + ex.StackTrace + "\r\n\r\nExHandle: Not Annouced");
        }

        public ExHandle(Exception ex, bool ShowNotification)
        {
            Form2.Cw("ExHandle> " + ex.Message + "\r\n\r\nAt: " + ex.StackTrace);

            new LogEvent(LogEventTypes.Exception, "Exception Thrown: " + ex.Message + "\r\n\r\nAt: " + ex.StackTrace + "\r\n\r\nExHandle: User Notified");

            if (ShowNotification) { new NB("An exception was thrown: " +ex.Message, "Exception Thrown"); }
        }

        public ExHandle(Exception ex, string Say)
        {
            Form2.Cw("ExHandle> " + ex.Message + "\r\n\r\nAt: " + ex.StackTrace);

            new LogEvent(LogEventTypes.Exception, "Exception Thrown: " + ex.Message + "\r\n\r\nAt: " + ex.StackTrace + "\r\n\r\nExHandle: Told User:"+Say + " " + ex.Message);

            if (Say == "")
            {
                Form2.SayAx("Error, " + ex.Message);
            }
            else
            {
                if (Say.EndsWith(" "))
                {
                    Form2.SayAx(Say + ex.Message);
                }
                else
                {
                    Form2.SayAx(Say + ", " + ex.Message);
                }
                
            }
        }

        public ExHandle(Exception ex, bool Say, bool ShowNotification)
        {
            Form2.Cw("ExHandle> " + ex.Message + "\r\n\r\nAt: " + ex.StackTrace);

            new LogEvent(LogEventTypes.Exception, "Exception Thrown: " + ex.Message + "\r\n\r\nAt: " + ex.StackTrace + "\r\n\r\nExHandle: User Told: "+Say.ToString()+" User Notified: " + ShowNotification.ToString());

            if (Say)
            {
                Form2.SayAx("Error, " + ex.Message);
            }

            if (ShowNotification) { new NB("An exception was thrown: " + ex.Message, "Exception Thrown"); }
        }

        public ExHandle(Exception ex, string PreMessage, bool Say, bool ShowNotification)
        {
            Form2.Cw("ExHandle> " + ex.Message + "\r\n\r\nAt: " + ex.StackTrace);

            new LogEvent(LogEventTypes.Exception, "Exception Thrown: " + ex.Message + "\r\n\r\nAt: " + ex.StackTrace + "\r\n\r\nExHandle: User Told: " + Say.ToString() + " User Notified: " + ShowNotification.ToString() + " PreMessge: \"" + PreMessage + "\"" );

            if (Say)
            {
                if (PreMessage == "")
                {
                    Form2.SayAx("Error, " + ex.Message);
                }
                else
                {
                    if (PreMessage.EndsWith(" "))
                    {
                        Form2.SayAx(PreMessage + ex.Message);
                    }
                    else
                    {
                        Form2.SayAx(PreMessage + ", " + ex.Message);
                    }

                }
            }

            if (ShowNotification) { new NB(PreMessage +"\r\n" + ex.Message, "Exception Thrown"); }
        }
    }
}

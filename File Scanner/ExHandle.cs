using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;

namespace Your_AI
{
    public class LogEventTypes
    {
        public static string Exception = "Exception";
        public static string ExceptionRecoveryFailure = "Exception Recovery Failure";
        public static string FileCreated = "File Created";
        public static string FileMissing = "File Missing";
        public static string FileScannerError = "File Scanner Error";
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
    }

    class LogEvent
    {
        public static string FileName = "EventsLog.txt";
        public static string RecordSeperator = "\n\r\n\r[";
        public static string FieldSeperator = "]\t»>\t";
        public static string DateTimeTypeSeperator = " - ";
        //this is file scanner Specific
        public LogEvent(string LogEventType, string Event)
        {
            //This is File Scanner specific
            bool retry = true;
            Pa:
            try
            {
                if (!File.Exists(File_Scanner.Program.Output+FileName))
                {
                    File.AppendAllText(File_Scanner.Program.Output + FileName, RecordSeperator + DateTime.Now.ToLongTimeString() + DateTimeTypeSeperator + DateTime.Now.ToLongDateString() + DateTimeTypeSeperator + LogEventTypes.FileCreated + FieldSeperator + "EventsLog.txt File Created");
                }

                File.AppendAllText(File_Scanner.Program.Output + FileName, RecordSeperator + DateTime.Now.ToLongTimeString() + DateTimeTypeSeperator + DateTime.Now.ToLongDateString() + DateTimeTypeSeperator + LogEventType + FieldSeperator + "File Scanner.exe > " + Event);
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
            new LogEvent(LogEventTypes.Exception, "Exception Thrown: " + ex.Message + "\r\n\r\nAt: " + ex.StackTrace + "\r\n\r\nExHandle: Not Annouced");
        }

        public ExHandle(bool print, Exception ex)
        {
            new LogEvent(LogEventTypes.Exception, "Exception Thrown: " + ex.Message + "\r\n\r\nAt: " + ex.StackTrace + "\r\n\r\nExHandle: Not Annouced");
        }

        public ExHandle(Exception ex, string Simple)
        {
            new LogEvent(LogEventTypes.Exception, "Simplification: " + Simple + "\r\n\r\nException Thrown: " + ex.Message + "\r\n\r\nAt: " + ex.StackTrace + "\r\n\r\nExHandle: Not Announced. ");
        }
    }
}

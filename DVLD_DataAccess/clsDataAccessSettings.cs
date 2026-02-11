using System;
using System.Diagnostics;
using System.Configuration;

namespace DVLD_DataAccess
{
    static class clsDataAccessSettings
    {
        public static string ConnectionString = "Data Source=.;Initial Catalog=DVLD;Integrated Security=True";

        public static void logErrors(string message)
        {
            string sourceName = "DVLD";
            // Create the event source if it does not exist
            if (!EventLog.SourceExists(sourceName))
            {
                EventLog.CreateEventSource(sourceName, "Application");
            }
            EventLog.WriteEntry(sourceName, message, EventLogEntryType.Error);
        }

    }
}

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccess
{
    public class clsEventLog
    {

        public static void LogOrCreateEventSoures(string Message)
        {
            string SoureName = "DVLDApp";

            try
            {
                if (!EventLog.SourceExists(SoureName))
                {
                    EventLog.CreateEventSource(SoureName, "Application");
                }

                EventLog.WriteEntry(SoureName, Message, EventLogEntryType.Error);
            }
            catch (Exception ex)
            {
                  
            }
          

        }
    }
}

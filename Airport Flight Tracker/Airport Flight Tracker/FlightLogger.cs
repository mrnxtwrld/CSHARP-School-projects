using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Airport_Flight_Tracker
{
    class FlightLogger
    {
        private readonly string boardedFilePath;
        private readonly string cancelledFilePath;
        public FlightLogger(string boardedFilePath, string cancelledFilePath)
        {
            this.boardedFilePath = boardedFilePath;
            this.cancelledFilePath = cancelledFilePath;
        }

        //sync method
       public void LogBoardedPassenger(string name, string seat)
        {
            string entry = $"{name}, {seat}, {DateTime.Now}, Boarded{Environment.NewLine}";
            File.AppendAllText(boardedFilePath, entry);
        }
        public async Task LogBoardedPassengerAsync(string name, string seat)
        {
            string entry = $"{name}, {seat}, {DateTime.Now}, Boarded{Environment.NewLine}";
            await File.AppendAllTextAsync(boardedFilePath, entry);
        }

        //async
       public async Task LogCancelledPassengerAsync(string name, string seat)
        {
            string entry = $"{name}, {seat}, {DateTime.Now}, Cancelled{Environment.NewLine}";
            await File.AppendAllTextAsync(cancelledFilePath, entry);
        }

    }
}

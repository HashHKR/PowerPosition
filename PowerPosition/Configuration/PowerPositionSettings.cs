using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerPosition.Configuration
{
    public class PowerPositionSettings
    {
        public int ExtractIntervalMinutes { get; set; }
        public string CsvOutputPath { get; set; }
        public int MaxRetryAttempts { get; set; } = 3;
        public int RetryDelaySeconds { get; set; } = 5;

    }
}

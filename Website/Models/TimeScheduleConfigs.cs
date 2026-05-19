using Core.Enum;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Website.Models
{
    public class TimeScheduleConfigs
    {
        [JsonConverter(typeof(StringEnumConverter))]
        public EDaysOfWeek Day { get; set; }
        public string StartTime { get; set; } = string.Empty;
        public string EndTime { get; set; } = string.Empty;
        public int Duration { get; set; } = 30;
        public bool IsUsed { get; set; } = true;
        public int Order { get; set; }
    }
}

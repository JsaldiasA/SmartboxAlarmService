using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartboxAlarmService.Model
{
    class EventMessageType
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string ParametersArray { get; set; }
        public string Alias { get; set; }
        public string SendEmail { get; set; }
    }
    
}
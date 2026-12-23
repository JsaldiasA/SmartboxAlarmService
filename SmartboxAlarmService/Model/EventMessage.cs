using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartboxAlarmService.Model
{
    class EventMessage
    {
        public string Id { get; set; }  
        public string MessageText      { get; set; }
        public string CreationDate { get; set; }
        public string Id_MessageType { get; set; }
        public string Id_unidad     { get; set; }
        
        public string EmailSended { get; set; }
        public string DontSend { get; set; }
        
    }
}
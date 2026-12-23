using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace SmartboxAlarmService.Model
{
    class RegistrosDTO
    {
        public string id { get; set; }
        public string unidad_id { get; set; }
        public string ESTADO { get; set; }
        public string VOLUMEN { get; set; }
        public string CAUDAL { get; set; }
        public string SENAL { get; set; }
        public string VOLTAJE { get; set; }
        public string DATETIME { get; set; }
    }
}
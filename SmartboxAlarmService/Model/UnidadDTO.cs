using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartboxAlarmService.Model
{
    class UnidadDTO
    {
        public string Id { get; set; }
        public string Ubicacion { get; set; }
        public string tag { get; set; }
        public string Estado { get; set; }
        public string numero { get; set; }
        public string Volumen { get; set; }
        public string UltimaActualizacion { get; set; }
        public string VolMax { get; set; }
        public string CAUDAL { get; set; }
        public string id_registro { get; set; }
        public string BatNivel { get; set; }
    }
}
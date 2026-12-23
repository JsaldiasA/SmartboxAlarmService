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
    class Unidad : UnidadDTO
    {
        public RegistrosDTO UltimoReg { get; set; }
        public RegistrosDTO AnteriorReg { get; set; }

        public string IdUltimoRegAlertaVoff;

        public string IdUltimoRegAlertaCaudalBajo;

        public string IdUltimoRegAlertaBateriaBaja;
        public int AlertaCaudalVOffCT { get; set; }
        public int AlertaCaudalBajoCT { get; set; }
        public int AlertaBateriaBajaCT { get; set; }
        public bool AlertaVolMaxEnviada { get; set; }
        public void RefreshData(UnidadDTO unidadDTO)
        {
            this.Volumen = unidadDTO.Volumen;
            this.Estado = unidadDTO.Estado;
            this.UltimaActualizacion = unidadDTO.UltimaActualizacion;
        }
        public Unidad()
        {
            AlertaVolMaxEnviada = false;
            AlertaCaudalVOffCT = 0;
            AlertaCaudalBajoCT = 0;
            AlertaBateriaBajaCT = 0;
            IdUltimoRegAlertaVoff = "0";
            IdUltimoRegAlertaCaudalBajo = "0";
            IdUltimoRegAlertaBateriaBaja = "0";
        }
        public void IncrementarAlertaCaudalVOffCT()
        {
            AlertaCaudalVOffCT++;
        }
        public void ResetAlertaCaudalVOffCT()
        { 
            AlertaCaudalVOffCT = 0;
        }
        public void IncrementarAlertaCaudalBajoCT()
        {
            AlertaCaudalBajoCT++;
        }
        public void ResetAlertaCaudalBajoCT()
        {
            AlertaCaudalBajoCT = 0;
        }
        public void IncrementarAlertaBateriaBajaCT()
        {
            AlertaBateriaBajaCT++;
        }
        public void ResetAlertaBateriaBajaCT()
        {
            AlertaBateriaBajaCT = 0;
        }
    }
}
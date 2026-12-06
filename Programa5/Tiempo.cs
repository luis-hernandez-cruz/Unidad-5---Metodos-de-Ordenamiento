using System;
using System.Collections.Generic;
using System.Text;

namespace Programa5_Tiempos
{
    public class MedicionTiempo
    {
        public string NombrePrograma;
        public double TiempoMs;

        public MedicionTiempo(string nombrePrograma, double tiempoMs)
        {
            NombrePrograma = nombrePrograma;
            TiempoMs = tiempoMs;
        }
    }
}

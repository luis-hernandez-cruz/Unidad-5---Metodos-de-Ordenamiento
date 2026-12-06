using System;
using System.Collections.Generic;
using System.Text;

namespace Programa1_Calificaciones
{
    public class Estudiante
    {
        public string Nombre;
        public double Calif;

        public Estudiante(string nombre, double calificacion)
        {
            Nombre = nombre;
            Calif = calificacion;
        }
    }

}
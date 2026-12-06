using System;
using System.Collections.Generic;
using System.Text;

namespace Programa4_Ranking
{
    public class Participante
    {
        public string Nombre;
        public double Puntuacion;

        public Participante(string nombre, double puntuacion)
        {
            Nombre = nombre;
            Puntuacion = puntuacion;
        }
    }
}

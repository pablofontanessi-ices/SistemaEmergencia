using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClasesSistemaEmergencia
{
    public class Paciente
    {
        public string Nombre { get; set; }
        public int NivelGravedad { get; set; } // 1 a 5, siendo 5 el más critico. Podria ser un enum?

        public Paciente(string nombre, int nivelGravedad)
        {
            if (nivelGravedad < 1 || nivelGravedad > 5)
                throw new ArgumentException("El nivel de gravedad debe estar entre 1 y 5.");

            Nombre = nombre;
            NivelGravedad = nivelGravedad;
        }

        public override string ToString()
        {
            return $"{Nombre} (Gravedad: {NivelGravedad})";
        }
    }
}

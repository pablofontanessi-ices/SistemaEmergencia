using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClasesSistemaEmergencia
{
    public class Radio
    {
        public string Modelo { get; private set; }

        public Radio(string modelo)
        {
            Modelo = modelo;
        }

        public void EmitirPitido()
        {
            Console.WriteLine("Cambio y fuera");
        }
    }
}

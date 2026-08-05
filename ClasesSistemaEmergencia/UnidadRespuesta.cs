using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClasesSistemaEmergencia
{
    public abstract class UnidadRespuesta
    {
        public string ID { get; protected set; }
        public string Estado { get; protected set; } = "Disponible"; // "Disponible" o "En Servicio"
        public Radio RadioComunicacion { get; protected set; }

        public UnidadRespuesta(string id)
        {
            ID = id;
            Estado = "Disponible";
            RadioComunicacion = null;
        }

        public void InstalarRadio(Radio radio)
        {
            RadioComunicacion = radio;
            Console.WriteLine($"Radio {radio.Modelo} instalada en la unidad {ID}.");
        }

        public abstract void ProtocoloEmergencia();

        public virtual void FinalizarProtocolo()
        {
            if (RadioComunicacion != null)
            {
                RadioComunicacion.EmitirPitido();
            }
            else
            {
                Console.WriteLine("Error: No hay radio instalada.");
            }
        }
    }
}

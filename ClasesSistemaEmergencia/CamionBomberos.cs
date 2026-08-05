using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClasesSistemaEmergencia
{
    public class CamionBomberos : UnidadRespuesta
    {
        private const int CAPACIDAD_MAXIMA_AGUA = 5000;
        private const int CONSUMO_POR_EMERGENCIA = 1000;
        private int litrosAgua;

        public int LitrosAgua
        {
            get { return litrosAgua; }
            private set
            {
                // Validacion para evitar valores negativos o superiores a la capacidad
                if (value < 0)
                    litrosAgua = 0;
                else if (value > CAPACIDAD_MAXIMA_AGUA)
                    litrosAgua = CAPACIDAD_MAXIMA_AGUA;
                else
                    litrosAgua = value;
            }
        }

        public CamionBomberos(string id)
            : base(id)
        {
            litrosAgua = CAPACIDAD_MAXIMA_AGUA;
        }

        public override void ProtocoloEmergencia()
        {
            Estado = "En Servicio";

            if (LitrosAgua < CONSUMO_POR_EMERGENCIA)
            {
                Console.WriteLine($"Camion de Bomberos {ID}: Agua insuficiente. Disponibles: {LitrosAgua}L. Necesarios: {CONSUMO_POR_EMERGENCIA}L.");
                Console.WriteLine($"   El camion debe ser recargado antes de continuar.");
                Estado = "Disponible";
                return;
            }

            LitrosAgua -= CONSUMO_POR_EMERGENCIA;
            Console.WriteLine($"Camión de Bomberos {ID}: Activando mangueras y comenzando a apagar el fuego.");
            Console.WriteLine($"Agua consumida: {CONSUMO_POR_EMERGENCIA}L. Agua disponible: {LitrosAgua}L");

            FinalizarProtocolo();
            Estado = "Disponible";
        }

        public void RecargarAgua(int litros)
        {
            if (litros < 0 || litros > 5000)
            {
                Console.WriteLine("No se puede recargar una cantidad negativa de agua o mayor a 5000L");
                return;
            }

            int litrosAnteriores = LitrosAgua;
            LitrosAgua += litros;
            Console.WriteLine($"Camion de Bomberos {ID}: Recarga completada.");
            Console.WriteLine($"Agua anterior: {litrosAnteriores}L - Agua actual: {LitrosAgua}L");
        }

        public int ObtenerCapacidadMaxima()
        {
            return CAPACIDAD_MAXIMA_AGUA;
        }
    }
}

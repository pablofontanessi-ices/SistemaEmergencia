using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClasesSistemaEmergencia
{
    public class Ambulancia : UnidadRespuesta
    {
        public List<Paciente> Pacientes { get; private set; }
        public int CapacidadMaximaPacientes { get; private set; }
        public double KitsTraumaDisponibles { get; private set; }

        public Ambulancia(string id, double kitsTrauma = 10, int capacidadMaxima = 3)
            : base(id)
        {
            CapacidadMaximaPacientes = capacidadMaxima;
            KitsTraumaDisponibles = kitsTrauma;
            Pacientes = new List<Paciente>();
        }

        public bool AgregarPaciente(Paciente paciente)
        {
            if (Pacientes.Count >= CapacidadMaximaPacientes)
            {
                Console.WriteLine($"La ambulancia {ID} esta llena. No se pueden agregar mas pacientes.");
                return false;
            }

            Pacientes.Add(paciente);
            Console.WriteLine($"Paciente {paciente.Nombre} agregado a la ambulancia {ID}.");    
            return true;
        }

        public override void ProtocoloEmergencia()
        {
            Estado = "En Servicio";

            if (Pacientes.Count == 0)
            {
                Console.WriteLine($"Ambulancia {ID}: No hay pacientes para atender.");
                Estado = "Disponible";
                return;
            }

            // Encontrar paciente mas grave
            Paciente pacienteMasGrave = Pacientes.OrderByDescending(p => p.NivelGravedad).First();
            double kitNecesario = pacienteMasGrave.NivelGravedad == 5 ? 1.0 : 0.5;

            if (KitsTraumaDisponibles < kitNecesario)
            {
                Console.WriteLine($"Ambulancia {ID}: Kits de trauma insuficientes. Se necesitan {kitNecesario} y disponibles {KitsTraumaDisponibles}.");
                Estado = "Disponible";
                return;
            }

            KitsTraumaDisponibles -= kitNecesario;
            Console.WriteLine($"Ambulancia {ID}: Enviando paramedicos y preparando la camilla.");
            Console.WriteLine($"Atendiendo al paciente: {pacienteMasGrave.Nombre} (Gravedad: {pacienteMasGrave.NivelGravedad})");
            Console.WriteLine($"Kits de trauma consumidos: {kitNecesario}. Disponibles: {KitsTraumaDisponibles}");

            FinalizarProtocolo();
            Estado = "Disponible";
        }

        public void RecargarKitsTrauma(double cantidad)
        {
            KitsTraumaDisponibles += cantidad;
            Console.WriteLine($"Ambulancia {ID}: Kits de trauma recargados. Total: {KitsTraumaDisponibles}");
        }
    }
}

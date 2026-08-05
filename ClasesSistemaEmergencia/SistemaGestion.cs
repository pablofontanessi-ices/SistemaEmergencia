using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClasesSistemaEmergencia
{
    public class SistemaGestion
    {
        public List<UnidadRespuesta> Unidades { get; private set; }
        public List<Radio> RadiosDisponibles { get; private set; }

        public SistemaGestion()
        {
            Unidades = new List<UnidadRespuesta>();
            RadiosDisponibles = new List<Radio>();
        }

        public void RegistrarUnidad(UnidadRespuesta unidad)
        {
            Unidades.Add(unidad);
            Console.WriteLine($"Unidad {unidad.ID} registrada en el sistema.");
        }

        public void CrearRadio(string modelo)
        {
            Radio radio = new Radio(modelo);
            RadiosDisponibles.Add(radio);
            Console.WriteLine($"Radio {modelo} creada y disponible para asignar.");
        }

        public void AsignarRadio(string idUnidad, string modeloRadio)
        {
            UnidadRespuesta unidad = Unidades.FirstOrDefault(u => u.ID == idUnidad);
            if (unidad == null)
            {
                Console.WriteLine($"Unidad {idUnidad} no encontrada.");
                return;
            }

            Radio radio = RadiosDisponibles.FirstOrDefault(r => r.Modelo == modeloRadio);
            if (radio == null)
            {
                Console.WriteLine($"Radio {modeloRadio} no disponible.");
                return;
            }

            unidad.InstalarRadio(radio);
            RadiosDisponibles.Remove(radio);
        }

        public void MostrarEstadoUnidades()
        {
            
            Console.WriteLine("ESTADO DE LAS UNIDADES");
            

            if (Unidades.Count == 0)
            {
                Console.WriteLine("No hay unidades registradas.");
                return;
            }

            foreach (var unidad in Unidades)
            {
                Console.WriteLine($"ID: {unidad.ID}");
                Console.WriteLine($"Estado: {unidad.Estado}");
                Console.WriteLine($"Radio: {(unidad.RadioComunicacion != null ? unidad.RadioComunicacion.Modelo : "No asignada")}");

                if (unidad is Ambulancia ambulancia)
                {
                    Console.WriteLine($"Tipo: Ambulancia");
                    Console.WriteLine($"Pacientes: {ambulancia.Pacientes.Count}/{ambulancia.CapacidadMaximaPacientes}");
                    if (ambulancia.Pacientes.Count > 0)
                    {
                        foreach (var paciente in ambulancia.Pacientes)
                        {
                            Console.WriteLine($"  - {paciente}");
                        }
                    }
                    Console.WriteLine($"Kits de Trauma: {ambulancia.KitsTraumaDisponibles}");
                }
                else if (unidad is CamionBomberos bomberos)
                {
                    Console.WriteLine($"Tipo: Camion de Bomberos");
                    Console.WriteLine($"Agua: {bomberos.LitrosAgua}L / {bomberos.ObtenerCapacidadMaxima()}L");
                }
            }
            
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClasesSistemaEmergencia;

namespace AppSistemaEmergencia
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Se podria mejorar la forma en la que se obtienen los IDs en cada punto en el que se requiere?
            SistemaGestion sistema = new SistemaGestion();
            bool ejecutando = true;

            while (ejecutando)
            {
                MostrarMenuPrincipal();
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        CrearAmbulancia(sistema);
                        break;
                    case "2":
                        CrearCamionBomberos(sistema);
                        break;
                    case "3":
                        CrearRadio(sistema);
                        break;
                    case "4":
                        AsignarRadio(sistema);
                        break;
                    case "5":
                        AgregarPacienteAmbulancia(sistema);
                        break;
                    case "6":
                        EjecutarProtocolo(sistema);
                        break;
                    case "7":
                        RecargarRecursos(sistema);
                        break;
                    case "8":
                        sistema.MostrarEstadoUnidades();
                        break;
                    case "9":
                        SimulacionRapida(sistema);
                        break;
                    case "0":
                        ejecutando = false;
                        Console.WriteLine("Adios");
                        break;
                    default:
                        Console.WriteLine("Opcion invalida, reintente.");
                        break;
                }
            }
        }

        static void MostrarMenuPrincipal()
        {
            Console.WriteLine("1. Crear nueva Ambulancia");
            Console.WriteLine("2. Crear nuevo Camión de Bomberos");
            Console.WriteLine("3. Crear Radio de Comunicación");
            Console.WriteLine("4. Asignar Radio a Unidad");
            Console.WriteLine("5. Agregar Paciente a Ambulancia");
            Console.WriteLine("6. Ejecutar Protocolo de Emergencia");
            Console.WriteLine("7. Recargar Recursos (Agua/Kits)");
            Console.WriteLine("8. Mostrar Estado de Unidades");
            Console.WriteLine("9. Ejecutar Simulación Rápida");
            Console.WriteLine("0. Salir");
            Console.Write("Seleccione una opción: ");
        }

        static void CrearAmbulancia(SistemaGestion sistema)
        {
            Console.Write("Ingrese ID de la abulancia (ej: AMB-001): ");
            string id = Console.ReadLine();

            Console.Write("Ingrese cantidad de Kits de Trauma (ej: 10): ");
            if (double.TryParse(Console.ReadLine(), out double kits))
            {
                Ambulancia ambulancia = new Ambulancia(id, kits);
                sistema.RegistrarUnidad(ambulancia);
            }
            else
            {
                Console.WriteLine("Entrada no valida.");
            }
        }

        static void CrearCamionBomberos(SistemaGestion sistema)
        {
            Console.Write("Ingrese ID del camion de bomberos (ej: CB-001): ");
            string id = Console.ReadLine();

            CamionBomberos camion = new CamionBomberos(id);
            sistema.RegistrarUnidad(camion);
        }

        static void CrearRadio(SistemaGestion sistema)
        {
            Console.Write("Ingrese modelo de la radio (ej: Samsung R5000): ");
            string modelo = Console.ReadLine();
            sistema.CrearRadio(modelo);
        }

        static void AsignarRadio(SistemaGestion sistema)
        {
            Console.Write("Ingrese ID de la unidad: ");
            string idUnidad = Console.ReadLine();

            Console.Write("Ingrese modelo de la radio a asignar: ");
            string modeloRadio = Console.ReadLine();

            sistema.AsignarRadio(idUnidad, modeloRadio);
        }

        static void AgregarPacienteAmbulancia(SistemaGestion sistema)
        {
            Console.Write("Ingrese ID de la ambulancia: ");
            string idAmbulancia = Console.ReadLine();

            var ambulancia = sistema.Unidades.FirstOrDefault(u => u.ID == idAmbulancia) as Ambulancia;
            if (ambulancia == null)
            {
                Console.WriteLine("Ambulancia no encontrada.");
                return;
            }

            Console.Write("Ingrese nombre del paciente: ");
            string nombre = Console.ReadLine();

            Console.Write("Ingrese nivel de gravedad (1-5, siendo 5 el mas critico): ");
            if (int.TryParse(Console.ReadLine(), out int gravedad) && gravedad >= 1 && gravedad <= 5)
            {
                Paciente paciente = new Paciente(nombre, gravedad);
                ambulancia.AgregarPaciente(paciente);
            }
            else
            {
                Console.WriteLine("Nivel de gravedad no valido.");
            }
        }

        static void EjecutarProtocolo(SistemaGestion sistema)
        {
            Console.Write("Ingrese ID de la Unidad: ");
            string id = Console.ReadLine();

            var unidad = sistema.Unidades.FirstOrDefault(u => u.ID == id);
            if (unidad == null)
            {
                Console.WriteLine("Unidad no encontrada.");
                return;
            }

            unidad.ProtocoloEmergencia();
        }

        static void RecargarRecursos(SistemaGestion sistema)
        {
            Console.Write("Ingrese ID de la Unidad: ");
            string id = Console.ReadLine();

            var unidad = sistema.Unidades.FirstOrDefault(u => u.ID == id);
            if (unidad == null)
            {
                Console.WriteLine("Unidad no encontrada.");
                return;
            }

            if (unidad is Ambulancia ambulancia)
            {
                Console.Write("Ingrese cantidad de Kits de Trauma a recargar: ");
                if (double.TryParse(Console.ReadLine(), out double kits))
                {
                    ambulancia.RecargarKitsTrauma(kits);
                }
            }
            else if (unidad is CamionBomberos bomberos)
            {
                Console.Write("Ingrese litros de agua a recargar: ");
                if (int.TryParse(Console.ReadLine(), out int litros))
                {
                    bomberos.RecargarAgua(litros);
                }
            }
        }

        static void SimulacionRapida(SistemaGestion sistema)
        {
            
            Console.WriteLine("SIMULACION RAPIDA DEL SISTEMA");
            

            // Crear ambulancias
            Ambulancia amb1 = new Ambulancia("AMB-001", 10);
            Ambulancia amb2 = new Ambulancia("AMB-002", 5);
            sistema.RegistrarUnidad(amb1);
            sistema.RegistrarUnidad(amb2);

            // Crear camiones de bomberos
            CamionBomberos cb1 = new CamionBomberos("CB-001");
            sistema.RegistrarUnidad(cb1);

            // Crear radios
            sistema.CrearRadio("Motorola M1000");
            sistema.CrearRadio("Samsung R5000");
            sistema.CrearRadio("Motorola TK-3000");

            // Asignar radios
            sistema.AsignarRadio("AMB-001", "Motorola M1000");
            sistema.AsignarRadio("AMB-002", "Samsung R5000");
            sistema.AsignarRadio("CB-001", "Motorola TK-3000");

            // Agregar pacientes
            amb1.AgregarPaciente(new Paciente("Juan Perez", 5));
            amb1.AgregarPaciente(new Paciente("Maria Garcia", 3));
            amb2.AgregarPaciente(new Paciente("Carlos Lopez", 4));
            amb2.AgregarPaciente(new Paciente("Pedro Martinez", 2));

            // Mostrar estado inicial
            sistema.MostrarEstadoUnidades();

            // Ejecutar protocolos
            
            amb1.ProtocoloEmergencia();

            
            cb1.ProtocoloEmergencia();
            // Ejecutar protocolo en ambulancia con kits insuficientes
            amb2.ProtocoloEmergencia();

            // Recargar y reintentar
            amb2.RecargarKitsTrauma(5);
            amb2.ProtocoloEmergencia();

            // Ejecutar protocolo en camión de bomberos con agua insuficiente
            cb1.ProtocoloEmergencia();
            cb1.ProtocoloEmergencia();

            //Recargar agua y reintentar
            cb1.RecargarAgua(2000);
            cb1.ProtocoloEmergencia();

            // Mostrar estado final
            sistema.MostrarEstadoUnidades();

            
            Console.WriteLine("Simulacion completada. Presione cualquier tecla.");
            Console.ReadKey();
        }
    }
}

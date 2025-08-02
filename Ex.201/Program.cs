using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ex._201
{
    internal class Program
    {
        static List<Avion> aviones = new();
        static List<Aeropuerto> aeropuertos = new();
        const string avionFile = "aviones.txt";
        const string aeropuertoFile = "aeropuertos.txt";

        static void Main(string[] args)
        {
            CargarDatos();

            string opcion;
            do
            {
                MostrarMenu();
                opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1": CrearAvion(); break;
                    case "2": ConsultarAviones(); break;
                    case "3": ConsultarAvionPorId(); break;
                    case "4": ModificarAvion(); break;
                    case "5": EliminarAvion(); break;
                    case "6": CrearAeropuerto(); break;
                    case "7": ConsultarAeropuertos(); break;
                    case "8": ConsultarAeropuertoPorId(); break;
                    case "9": ModificarAeropuerto(); break;
                    case "10": EliminarAeropuerto(); break;
                    case "0": Console.WriteLine("Saliendo..."); break;
                    default: Console.WriteLine("Opción inválida."); break;
                }

                Console.WriteLine();
            } while (opcion != "0");

            GuardarDatos();
        }

        static void MostrarMenu()
        {
            Console.WriteLine("=== MENÚ CRUD ===");
            Console.WriteLine("1. Crear Avión");
            Console.WriteLine("2. Consultar todos los Aviones");
            Console.WriteLine("3. Consultar Avión por ID");
            Console.WriteLine("4. Modificar Avión");
            Console.WriteLine("5. Eliminar Avión");
            Console.WriteLine("6. Crear Aeropuerto");
            Console.WriteLine("7. Consultar todos los Aeropuertos");
            Console.WriteLine("8. Consultar Aeropuerto por ID");
            Console.WriteLine("9. Modificar Aeropuerto");
            Console.WriteLine("10. Eliminar Aeropuerto");
            Console.WriteLine("0. Salir");
            Console.Write("Opción: ");
        }

        // CRUD Avión
        static void CrearAvion()
        {
            Console.Write("Modelo: "); string modelo = Console.ReadLine();
            Console.Write("Marca: "); string marca = Console.ReadLine();
            Console.Write("Capacidad: "); int capacidad = int.Parse(Console.ReadLine());
            Console.Write("Tipo de motor: "); string motor = Console.ReadLine();

            var avion = new Avion(modelo, marca, capacidad, motor);
            aviones.Add(avion);
            Console.WriteLine("Avión creado.");
        }

        static void ConsultarAviones()
        {
            foreach (var a in aviones)
                Console.WriteLine(a);
        }

        static void ConsultarAvionPorId()
        {
            Console.Write("ID: "); int id = int.Parse(Console.ReadLine());
            var avion = aviones.Find(a => a.Id == id);
            Console.WriteLine(avion != null ? avion.ToString() : "No encontrado.");
        }

        static void ModificarAvion()
        {
            Console.Write("ID: "); int id = int.Parse(Console.ReadLine());
            var avion = aviones.Find(a => a.Id == id);
            if (avion == null) { Console.WriteLine("No encontrado."); return; }

            Console.Write("Nuevo modelo: "); avion.Modelo = Console.ReadLine();
            Console.Write("Nueva marca: "); avion.Marca = Console.ReadLine();
            Console.Write("Nueva capacidad: "); avion.Capacidad = int.Parse(Console.ReadLine());
            Console.Write("Nuevo motor: "); avion.TipoMotor = Console.ReadLine();
            Console.WriteLine("Avión modificado.");
        }

        static void EliminarAvion()
        {
            Console.Write("ID: "); int id = int.Parse(Console.ReadLine());
            aviones.RemoveAll(a => a.Id == id);
            Console.WriteLine("Avión eliminado.");
        }

        // CRUD Aeropuerto
        static void CrearAeropuerto()
        {
            Console.Write("Ciudad: "); string ciudad = Console.ReadLine();
            Console.Write("País: "); string pais = Console.ReadLine();
            Console.Write("Nombre: "); string nombre = Console.ReadLine();
            Console.Write("Número de pistas: "); int pistas = int.Parse(Console.ReadLine());

            var aeropuerto = new Aeropuerto(ciudad, pais, nombre, pistas);
            aeropuertos.Add(aeropuerto);
            Console.WriteLine("Aeropuerto creado.");
        }

        static void ConsultarAeropuertos()
        {
            foreach (var a


        }
    }
}

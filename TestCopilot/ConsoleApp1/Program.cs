using System;
using System.Collections.Generic;

namespace ProyectoFinalFundamentos
{
    class Program
    {
        static List<string> nombresEstudiantes = new List<string>();
        static List<string> idsEstudiantes = new List<string>();
        static List<List<string>> asignaturasEstudiantes = new List<List<string>>();
        static List<List<double>> notasEstudiantes = new List<List<double>>();

        static void Main(string[] args)
        {
            bool salir = false;

            Console.WriteLine("*****************************************************");
            Console.WriteLine(" SISTEMA DE GESTION DE CALIFICACIONES DE ESTUDIANTES ");
            Console.WriteLine("*****************************************************");

            while (!salir)
            {
                MostrarMenu();
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        AgregarEstudiante();
                        break;
                    case "2":
                        AgregarCalificacion();
                        break;
                    case "3":
                        MostrarPromedioEstudiante();
                        break;
                    case "4":
                        MostrarTodosLosRegistros();
                        break;
                    case "5":
                        salir = true;
                        Console.WriteLine("Saliendo del programa...");
                        break;
                    default:
                        Console.WriteLine("Opcion no valida. Intentelo de nuevo.");
                        break;
                }

                if (!salir)
                {
                    Console.WriteLine("\nPulse una tecla para continuar...");
                    Console.ReadKey();
                    Console.Clear();
                }
            }
        }

        static void MostrarMenu()
        {
            Console.WriteLine("\nSeleccione una opcion:");
            Console.WriteLine("1. Anadir nuevo estudiante");
            Console.WriteLine("2. Asignar calificacion");
            Console.WriteLine("3. Calcular nota media de un estudiante");
            Console.WriteLine("4. Mostrar registros de estudiantes");
            Console.WriteLine("5. Salir");
            Console.Write("Opcion: ");
        }

        static void AgregarEstudiante()
        {
            Console.Write("Introduzca el nombre del estudiante: ");
            string nombre = Console.ReadLine();

            Console.Write("Introduzca el ID del estudiante: ");
            string id = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(id))
            {
                Console.WriteLine("El nombre y el ID no pueden estar vacios.");
                return;
            }

            if (BuscarIndiceEstudiantePorId(id) != -1)
            {
                Console.WriteLine("Ya existe un estudiante con ese ID.");
                return;
            }

            nombresEstudiantes.Add(nombre);
            idsEstudiantes.Add(id);
            asignaturasEstudiantes.Add(new List<string>());
            notasEstudiantes.Add(new List<double>());

            Console.WriteLine("Estudiante anadido correctamente.");
        }

        static void AgregarCalificacion()
        {
            if (nombresEstudiantes.Count == 0)
            {
                Console.WriteLine("No hay estudiantes registrados.");
                return;
            }

            Console.Write("Introduzca el ID del estudiante: ");
            string id = Console.ReadLine();

            int indice = BuscarIndiceEstudiantePorId(id);

            if (indice == -1)
            {
                Console.WriteLine("No se encontro ningun estudiante con ese ID.");
                return;
            }

            Console.Write("Introduzca la asignatura: ");
            string asignatura = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(asignatura))
            {
                Console.WriteLine("La asignatura no puede estar vacia.");
                return;
            }

            Console.Write("Introduzca la calificacion (0-10): ");
            string entradaNota = Console.ReadLine();

            double nota;
            bool esNumero = double.TryParse(entradaNota, out nota);

            if (!esNumero)
            {
                Console.WriteLine("La calificacion debe ser numerica.");
                return;
            }

            if (nota < 0 || nota > 10)
            {
                Console.WriteLine("La calificacion debe estar entre 0 y 10.");
                return;
            }

            int indiceAsignatura = BuscarIndiceAsignatura(indice, asignatura);

            if (indiceAsignatura != -1)
            {
                notasEstudiantes[indice][indiceAsignatura] = nota;
                Console.WriteLine("La calificacion ya existia y ha sido actualizada.");
            }
            else
            {
                asignaturasEstudiantes[indice].Add(asignatura);
                notasEstudiantes[indice].Add(nota);
                Console.WriteLine("Calificacion anadida correctamente.");
            }
        }

        static void MostrarPromedioEstudiante()
        {
            if (nombresEstudiantes.Count == 0)
            {
                Console.WriteLine("No hay estudiantes registrados.");
                return;
            }

            Console.Write("Introduzca el ID del estudiante: ");
            string id = Console.ReadLine();

            int indice = BuscarIndiceEstudiantePorId(id);

            if (indice == -1)
            {
                Console.WriteLine("No se encontro ningun estudiante con ese ID.");
                return;
            }

            double promedio = CalcularPromedio(indice);

            Console.WriteLine("La nota media de " + nombresEstudiantes[indice] + " es: " + promedio.ToString("F2"));
        }

        static void MostrarTodosLosRegistros()
        {
            if (nombresEstudiantes.Count == 0)
            {
                Console.WriteLine("No hay estudiantes registrados.");
                return;
            }

            Console.WriteLine("\n===== REGISTRO DE ESTUDIANTES =====");

            for (int i = 0; i < nombresEstudiantes.Count; i++)
            {
                Console.WriteLine("\nEstudiante " + (i + 1) + ":");
                Console.WriteLine("Nombre: " + nombresEstudiantes[i]);
                Console.WriteLine("ID: " + idsEstudiantes[i]);

                if (asignaturasEstudiantes[i].Count == 0)
                {
                    Console.WriteLine("No tiene calificaciones registradas.");
                }
                else
                {
                    Console.WriteLine("Calificaciones:");

                    for (int j = 0; j < asignaturasEstudiantes[i].Count; j++)
                    {
                        Console.WriteLine("- " + asignaturasEstudiantes[i][j] + ": " + notasEstudiantes[i][j].ToString("F2"));
                    }

                    Console.WriteLine("Promedio: " + CalcularPromedio(i).ToString("F2"));
                }
            }
        }

        static int BuscarIndiceEstudiantePorId(string id)
        {
            for (int i = 0; i < idsEstudiantes.Count; i++)
            {
                if (idsEstudiantes[i] == id)
                {
                    return i;
                }
            }

            return -1;
        }

        static int BuscarIndiceAsignatura(int indiceEstudiante, string asignatura)
        {
            for (int i = 0; i < asignaturasEstudiantes[indiceEstudiante].Count; i++)
            {
                if (asignaturasEstudiantes[indiceEstudiante][i].ToLower() == asignatura.ToLower())
                {
                    return i;
                }
            }

            return -1;
        }

        static double CalcularPromedio(int indiceEstudiante)
        {
            if (notasEstudiantes[indiceEstudiante].Count == 0)
            {
                return 0;
            }

            double suma = 0;

            foreach (double nota in notasEstudiantes[indiceEstudiante])
            {
                suma += nota;
            }

            return suma / notasEstudiantes[indiceEstudiante].Count;
        }
    }
}
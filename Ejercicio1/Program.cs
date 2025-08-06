namespace Ejercicio1
{
    public class Program
    {
        //Variable global: lista que almacenara nuestras tareas
        static List<string> tareas = new List<string>();
        
        static void Main(string[] args)
        {
            
            //Titulo del proyecto
            Console.WriteLine("===== Gestor de tareas =====");
                        
            //Variable para controlar si el usuario quiere continuar
            bool continuar = true;

            //Bucle principal: se repita hasta que el usuario decida salir
            while (continuar)
            {
                MostrarMenu();

                //Leemos la opcion digitada por el usuario

                string opcion = Console.ReadLine();

                //Switch, ejecutara distintas opciones segun lo seleccionado
                switch (opcion)
                {
                    case "1":
                        AgregarTarea();
                        break;
                    case "2":
                        MostrarTareas();
                        break;
                    case "3":
                        continuar = false;//para salir del bucle
                        Console.WriteLine("Hasta luego!");
                        break;
                    default:
                        Console.WriteLine("Opcion no es valida, intentar de nuevo");
                        break;
                }
                // Pausa para que el usuario pueda leer el resultado
                Console.WriteLine("\nPresiona cualquier tecla para continuar...");
                Console.ReadKey(); //Espera a que el usuario presione una tecla
                Console.Clear(); // Limpiar la pantalla
            }
        }

        static void MostrarMenu()
        {
            Console.WriteLine("\nQue quieres hacer: ?");
            Console.WriteLine("1. Agregar tarea");
            Console.WriteLine("2. Mostrar tareas");
            Console.WriteLine("3. Salir");
            Console.WriteLine("ELige una opción");
            /*
            Console.WriteLine("\nQue quieres hacer:?");
            Console.WriteLine("1. Agregar Tarea");
            Console.WriteLine("2. Mostrar Tareas");
            Console.WriteLine("3. Salir");
            Console.WriteLine("Elige una opción");
            */
        }

        static void AgregarTarea()
        {
            Console.WriteLine("Escribe la nueva tarea: ");
            string nuevaTarea = Console.ReadLine();

            //validacion
            if (!string.IsNullOrWhiteSpace(nuevaTarea))
            {
                tareas.Add(nuevaTarea);
                //Interpolacion de string.
                Console.WriteLine($"Tarea '{nuevaTarea}' agregada exitosamente");
            }
            else 
            {
                Console.WriteLine("No se puede agregar una tarea vacía.");
            }

            /*
            Console.WriteLine("Escribe la nueva tarea:");
            string nuevaTarea = Console.ReadLine();

            //Validación
            if (!string.IsNullOrWhiteSpace(nuevaTarea))
            {
                tareas.Add(nuevaTarea);
                //Interpolación de string
                Console.WriteLine($"Tarea '{nuevaTarea}' agregada exitosamente");

            }
            else
            {
                Console.WriteLine("No puedes agregar una tarea vacia.");
            }
            */
        }

        static void MostrarTareas()
        {
            Console.WriteLine("Tus tareas");
            //Verifica si es que hay tareas
            if (tareas.Count == 0)
            {
                Console.WriteLine("No tienes tareas registradas");
                return;
            }
            //Bucle for recorremos todas las tareas y las mostramos
            for (int i = 0; i < tareas.Count; i++)
            {
                Console.WriteLine($"{i+1}. {tareas[i]}");
            }
        }
    }


    
    

}


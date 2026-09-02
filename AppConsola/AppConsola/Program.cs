using AccesoDatos.Models;
using AccesoDatos.Repositories;
using AccesoDatos.Models;

// 1. Instanciamos el repositorio.
IGenericRepository<Autor> autorRepository = new GenericRepository<Autor>();
IGenericRepository<Libro> libroRepository = new GenericRepository<Libro>();



bool continuar = true;

while (continuar)
{
    Console.WriteLine("=================================================");
    Console.WriteLine("\tGestión de Usuarios");
    Console.WriteLine("=================================================");
    Console.WriteLine();
    Console.WriteLine("1. Agregar usuario (Alta)");
    Console.WriteLine("2. Agregar libro (Alta)");
    Console.WriteLine("3. Ver libro (Ver)");
    Console.WriteLine("4. Modificar autores (Modificar)");
    Console.WriteLine("5. Modificar el nombre de un libro o eliminarlo.");
    Console.WriteLine("0. Salir");
    Console.WriteLine();

    Console.Write("Seleccione una opción: ");
    string opcion = Console.ReadLine();
    Console.Clear();

    switch (opcion)
    {
        case "1":
            AltaAutor();
            break;

        case "2":
            AltaLibro();
            break;

        case "3":
            VerLibro();
            break;

        case "4":
            ModificarAutor();
            break;

        case"5":
            ModificarLibro_eliminarlo();
            break;

        case "0":
            Console.WriteLine("¡Cerrando el sistema de usuarios!");
            continuar = false;
            break;

        default:
            Console.WriteLine("Opción no válida. Intente nuevamente.");
            PresioneParaContinuar();
            break;
    }
}

void AltaAutor()
{
    Console.Write("Ingrese el nombre del autor: ");
    string name = Console.ReadLine();

    Console.Write("Ingrese el apellido del autor: ");
    string lastName = Console.ReadLine();

    var nuevoAutor = new Autor
    {
        Nombre = name,
        Apellido = lastName
    };

    autorRepository.Agregar(nuevoAutor);
    Console.WriteLine("Autor agregado exitosamente.");
    PresioneParaContinuar();
}

void AltaLibro()
{
    MostrarListaAutores(autorRepository);
    Console.Write("Ingrese el ID del autor del libro: ");

    if (int.TryParse(Console.ReadLine(), out int id))
    {
        var autorSeleccionado = autorRepository.ObtenerPorId(id);

        if (autorSeleccionado != null)
        {
            Console.Write($"Ingrese el título del libro: ");
            string titulo = Console.ReadLine();

            var nuevoLibro = new Libro
            {
                Titulo = titulo,
                AutorId = id
            };

            libroRepository.Agregar(nuevoLibro);
            Console.WriteLine("Libro agregado exitosamente.");
        }
        else
        {
            Console.WriteLine("No se encontró ningún autor con ese ID.");
        }
    }
    else
    {
        Console.WriteLine("ID inválido.");
    }
    PresioneParaContinuar();
}

void VerLibro()
{
    MostrarListaLibros(libroRepository);
    Console.Write("Ingrese el ID del libro a ver: ");

    if (int.TryParse(Console.ReadLine(), out int id))
    {
        var libro = libroRepository.ObtenerPorId(id);
        if (libro != null)
        {
            Console.WriteLine($"Título: {libro.Titulo}");
            Console.WriteLine($"Autor ID: {libro.AutorId}");
        }
        else
        {
            Console.WriteLine("No se encontró ningún libro con ese ID.");
        }
    }
    else
    {
        Console.WriteLine("ID inválido.");
    }
    PresioneParaContinuar();
}

void ModificarAutor()
{
    MostrarListaAutores(autorRepository);
    Console.Write("Ingrese el ID del autor a modificar: ");

    if (int.TryParse(Console.ReadLine(), out int id))
    {
        var autor = autorRepository.ObtenerPorId(id);
        if (autor != null)
        {
            Console.Write("Ingrese el nuevo nombre del autor: ");
            string name = Console.ReadLine();

            Console.Write("Ingrese el nuevo apellido del autor: ");
            string lastName = Console.ReadLine();

            autor.Nombre = name;
            autor.Apellido = lastName;

            autorRepository.Actualizar(autor);
            Console.WriteLine("Autor modificado exitosamente.");
        }
        else
        {
            Console.WriteLine("No se encontró ningún autor con ese ID.");
        }
    }
    else
    {
        Console.WriteLine("ID inválido.");
    }
    PresioneParaContinuar();
}

void MostrarListaLibros(IGenericRepository<Libro> libroRepository)
{
    throw new NotImplementedException();
}

void VisualizarAutores()
{
    MostrarListaAutores(autorRepository);
    PresioneParaContinuar();
}
void ModificarLibro_eliminarlo()
{
    MostrarListaLibros(libroRepository);
    Console.WriteLine("Seleccione una opción:");
    Console.WriteLine("1. Modificar libro");
    Console.WriteLine("2. Eliminar libro");
    int opcion = int.Parse(Console.ReadLine());
    Console.Write("Ingrese el ID del libro a " + (opcion == 1 ? "modificar" : "eliminar") + ": ");

    if (int.TryParse(Console.ReadLine(), out int id))
    {
        var libro = libroRepository.ObtenerPorId(id);
        if (libro != null)
        {
            if (opcion == 1)
            {
                Console.Write("Ingrese el nuevo título del libro: ");
                string titulo = Console.ReadLine();
                libro.Titulo = titulo;
                libroRepository.Actualizar(libro);
            }
            else
            {
                libroRepository.Eliminar(libro);
                Console.WriteLine("Libro eliminado exitosamente.");
            }
            Console.WriteLine("Libro modificado exitosamente.");
        }
        else
        {
            Console.WriteLine("No se encontró ningún libro con ese ID.");
        }
    }
    else
    {
        Console.WriteLine("ID inválido.");
    }
    PresioneParaContinuar();
}

void MostrarListaAutores(IGenericRepository<Autor> repository)
{
    Console.WriteLine("--- LISTADO ACTUAL EN BASE DE DATOS ---");
    var autores = repository.ObtenerTodos();

    if (!autores.Any())
    {
        Console.WriteLine("[La tabla está vacía]");
    }
    else
    {
        foreach (var a in autores)
        {
            Console.WriteLine($"ID: {a.Id} | Nombre: {a.Nombre} {a.Apellido}");
        }
    }
    Console.WriteLine("---------------------------------------");
    Console.WriteLine();
}

void PresioneParaContinuar()
{
    Console.WriteLine("\nPresione cualquier tecla para continuar...");
    Console.ReadKey();
    Console.Clear();
}


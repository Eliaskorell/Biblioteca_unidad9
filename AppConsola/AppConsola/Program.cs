using AccesoDatos.Data;
using AccesoDatos.Models;
using AccesoDatos.Models;
using AccesoDatos.Repositories;

// 1. Instanciamos el repositorio.
IGenericRepository<Autor> autorRepository = new GenericRepository<Autor>();
IGenericRepository<Libro> libroRepository = new GenericRepository<Libro>();
IGenericRepository<Categoria> categoriaRepository = new GenericRepository<Categoria>();



bool continuar = true;

while (continuar)
{
    Console.WriteLine("=================================================");
    Console.WriteLine("\tGestión de Usuarios");
    Console.WriteLine("=================================================");
    Console.WriteLine();
    Console.WriteLine("1. Agregar usuario (Alta)");
    Console.WriteLine("2. Agregar categoría (Alta)");
    Console.WriteLine("3. Agregar libro (Alta)");
    Console.WriteLine("4. Ver libro (Ver)");
    Console.WriteLine("5. Ver categorías (Ver)");
    Console.WriteLine("6. Modificar autores (Modificar)");
    Console.WriteLine("7. Modificar el nombre de un libro o eliminarlo.");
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
            AltaCategoria();
            break;
        case "3":
            AltaLibro();
            break;

        case "4":
            VerLibro();
            break;

        case "5":
            VerCategorias();
            break;

        case "6":
            ModificarAutor();
            break;

        case"7":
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
void MostrarListaCategorias(IGenericRepository<Categoria> repository)
{
    Console.WriteLine("--- LISTADO DE CATEGORÍAS ---");

    var categorias = repository.ObtenerTodos();

    if (!categorias.Any())
    {
        Console.WriteLine("[No hay categorías registradas]");
    }
    else
    {
        foreach (var categoria in categorias)
        {
            Console.WriteLine($"ID: {categoria.Id} | Nombre: {categoria.Nombre}");
        }
    }

    Console.WriteLine("----------------------------");
}
void AltaCategoria()
{
    Console.Write("Ingrese el nombre de la categoría: ");
    string nombre = Console.ReadLine();

    var nuevaCategoria = new Categoria
    {
        Nombre = nombre
    };

    categoriaRepository.Agregar(nuevaCategoria);

    Console.WriteLine("Categoría agregada exitosamente.");
    PresioneParaContinuar();
}
void AltaLibro()
{
    MostrarListaAutores(autorRepository);

    Console.Write("Ingrese el ID del autor del libro: ");

    if (int.TryParse(Console.ReadLine(), out int autorId))
    {
        var autorSeleccionado = autorRepository.ObtenerPorId(autorId);

        if (autorSeleccionado != null)
        {
            MostrarListaCategorias(categoriaRepository);

            Console.Write("Ingrese el ID de la categoría del libro: ");

            if (int.TryParse(Console.ReadLine(), out int categoriaId))
            {
                var categoriaSeleccionada = categoriaRepository.ObtenerPorId(categoriaId);

                if (categoriaSeleccionada != null)
                {
                    Console.Write("Ingrese el título del libro: ");
                    string titulo = Console.ReadLine();

                    Console.Write("Ingrese el año de publicación: ");
                    int.TryParse(Console.ReadLine(), out int anio);

                    var nuevoLibro = new Libro
                    {
                        Titulo = titulo,
                        AutorId = autorId,
                        CategoriaId = categoriaId,
                        AnioPublicacion = anio,
                        Activo = true
                    };

                    libroRepository.Agregar(nuevoLibro);

                    Console.WriteLine("Libro agregado exitosamente.");
                }
                else
                {
                    Console.WriteLine("No se encontró ninguna categoría con ese ID.");
                }
            }
            else
            {
                Console.WriteLine("ID de categoría inválido.");
            }
        }
        else
        {
            Console.WriteLine("No se encontró ningún autor con ese ID.");
        }
    }
    else
    {
        Console.WriteLine("ID de autor inválido.");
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

            autorRepository.Modificar(autor);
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
    Console.WriteLine("--- LISTADO DE LIBROS ---");

    var libros = libroRepository.ObtenerTodosCon("Autor");

    if (!libros.Any())
    {
        Console.WriteLine("[No hay libros registrados]");
    }
    else
    {
        foreach (var libro in libros)
        {
            Console.WriteLine(
                $"ID: {libro.Id} | " +
                $"Título: {libro.Titulo} | " +
                $"Año: {libro.AnioPublicacion} | " +
                $"Autor: {libro.Autor.Nombre} | " +
                $"Activo: {libro.Activo}"
            );
        }
    }
}
void VisualizarAutores()
{
    MostrarListaAutores(autorRepository);
    PresioneParaContinuar();
}
void VerCategorias()
{
    MostrarListaCategorias(categoriaRepository);
    PresioneParaContinuar();
}
void ModificarLibro_eliminarlo()
{
    MostrarListaLibros(libroRepository);

    Console.WriteLine("Seleccione una opción:");
    Console.WriteLine("1. Modificar libro");
    Console.WriteLine("2. Eliminar libro");

    int opcion = int.Parse(Console.ReadLine());

    Console.Write("Ingrese el ID del libro: ");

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
                libroRepository.Modificar(libro);

                Console.WriteLine("Libro modificado exitosamente.");
            }
            else if (opcion == 2)
            {
                libro.Activo = false;
                libroRepository.Modificar(libro);

                Console.WriteLine("Libro eliminado lógicamente.");
            }
            else
            {
                Console.WriteLine("Opción inválida.");
            }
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


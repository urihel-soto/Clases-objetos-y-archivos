using System;
using System.IO;

class Libros
{
    public string Codigo { get; set; }
    public string Titulo { get; set; }
    public string Autor { get; set; }
    public int Anio { get; set; }
    public string Editorial { get; set; }
    public int NumeroPaginas { get; set; }
}

class Program
{
    static void Main(string[] args)
    {
        Libros[] biblioteca = new Libros[5];

        // Captura de datos
        for (int i = 0; i < biblioteca.Length; i++)
        {
            Console.WriteLine("\n===== LIBRO " + (i + 1) + " =====");

            biblioteca[i] = new Libros();

            Console.Write("Código: ");
            biblioteca[i].Codigo = Console.ReadLine();

            Console.Write("Título: ");
            biblioteca[i].Titulo = Console.ReadLine();

            Console.Write("Autor: ");
            biblioteca[i].Autor = Console.ReadLine();

            Console.Write("Año de publicación: ");
            biblioteca[i].Anio = int.Parse(Console.ReadLine());

            Console.Write("Editorial: ");
            biblioteca[i].Editorial = Console.ReadLine();

            Console.Write("Número de páginas: ");
            biblioteca[i].NumeroPaginas = int.Parse(Console.ReadLine());
        }

        // Mostrar información en consola
        Console.WriteLine("\n===== BIBLIOTECA REGISTRADA =====");

        for (int i = 0; i < biblioteca.Length; i++)
        {
            Console.WriteLine("\n--- LIBRO " + (i + 1) + " ---");
            Console.WriteLine("Código: " + biblioteca[i].Codigo);
            Console.WriteLine("Título: " + biblioteca[i].Titulo);
            Console.WriteLine("Autor: " + biblioteca[i].Autor);
            Console.WriteLine("Año: " + biblioteca[i].Anio);
            Console.WriteLine("Editorial: " + biblioteca[i].Editorial);
            Console.WriteLine("Páginas: " + biblioteca[i].NumeroPaginas);
        }

        // Guardar información en archivo de texto
        using (StreamWriter archivo = new StreamWriter("libros.txt"))
        {
            for (int i = 0; i < biblioteca.Length; i++)
            {
                archivo.WriteLine("LIBRO " + (i + 1));
                archivo.WriteLine("Código: " + biblioteca[i].Codigo);
                archivo.WriteLine("Título: " + biblioteca[i].Titulo);
                archivo.WriteLine("Autor: " + biblioteca[i].Autor);
                archivo.WriteLine("Año: " + biblioteca[i].Anio);
                archivo.WriteLine("Editorial: " + biblioteca[i].Editorial);
                archivo.WriteLine("Páginas: " + biblioteca[i].NumeroPaginas);
                archivo.WriteLine("---------------------------");
            }
        }

        Console.WriteLine("\nLos datos se guardaron correctamente en libros.txt");

        Console.ReadKey();
    }
}

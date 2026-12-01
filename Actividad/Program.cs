using System;
using System.IO;
using System.Text;

class Program
{
    const int CANTIDAD = 5;

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Libros[] libros = new Libros[CANTIDAD];

        // 1. Leer los datos por teclado
        for (int i = 0; i < CANTIDAD; i++)
        {
            Console.WriteLine("\n--- Ingrese los datos del Libro " + (i + 1) + " ---");

            Console.Write("Código: ");
            string codigo = Console.ReadLine();

            Console.Write("Título: ");
            string titulo = Console.ReadLine();

            Console.Write("Autor: ");
            string autor = Console.ReadLine();

            int anio = LeerEntero("Año: ");

            Console.Write("Editorial: ");
            string editorial = Console.ReadLine();

            int paginas = LeerEntero("Número de páginas: ");

            libros[i] = new Libros(codigo, titulo, autor, anio, editorial, paginas);
        }

        // 2. Mostrar los datos en pantalla
        Console.WriteLine("\n===== LISTADO DE LIBROS =====\n");
        for (int i = 0; i < CANTIDAD; i++)
        {
            Console.WriteLine(libros[i].Mostrar(i + 1));
        }

        // 3. Guardar los datos en un archivo de texto
        try
        {
            using (StreamWriter sw = new StreamWriter("libros.txt", false, Encoding.UTF8))
            {
                for (int i = 0; i < CANTIDAD; i++)
                {
                    sw.WriteLine(libros[i].Mostrar(i + 1));
                }
            }
            Console.WriteLine("Los datos se guardaron en el archivo libros.txt");
        }
        catch (IOException e)
        {
            Console.WriteLine("Error al escribir el archivo: " + e.Message);
        }

        Console.WriteLine("\nPresione Enter para salir...");
        Console.ReadLine();
    }

    // Lee un entero validando que el usuario escriba un número
    static int LeerEntero(string mensaje)
    {
        int valor;
        while (true)
        {
            Console.Write(mensaje);
            if (int.TryParse(Console.ReadLine(), out valor))
                return valor;
            Console.WriteLine("Valor inválido. Escriba un número entero.");
        }
    }
}

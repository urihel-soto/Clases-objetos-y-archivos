public class Libros
{
    public string Codigo { get; set; }
    public string Titulo { get; set; }
    public string Autor { get; set; }
    public int Anio { get; set; }
    public string Editorial { get; set; }
    public int NumeroPaginas { get; set; }

    public Libros(string codigo, string titulo, string autor, int anio,
                  string editorial, int numeroPaginas)
    {
        Codigo = codigo;
        Titulo = titulo;
        Autor = autor;
        Anio = anio;
        Editorial = editorial;
        NumeroPaginas = numeroPaginas;
    }

    // Devuelve los datos del libro con el letrero "Libro N"
    public string Mostrar(int numero)
    {
        return "Libro " + numero + "\n"
             + "Código: " + Codigo + "\n"
             + "Título: " + Titulo + "\n"
             + "Autor: " + Autor + "\n"
             + "Año: " + Anio + "\n"
             + "Editorial: " + Editorial + "\n"
             + "Número de páginas: " + NumeroPaginas + "\n";
    }
}

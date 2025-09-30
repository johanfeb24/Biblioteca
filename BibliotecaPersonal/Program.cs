using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaPersonal
{
    class Program
    {
        static void Main(string[] args)
        {
            //Crear el objeto de la Clase Biblioteca
            Biblioteca miBiblioteca = new Biblioteca();

            //Agregar Libros (Constructor Libro)
            miBiblioteca.AgregarLibro(new Libro("Cien Años de Soledad", "Gabirel Garcia Marquez"));
            miBiblioteca.AgregarLibro(new Libro("La Casa del Dragon", "George R.R Martin"));
            miBiblioteca.AgregarLibro(new Libro("Aranjuez", "Gilmer Mesa"));

            //Listar Libros
            miBiblioteca.ListarLibros();

            //Marcar uno como Leido
            miBiblioteca.MarcarComoLeido("Cien Años de Soledad");

            //Volver a Listar
            miBiblioteca.ListarLibros();

            Console.ReadLine();
        }
    }
    public class Libro
    {
        //ATRIBUTOS Y PROPIEDADES
        public string Titulo { get; set; }
        public string Autor {  get; set; }
        public bool Leido {  get; private set; }

        //CONSTRUCTOR
        public Libro(string titulo, string autor)
        {
            Titulo = titulo;
            Autor = autor;
            Leido = false;
        }
        public void MarcarLeido()
        {
            Leido = true;
        }
        public override string ToString() //Sobreescritura de Metodo
        {
            return $"{Titulo} - {Autor} [{(Leido ? "Leido": "No Leido")}]"; //Operador ternario
        }
    }
    public class Biblioteca
    {
        //ATRIBUTOS
        private List<Libro> libros = new List<Libro>();

        //METODO
        public void AgregarLibro(Libro libro)
        {
            libros.Add(libro);
        }

        //METODO
        public void MarcarComoLeido(string titulo)
        {
            foreach (var libro in libros)
            {
                if (libro.Titulo.Equals(titulo, StringComparison.OrdinalIgnoreCase)) //StringCOmparison.OrdinalIgnoreCase le dice a .Equals que ignore mayusculas y minusculas
                {
                    libro.MarcarLeido();
                    Console.WriteLine($"\nEl libro \"{titulo}\" fue marcado como leido.");
                    return;
                }
            }
            Console.WriteLine($"No se encontro el libro con titulo \"{titulo}\".");
        }
        //METODO
        public void ListarLibros()
        {
            Console.WriteLine("\nLista de Libros en la biblioteca: ");
            foreach(var libro in libros)
            {
                Console.WriteLine(libro);
            }
        }
    }
}

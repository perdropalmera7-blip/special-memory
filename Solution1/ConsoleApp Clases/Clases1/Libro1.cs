using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp_Clases.Clases1
{
    internal class Libro1
    {
        //Cuando es en privado se pone _ guion bajo y el nombre en minuscula
        //get obtener valor
        //set asignar
        public string Titulo { get; set; }
        public int Paginas { get; set; }
        public DateTime FechaDePublicacion { get; set; }
        public Autor Autor { get; set; } // de tipo autor porque ya hay una clase que se llama asi
        public List<string> Indice { get; set; }
        
        //sirve para mostar el valor inicializado or defecto
        public Libro1()
        {

            Console.WriteLine("LLamo al metodo contructor");
            this.Titulo = "sin titulo";
            this.Paginas = 0;
            this.FechaDePublicacion = new DateTime();
            this.Autor = new Autor();//new Autor
            this.Indice = new List<string>();
         

        }
        public string MostrarInformacion()
        {
            return " El titulo es " + Titulo + " Numero de paginas " + Paginas.ToString() + " Fecha de publicacion " + FechaDePublicacion.ToString() + " Nombre de Autor " + Autor + " Indice " + Indice[0].ToString() + " Categoria ";

        }

    }
}

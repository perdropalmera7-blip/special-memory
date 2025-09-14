using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pruebas
{
    public class Biblioteca
    {


    }
    internal class Libro
    {
        //Cuando es en privado se pone _ guion bajo y el nombre en minuscula
        //get obtener valor
        //set asignar
        public string Titulo {  get; set; }
        public int Paginas { get; set; }
        public DateTime FechaDePublicacion {  get; set; }
        public string Autor {  get; set; }
        public List<string> Indice { get; set; }
        public string Categoria {  get; set; }
        public int Cantidad {  get; set; } 
        //Constructor 
        //sirve para mostar el valor inicializado or defecto
        public Libro()
        {

            Console.WriteLine("LLamo al metodo contructor");
            this.Titulo = "sin titulo";
            this.Paginas = 0;
            this.FechaDePublicacion = new DateTime(2000, 02, 02);
            this.Autor = "Sin definir";
            this.Indice = new List<string>();
            this.Categoria = "No se ";
            this.Cantidad = 0;
            
        }
        
       
    }
   
   
}

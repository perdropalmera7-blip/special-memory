using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp_Clases.Clases1
{
    public class Biblioteca
    {
        //se quita el set porque no queremos que la informacion se modifique o sustituya 
        public List<Libro1> Catalogo { get; }



        public Biblioteca() //primer constructor vacio
        { 
        this.Catalogo = new List<Libro1>(); //inicializa el catalogo osea la lista

        }
        public void AgregarLibro(Libro1 libroIn) //metodo para agrear un libro
        {
           this.Catalogo.Add(libroIn);//.add añadir informacion
        }
        public void EliminarLbro(Libro1 libroIn)//metodo para eliminar un numero
        {
            this.Catalogo.Remove(libroIn);//.Remove para quitra informacion
        }
        
    }
}

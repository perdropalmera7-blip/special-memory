using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp_Clases.Clases1
{
    public class Prestamo
    {
        public List<Libro1> LibrosPrestados {  get; }
        public Estudiante Estudiante { get; set; }
        public DateTime FechaDePrestamo { get; }
        public bool Multa {  get; set; }



        public Prestamo(Estudiante estudianteIn)
        { 
        this.LibrosPrestados = new List<Libro1>();
            this.Estudiante = estudianteIn;
            this.FechaDePrestamo =DateTime.Now;
            this.Multa = false;
        }
    }
}

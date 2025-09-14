using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp_Clases.Clases1
{
    public class Estudiante
    {
        public string Nombre {  get; set; }

        public int CI { get; set; }

        public string Carrera {  get; set; }

        public bool Estado {  get; set; } //para saber si el estado del estudiante es bueno osea si puede prestarse un libro

        public Estudiante() 
        { 
        this.Nombre = "Sin Asignar";
            this.CI = 0;
            this.Carrera = "Sin Asignar";
            this.Estado = true;
        }
        public Estudiante(string nombreIn, int ciIN, string carreraIN ,bool estadoIn = true)// sobre carga para poder ingresar datos
        {
            this.Nombre = nombreIn;
            this.CI = ciIN;
            this.Carrera = carreraIN;
            this.Estado= estadoIn;
        }
    }
}

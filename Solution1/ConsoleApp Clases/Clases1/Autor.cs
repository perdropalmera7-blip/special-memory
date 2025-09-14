using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp_Clases.Clases1
{
    public class Autor
    {
        public string Nombre { get; set; }

        public string Nacionalidad { get; set; }

        public Autor() //constructor vacio para inicializar si nop se puso datos por defecto le da "Sin Asignar"
        {
            this.Nombre = "Sin Asignar";
            this.Nacionalidad = "Sin Asignar";

        }
        public Autor(string nombreIN , string nacionalidadIn )//sobrecarga para queel usuario pueda añadir los espacios Nombre y Nacionalidad
        {
            this.Nombre = nombreIN;
            this.Nacionalidad = nacionalidadIn;
        }

    }
}

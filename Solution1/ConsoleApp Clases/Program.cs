using ConsoleApp_Clases.Clases1;
using ConsoleApp_Clases.Formularios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp_Clases
{
    internal class Program
    {
        static void Main(string[] args)
        {
            FormPrincipal formPrincipal = new FormPrincipal();
            formPrincipal.Text = "Formulario Principal";
            formPrincipal.ShowDialog();
        }
    }
}

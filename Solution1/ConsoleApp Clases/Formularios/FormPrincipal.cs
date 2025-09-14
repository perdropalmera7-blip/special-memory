using ConsoleApp_Clases.Clases1; // se agrga la carpeta de clases
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ConsoleApp_Clases.Formularios
{
    public partial class FormPrincipal : Form
    {
        public static List<Autor> AutoresUpds = new List<Autor>();
        public static List<Estudiante> EstudiantesUpds = new List<Estudiante>();
        public static Biblioteca bibliotecaUpds = new Biblioteca();
        public static List<Prestamo> PrestamoUpds = new List<Prestamo>();
        public FormPrincipal()
        {
            InitializeComponent();
        }

     
    }
}

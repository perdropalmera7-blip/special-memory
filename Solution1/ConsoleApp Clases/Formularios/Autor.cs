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
    public partial class Autor : Form
    {
        public Autor()
        {
            InitializeComponent();
            TablaAutor.Columns.Add("Nombre" , "NOMBRE   ");
            TablaAutor.Columns.Add("nacionalidad", "NACIONALIDAD");
            Actualizar();
        }
        public void CargarNacionalidad()
        {
            comboBox1.Items.Add("Boliviano");
            comboBox1.Items.Add("Argentino");
            comboBox1.Items.Add("Brasil");
        }
        public void Actualizar()
        {
            TablaAutor.Rows.Clear();
            foreach(Autor objAutor in FormPrincipal.AutoresUpds)
            {
                TablaAutor.Rows.Add(objAutor.textBox1, objAutor.comboBox1);
            }
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Autor nuevoAutor = new Autor();
            nuevoAutor.textBox1 = textBox1;


        }
    }
}

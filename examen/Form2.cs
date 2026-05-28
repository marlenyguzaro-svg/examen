using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace examen
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            byte nota1 = byte.Parse(textnota1.Text);//aqui estamos guardando una variable utilizando nuestro TexBox
            byte nota2 = byte.Parse(textnota2.Text);//aqui estamos guardando una variable utilizando nuestro TexBox
            byte nota3 = byte.Parse(textnota2.Text);//aqui estamos guardando una variable utilizando nuestro TexBox
            float promedio =(nota1+nota2+nota3)/3 // esta es la forma de nuestro promedio 
                MessageBox. Show("El resultadoes"+promedio)// mostramos el resultado en pantalla
        }
    }
}

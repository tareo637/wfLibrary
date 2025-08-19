using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace wfLibrary
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            //Generar un objeto (instanciar) de la clase de libro (Book)
            Book oBook = new Book();
            oBook.idbook = "123abc";
            oBook.title = "Los pecados de Ines de Hinojas";
            oBook.acqdate = DateTime.Now;
            oBook.price = 120000;
            oBook.available = false;
            MessageBox.Show($"Id: {oBook.idbook}\n" +
                            $"Titulo: {oBook.title}\n" +
                            $"Fecha Adq. {oBook.acqdate}\n" +
                            $"Disponible: {(oBook.available ? "Si" : "No")}");
        }
    }
}

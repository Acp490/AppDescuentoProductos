using AppDescuentoProductos.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppDescuentoProductos
{
    public partial class Form1 : Form
    {

        

        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {


        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            
            // Validaciones
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Debe ingresar el nombre del producto.");
                return;
            }

            if (!decimal.TryParse(txtPrecio.Text, out decimal precio) || precio <= 0)
            {
                MessageBox.Show("Ingrese un precio válido mayor que cero.");
                return;
            }

            // Obtener tipo seleccionado
            string tipo = cmbTipo.SelectedItem.ToString();
            Producto producto;

            // Crear objeto según el tipo seleccionado
            switch (tipo)
            {
                case "Tecnología":
                    producto = new ProductoTecnologia(txtNombre.Text, precio);
                    break;

                case "Alimento":
                    producto = new ProductoAlimento(txtNombre.Text, precio);
                    break;

                default:
                    producto = new Producto(txtNombre.Text, precio); // general
                    break;
            }

            // Calcular descuento
            decimal descuento = producto.CalcularDescuento();
            decimal precioFinal = producto.Precio - descuento;

            // Mostrar resultado
            lblResultado.Text = $"Precio final: {precioFinal:C}";
        }

        

        private void Form1_Load(object sender, EventArgs e)
        {
        
            cmbTipo.Items.Add("Tecnología");
            cmbTipo.Items.Add("Alimento");
            cmbTipo.Items.Add("General");

            cmbTipo.SelectedIndex = 0; // Selecciona el primero por defecto
        }

        private void txtPrecio_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmbTipo_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}


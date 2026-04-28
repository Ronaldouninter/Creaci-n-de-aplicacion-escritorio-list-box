using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Creación_de_aplicacion_escritorio_list_box
{
    /// <summary>
    /// Ronaldo Nuñez   28/04/2026
    /// en este proyecto se crea una aplicacion de escritorio con el fin de mostrar un resumen de un vehiculo, se utilizan controles como text box, combo box, list box, radio button y check box para ingresar la informacion del vehiculo, ademas se aplica un estilo moderno a la interfaz utilizando colores y fuentes agradables a la vista.
    /// </summary>
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }



        private void Btnresumen_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TextbPlaca.Text))
            {
                MessageBox.Show("La placa no puede estar vacía");
                return;
            }

            if (string.IsNullOrWhiteSpace(TextbModelo.Text))
            {
                MessageBox.Show("El modelo no puede estar vacío");
                return;
            }

            if (ListBMarca.SelectedIndex == -1)
            {
                MessageBox.Show("Selecciona una marca");
                return;
            }

            if (CombobColor.SelectedIndex == -1)
            {
                MessageBox.Show("Selecciona un color");
                return;
            }

            if (!RadiobGasolina.Checked && !RadiobDiesel.Checked && !RadiobElectrico.Checked)
            {
                MessageBox.Show("Selecciona un tipo de combustible");
                return;
            }

            string placa = TextbPlaca.Text;
            string modelo = TextbModelo.Text;
            string marca = ListBMarca.SelectedItem.ToString();
            string color = CombobColor.SelectedItem.ToString();
            int año = (int)NumericUpAño.Value;

          
            string combustible = "";
            if (RadiobGasolina.Checked) combustible = "Gasolina";
            else if (RadiobDiesel.Checked) combustible = "Diésel";
            else if (RadiobElectrico.Checked) combustible = "Eléctrico";

 
            string extras = "";

            if (CheckbAireacondicionado.Checked) extras += "Aire acondicionado, ";
            if (checkBGps.Checked) extras += "GPS, ";
            if (ChechBCamarareversa.Checked) extras += "Cámara reversa, ";

            if (extras == "")
                extras = "Ninguno";
            else
                extras = extras.TrimEnd(',', ' ');

         
            string resumen =
                "=== RESUMEN DEL VEHÍCULO ===\n\n" +
                "Placa: " + placa + "\n" +
                "Modelo: " + modelo + "\n" +
                "Marca: " + marca + "\n" +
                "Color: " + color + "\n" +
                "Año: " + año + "\n" +
                "Combustible: " + combustible + "\n" +
                "Extras: " + extras;

            labelResumen.Text = resumen;
        }

        private void Form1_Load(object sender, EventArgs e)
        
        {

               this.BackColor = Color.FromArgb(245, 247, 250); 


                AplicarEstiloLabels(this);


                LabelTitulo.ForeColor = Color.FromArgb(33, 37, 41);
                LabelTitulo.Font = new Font("Segoe UI", 16, FontStyle.Bold);


                labelResumen.ForeColor = Color.FromArgb(33, 37, 41);
                labelResumen.Font = new Font("Segoe UI", 10, FontStyle.Regular);


                Btnresumen.BackColor = Color.FromArgb(0, 123, 255);
                Btnresumen.ForeColor = Color.White;
                Btnresumen.FlatStyle = FlatStyle.Flat;
                Btnresumen.FlatAppearance.BorderSize = 0;
                Btnresumen.Cursor = Cursors.Hand;
                Btnresumen.Font = new Font("Segoe UI", 10, FontStyle.Bold);


                Btnresumen.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 105, 217);
                Btnresumen.FlatAppearance.MouseDownBackColor = Color.FromArgb(0, 90, 190);

                TextbPlaca.BackColor = Color.White;
                TextbPlaca.ForeColor = Color.Black;

                TextbModelo.BackColor = Color.White;
                TextbModelo.ForeColor = Color.Black;


                CombobColor.BackColor = Color.White;
                CombobColor.ForeColor = Color.Black;
                CombobColor.FlatStyle = FlatStyle.Flat;


                ListBMarca.BackColor = Color.White;
                ListBMarca.ForeColor = Color.Black;

                NumericUpAño.BackColor = Color.White;
                NumericUpAño.ForeColor = Color.Black;


                RadiobGasolina.ForeColor = Color.FromArgb(33, 37, 41);
                RadiobDiesel.ForeColor = Color.FromArgb(33, 37, 41);
                RadiobElectrico.ForeColor = Color.FromArgb(33, 37, 41);


                CheckbAireacondicionado.ForeColor = Color.FromArgb(33, 37, 41);
                checkBGps.ForeColor = Color.FromArgb(33, 37, 41);
                ChechBCamarareversa.ForeColor = Color.FromArgb(33, 37, 41);

            }

            private void AplicarEstiloLabels(Control contenedor)
            {
            foreach (Control c in contenedor.Controls)
            {
                if (c is Label)
                {
                    c.ForeColor = Color.FromArgb(73, 80, 87); 
                    c.Font = new Font("Segoe UI", 10, FontStyle.Regular);
                }

                if (c.HasChildren)
                {
                    AplicarEstiloLabels(c);
                }
            }





            }



    }
}




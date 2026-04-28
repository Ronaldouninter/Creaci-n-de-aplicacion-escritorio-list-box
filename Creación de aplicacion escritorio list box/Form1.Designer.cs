namespace Creación_de_aplicacion_escritorio_list_box
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.LabelTitulo = new System.Windows.Forms.Label();
            this.TextbPlaca = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.TextbModelo = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.ListBMarca = new System.Windows.Forms.ListBox();
            this.label6 = new System.Windows.Forms.Label();
            this.CombobColor = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.NumericUpAño = new System.Windows.Forms.NumericUpDown();
            this.label8 = new System.Windows.Forms.Label();
            this.RadiobGasolina = new System.Windows.Forms.RadioButton();
            this.RadiobDiesel = new System.Windows.Forms.RadioButton();
            this.RadiobElectrico = new System.Windows.Forms.RadioButton();
            this.label9 = new System.Windows.Forms.Label();
            this.CheckbAireacondicionado = new System.Windows.Forms.CheckBox();
            this.checkBGps = new System.Windows.Forms.CheckBox();
            this.ChechBCamarareversa = new System.Windows.Forms.CheckBox();
            this.Btnresumen = new System.Windows.Forms.Button();
            this.label10 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.labelResumen = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.NumericUpAño)).BeginInit();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // LabelTitulo
            // 
            this.LabelTitulo.AutoSize = true;
            this.LabelTitulo.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabelTitulo.ForeColor = System.Drawing.Color.Gray;
            this.LabelTitulo.Location = new System.Drawing.Point(151, 9);
            this.LabelTitulo.Name = "LabelTitulo";
            this.LabelTitulo.Size = new System.Drawing.Size(271, 28);
            this.LabelTitulo.TabIndex = 0;
            this.LabelTitulo.Text = "Registro de Vehiculos ";
            // 
            // TextbPlaca
            // 
            this.TextbPlaca.Location = new System.Drawing.Point(84, 149);
            this.TextbPlaca.Name = "TextbPlaca";
            this.TextbPlaca.Size = new System.Drawing.Size(100, 22);
            this.TextbPlaca.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(26, 95);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(156, 22);
            this.label2.TabIndex = 2;
            this.label2.Text = "Datos del Vehiculo";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(27, 149);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(51, 19);
            this.label3.TabIndex = 3;
            this.label3.Text = "Placa:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(27, 204);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(68, 19);
            this.label4.TabIndex = 4;
            this.label4.Text = "Modelo:";
            // 
            // TextbModelo
            // 
            this.TextbModelo.Location = new System.Drawing.Point(95, 204);
            this.TextbModelo.Name = "TextbModelo";
            this.TextbModelo.Size = new System.Drawing.Size(100, 22);
            this.TextbModelo.TabIndex = 5;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(26, 284);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(57, 19);
            this.label5.TabIndex = 6;
            this.label5.Text = "Marca:";
            // 
            // ListBMarca
            // 
            this.ListBMarca.FormattingEnabled = true;
            this.ListBMarca.ItemHeight = 16;
            this.ListBMarca.Items.AddRange(new object[] {
            "Toyota",
            "Nissan",
            "Honda",
            "Ford",
            "Chevrolet"});
            this.ListBMarca.Location = new System.Drawing.Point(95, 284);
            this.ListBMarca.Name = "ListBMarca";
            this.ListBMarca.Size = new System.Drawing.Size(159, 132);
            this.ListBMarca.TabIndex = 7;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(26, 463);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(54, 19);
            this.label6.TabIndex = 8;
            this.label6.Text = "Color:";
            // 
            // CombobColor
            // 
            this.CombobColor.FormattingEnabled = true;
            this.CombobColor.Items.AddRange(new object[] {
            "Rojo",
            "Azul",
            "Blanco",
            "Negro",
            "Gris"});
            this.CombobColor.Location = new System.Drawing.Point(83, 462);
            this.CombobColor.Name = "CombobColor";
            this.CombobColor.Size = new System.Drawing.Size(121, 24);
            this.CombobColor.TabIndex = 9;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(33, 543);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(0, 16);
            this.label7.TabIndex = 10;
            // 
            // NumericUpAño
            // 
            this.NumericUpAño.Location = new System.Drawing.Point(83, 546);
            this.NumericUpAño.Maximum = new decimal(new int[] {
            2026,
            0,
            0,
            0});
            this.NumericUpAño.Minimum = new decimal(new int[] {
            2000,
            0,
            0,
            0});
            this.NumericUpAño.Name = "NumericUpAño";
            this.NumericUpAño.Size = new System.Drawing.Size(149, 22);
            this.NumericUpAño.TabIndex = 11;
            this.NumericUpAño.Value = new decimal(new int[] {
            2000,
            0,
            0,
            0});
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(19, 24);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(107, 21);
            this.label8.TabIndex = 12;
            this.label8.Text = "Combustible:";
            // 
            // RadiobGasolina
            // 
            this.RadiobGasolina.AutoSize = true;
            this.RadiobGasolina.Location = new System.Drawing.Point(22, 67);
            this.RadiobGasolina.Name = "RadiobGasolina";
            this.RadiobGasolina.Size = new System.Drawing.Size(82, 20);
            this.RadiobGasolina.TabIndex = 13;
            this.RadiobGasolina.TabStop = true;
            this.RadiobGasolina.Text = "Gasolina";
            this.RadiobGasolina.UseVisualStyleBackColor = true;
            // 
            // RadiobDiesel
            // 
            this.RadiobDiesel.AutoSize = true;
            this.RadiobDiesel.Location = new System.Drawing.Point(22, 93);
            this.RadiobDiesel.Name = "RadiobDiesel";
            this.RadiobDiesel.Size = new System.Drawing.Size(67, 20);
            this.RadiobDiesel.TabIndex = 14;
            this.RadiobDiesel.TabStop = true;
            this.RadiobDiesel.Text = "Diesel";
            this.RadiobDiesel.UseVisualStyleBackColor = true;
            // 
            // RadiobElectrico
            // 
            this.RadiobElectrico.AutoSize = true;
            this.RadiobElectrico.Location = new System.Drawing.Point(22, 119);
            this.RadiobElectrico.Name = "RadiobElectrico";
            this.RadiobElectrico.Size = new System.Drawing.Size(80, 20);
            this.RadiobElectrico.TabIndex = 15;
            this.RadiobElectrico.TabStop = true;
            this.RadiobElectrico.Text = "Electrico";
            this.RadiobElectrico.UseVisualStyleBackColor = true;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(18, 16);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(63, 21);
            this.label9.TabIndex = 16;
            this.label9.Text = "Extras:";
            // 
            // CheckbAireacondicionado
            // 
            this.CheckbAireacondicionado.AutoSize = true;
            this.CheckbAireacondicionado.Location = new System.Drawing.Point(21, 47);
            this.CheckbAireacondicionado.Name = "CheckbAireacondicionado";
            this.CheckbAireacondicionado.Size = new System.Drawing.Size(147, 20);
            this.CheckbAireacondicionado.TabIndex = 17;
            this.CheckbAireacondicionado.Text = "Aire Acondicionado";
            this.CheckbAireacondicionado.UseVisualStyleBackColor = true;
            // 
            // checkBGps
            // 
            this.checkBGps.AutoSize = true;
            this.checkBGps.Location = new System.Drawing.Point(21, 73);
            this.checkBGps.Name = "checkBGps";
            this.checkBGps.Size = new System.Drawing.Size(54, 20);
            this.checkBGps.TabIndex = 18;
            this.checkBGps.Text = "Gps";
            this.checkBGps.UseVisualStyleBackColor = true;
            // 
            // ChechBCamarareversa
            // 
            this.ChechBCamarareversa.AutoSize = true;
            this.ChechBCamarareversa.Location = new System.Drawing.Point(21, 99);
            this.ChechBCamarareversa.Name = "ChechBCamarareversa";
            this.ChechBCamarareversa.Size = new System.Drawing.Size(132, 20);
            this.ChechBCamarareversa.TabIndex = 19;
            this.ChechBCamarareversa.Text = "Camara Reversa";
            this.ChechBCamarareversa.UseVisualStyleBackColor = true;
            // 
            // Btnresumen
            // 
            this.Btnresumen.Location = new System.Drawing.Point(340, 536);
            this.Btnresumen.Name = "Btnresumen";
            this.Btnresumen.Size = new System.Drawing.Size(212, 32);
            this.Btnresumen.TabIndex = 20;
            this.Btnresumen.Text = "Mostrar Resumen";
            this.Btnresumen.UseVisualStyleBackColor = true;
            this.Btnresumen.Click += new System.EventHandler(this.Btnresumen_Click);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(27, 546);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(42, 19);
            this.label10.TabIndex = 21;
            this.label10.Text = "Año:";
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.RadiobElectrico);
            this.panel2.Controls.Add(this.RadiobDiesel);
            this.panel2.Controls.Add(this.RadiobGasolina);
            this.panel2.Controls.Add(this.label8);
            this.panel2.Location = new System.Drawing.Point(337, 95);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(217, 151);
            this.panel2.TabIndex = 23;
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.ChechBCamarareversa);
            this.panel3.Controls.Add(this.checkBGps);
            this.panel3.Controls.Add(this.CheckbAireacondicionado);
            this.panel3.Controls.Add(this.label9);
            this.panel3.Location = new System.Drawing.Point(337, 304);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(215, 142);
            this.panel3.TabIndex = 24;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.labelResumen);
            this.panel1.Location = new System.Drawing.Point(143, 585);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(362, 272);
            this.panel1.TabIndex = 25;
            // 
            // labelResumen
            // 
            this.labelResumen.AutoSize = true;
            this.labelResumen.Location = new System.Drawing.Point(3, 0);
            this.labelResumen.Name = "labelResumen";
            this.labelResumen.Size = new System.Drawing.Size(0, 16);
            this.labelResumen.TabIndex = 0;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(605, 973);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.Btnresumen);
            this.Controls.Add(this.NumericUpAño);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.CombobColor);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.ListBMarca);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.TextbModelo);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.TextbPlaca);
            this.Controls.Add(this.LabelTitulo);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.NumericUpAño)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label LabelTitulo;
        private System.Windows.Forms.TextBox TextbPlaca;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox TextbModelo;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ListBox ListBMarca;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox CombobColor;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.NumericUpDown NumericUpAño;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.RadioButton RadiobGasolina;
        private System.Windows.Forms.RadioButton RadiobDiesel;
        private System.Windows.Forms.RadioButton RadiobElectrico;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.CheckBox CheckbAireacondicionado;
        private System.Windows.Forms.CheckBox checkBGps;
        private System.Windows.Forms.CheckBox ChechBCamarareversa;
        private System.Windows.Forms.Button Btnresumen;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label labelResumen;
    }
}


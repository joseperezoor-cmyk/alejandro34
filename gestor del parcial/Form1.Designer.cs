namespace GestorEstudiantes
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
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tpRegistro = new System.Windows.Forms.TabPage();
            this.lstLog = new System.Windows.Forms.ListBox();
            this.btnGuardarCSV = new System.Windows.Forms.Button();
            this.btnCargarCSV = new System.Windows.Forms.Button();
            this.btnRegistar = new System.Windows.Forms.Button();
            this.chkArte = new System.Windows.Forms.CheckBox();
            this.chkMusica = new System.Windows.Forms.CheckBox();
            this.chkDeportes = new System.Windows.Forms.CheckBox();
            this.rdoFemenino = new System.Windows.Forms.RadioButton();
            this.rdoMasculino = new System.Windows.Forms.RadioButton();
            this.txbNota3 = new System.Windows.Forms.TextBox();
            this.txbNota2 = new System.Windows.Forms.TextBox();
            this.txbNota1 = new System.Windows.Forms.TextBox();
            this.txbEdad = new System.Windows.Forms.TextBox();
            this.txbNombre = new System.Windows.Forms.TextBox();
            this.tpVisualizacion = new System.Windows.Forms.TabPage();
            this.tpEmail = new System.Windows.Forms.TabPage();
            this.dgtDatos = new System.Windows.Forms.DataGridView();
            this.lstNombres = new System.Windows.Forms.ListBox();
            this.txbBuscar = new System.Windows.Forms.TextBox();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.txbEmail = new System.Windows.Forms.TextBox();
            this.txbAsunto = new System.Windows.Forms.TextBox();
            this.txbMensaje = new System.Windows.Forms.TextBox();
            this.btnAdjuntar = new System.Windows.Forms.Button();
            this.btnEnviar = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.EMAIL = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.pbEstado = new System.Windows.Forms.PictureBox();
            this.tabControl1.SuspendLayout();
            this.tpRegistro.SuspendLayout();
            this.tpVisualizacion.SuspendLayout();
            this.tpEmail.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgtDatos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbEstado)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tpRegistro);
            this.tabControl1.Controls.Add(this.tpVisualizacion);
            this.tabControl1.Controls.Add(this.tpEmail);
            this.tabControl1.Location = new System.Drawing.Point(34, 30);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(693, 370);
            this.tabControl1.TabIndex = 0;
            // 
            // tpRegistro
            // 
            this.tpRegistro.Controls.Add(this.label9);
            this.tpRegistro.Controls.Add(this.label8);
            this.tpRegistro.Controls.Add(this.label7);
            this.tpRegistro.Controls.Add(this.label6);
            this.tpRegistro.Controls.Add(this.label5);
            this.tpRegistro.Controls.Add(this.lstLog);
            this.tpRegistro.Controls.Add(this.btnGuardarCSV);
            this.tpRegistro.Controls.Add(this.btnCargarCSV);
            this.tpRegistro.Controls.Add(this.btnRegistar);
            this.tpRegistro.Controls.Add(this.chkArte);
            this.tpRegistro.Controls.Add(this.chkMusica);
            this.tpRegistro.Controls.Add(this.chkDeportes);
            this.tpRegistro.Controls.Add(this.rdoFemenino);
            this.tpRegistro.Controls.Add(this.rdoMasculino);
            this.tpRegistro.Controls.Add(this.txbNota3);
            this.tpRegistro.Controls.Add(this.txbNota2);
            this.tpRegistro.Controls.Add(this.txbNota1);
            this.tpRegistro.Controls.Add(this.txbEdad);
            this.tpRegistro.Controls.Add(this.txbNombre);
            this.tpRegistro.Location = new System.Drawing.Point(4, 25);
            this.tpRegistro.Name = "tpRegistro";
            this.tpRegistro.Size = new System.Drawing.Size(685, 341);
            this.tpRegistro.TabIndex = 0;
            this.tpRegistro.Text = "REGISTRO";
            this.tpRegistro.UseVisualStyleBackColor = true;
            // 
            // lstLog
            // 
            this.lstLog.FormattingEnabled = true;
            this.lstLog.ItemHeight = 16;
            this.lstLog.Location = new System.Drawing.Point(438, 233);
            this.lstLog.Name = "lstLog";
            this.lstLog.Size = new System.Drawing.Size(120, 84);
            this.lstLog.TabIndex = 13;
            // 
            // btnGuardarCSV
            // 
            this.btnGuardarCSV.Location = new System.Drawing.Point(549, 168);
            this.btnGuardarCSV.Name = "btnGuardarCSV";
            this.btnGuardarCSV.Size = new System.Drawing.Size(95, 24);
            this.btnGuardarCSV.TabIndex = 12;
            this.btnGuardarCSV.Text = "guardar csv";
            this.btnGuardarCSV.UseVisualStyleBackColor = true;
            // 
            // btnCargarCSV
            // 
            this.btnCargarCSV.Location = new System.Drawing.Point(451, 168);
            this.btnCargarCSV.Name = "btnCargarCSV";
            this.btnCargarCSV.Size = new System.Drawing.Size(83, 24);
            this.btnCargarCSV.TabIndex = 11;
            this.btnCargarCSV.Text = "cargar csv";
            this.btnCargarCSV.UseVisualStyleBackColor = true;
            // 
            // btnRegistar
            // 
            this.btnRegistar.Location = new System.Drawing.Point(358, 169);
            this.btnRegistar.Name = "btnRegistar";
            this.btnRegistar.Size = new System.Drawing.Size(75, 23);
            this.btnRegistar.TabIndex = 10;
            this.btnRegistar.Text = "registrar";
            this.btnRegistar.UseVisualStyleBackColor = true;
            this.btnRegistar.Click += new System.EventHandler(this.btnRegistar_Click);
            // 
            // chkArte
            // 
            this.chkArte.AutoSize = true;
            this.chkArte.Location = new System.Drawing.Point(451, 96);
            this.chkArte.Name = "chkArte";
            this.chkArte.Size = new System.Drawing.Size(52, 20);
            this.chkArte.TabIndex = 9;
            this.chkArte.Text = "arte";
            this.chkArte.UseVisualStyleBackColor = true;
            // 
            // chkMusica
            // 
            this.chkMusica.AutoSize = true;
            this.chkMusica.Location = new System.Drawing.Point(451, 68);
            this.chkMusica.Name = "chkMusica";
            this.chkMusica.Size = new System.Drawing.Size(72, 20);
            this.chkMusica.TabIndex = 8;
            this.chkMusica.Text = "musica";
            this.chkMusica.UseVisualStyleBackColor = true;
            // 
            // chkDeportes
            // 
            this.chkDeportes.AutoSize = true;
            this.chkDeportes.Location = new System.Drawing.Point(451, 41);
            this.chkDeportes.Name = "chkDeportes";
            this.chkDeportes.Size = new System.Drawing.Size(83, 20);
            this.chkDeportes.TabIndex = 7;
            this.chkDeportes.Text = "deportes";
            this.chkDeportes.UseVisualStyleBackColor = true;
            // 
            // rdoFemenino
            // 
            this.rdoFemenino.AutoSize = true;
            this.rdoFemenino.Location = new System.Drawing.Point(167, 250);
            this.rdoFemenino.Name = "rdoFemenino";
            this.rdoFemenino.Size = new System.Drawing.Size(83, 20);
            this.rdoFemenino.TabIndex = 6;
            this.rdoFemenino.TabStop = true;
            this.rdoFemenino.Text = "femenino";
            this.rdoFemenino.UseVisualStyleBackColor = true;
            // 
            // rdoMasculino
            // 
            this.rdoMasculino.AutoSize = true;
            this.rdoMasculino.Location = new System.Drawing.Point(36, 250);
            this.rdoMasculino.Name = "rdoMasculino";
            this.rdoMasculino.Size = new System.Drawing.Size(89, 20);
            this.rdoMasculino.TabIndex = 5;
            this.rdoMasculino.TabStop = true;
            this.rdoMasculino.Text = "masculino";
            this.rdoMasculino.UseVisualStyleBackColor = true;
            // 
            // txbNota3
            // 
            this.txbNota3.Location = new System.Drawing.Point(104, 186);
            this.txbNota3.Name = "txbNota3";
            this.txbNota3.Size = new System.Drawing.Size(100, 22);
            this.txbNota3.TabIndex = 4;
            // 
            // txbNota2
            // 
            this.txbNota2.Location = new System.Drawing.Point(104, 139);
            this.txbNota2.Name = "txbNota2";
            this.txbNota2.Size = new System.Drawing.Size(100, 22);
            this.txbNota2.TabIndex = 3;
            // 
            // txbNota1
            // 
            this.txbNota1.Location = new System.Drawing.Point(104, 95);
            this.txbNota1.Name = "txbNota1";
            this.txbNota1.Size = new System.Drawing.Size(100, 22);
            this.txbNota1.TabIndex = 2;
            // 
            // txbEdad
            // 
            this.txbEdad.Location = new System.Drawing.Point(104, 54);
            this.txbEdad.Name = "txbEdad";
            this.txbEdad.Size = new System.Drawing.Size(100, 22);
            this.txbEdad.TabIndex = 1;
            // 
            // txbNombre
            // 
            this.txbNombre.Location = new System.Drawing.Point(104, 16);
            this.txbNombre.Name = "txbNombre";
            this.txbNombre.Size = new System.Drawing.Size(100, 22);
            this.txbNombre.TabIndex = 0;
            // 
            // tpVisualizacion
            // 
            this.tpVisualizacion.Controls.Add(this.btnBuscar);
            this.tpVisualizacion.Controls.Add(this.txbBuscar);
            this.tpVisualizacion.Controls.Add(this.pbEstado);
            this.tpVisualizacion.Controls.Add(this.lstNombres);
            this.tpVisualizacion.Controls.Add(this.dgtDatos);
            this.tpVisualizacion.Location = new System.Drawing.Point(4, 25);
            this.tpVisualizacion.Name = "tpVisualizacion";
            this.tpVisualizacion.Padding = new System.Windows.Forms.Padding(3);
            this.tpVisualizacion.Size = new System.Drawing.Size(685, 341);
            this.tpVisualizacion.TabIndex = 1;
            this.tpVisualizacion.Text = "VISUALIZACION";
            this.tpVisualizacion.UseVisualStyleBackColor = true;
            // 
            // tpEmail
            // 
            this.tpEmail.Controls.Add(this.label4);
            this.tpEmail.Controls.Add(this.EMAIL);
            this.tpEmail.Controls.Add(this.label3);
            this.tpEmail.Controls.Add(this.label2);
            this.tpEmail.Controls.Add(this.label1);
            this.tpEmail.Controls.Add(this.btnEnviar);
            this.tpEmail.Controls.Add(this.btnAdjuntar);
            this.tpEmail.Controls.Add(this.txbMensaje);
            this.tpEmail.Controls.Add(this.txbAsunto);
            this.tpEmail.Controls.Add(this.txbEmail);
            this.tpEmail.Location = new System.Drawing.Point(4, 25);
            this.tpEmail.Name = "tpEmail";
            this.tpEmail.Size = new System.Drawing.Size(685, 341);
            this.tpEmail.TabIndex = 2;
            this.tpEmail.Text = "EMAIL";
            this.tpEmail.UseVisualStyleBackColor = true;
            // 
            // dgtDatos
            // 
            this.dgtDatos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgtDatos.Location = new System.Drawing.Point(31, 26);
            this.dgtDatos.Name = "dgtDatos";
            this.dgtDatos.RowHeadersWidth = 51;
            this.dgtDatos.RowTemplate.Height = 24;
            this.dgtDatos.Size = new System.Drawing.Size(343, 188);
            this.dgtDatos.TabIndex = 0;
            this.dgtDatos.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgtDatos_CellDoubleClick);
            this.dgtDatos.SelectionChanged += new System.EventHandler(this.dgtDatos_SelectionChanged);
            // 
            // lstNombres
            // 
            this.lstNombres.FormattingEnabled = true;
            this.lstNombres.ItemHeight = 16;
            this.lstNombres.Location = new System.Drawing.Point(207, 220);
            this.lstNombres.Name = "lstNombres";
            this.lstNombres.Size = new System.Drawing.Size(167, 116);
            this.lstNombres.TabIndex = 1;
            this.lstNombres.SelectedIndexChanged += new System.EventHandler(this.lstNombres_SelectedIndexChanged);
            // 
            // txbBuscar
            // 
            this.txbBuscar.Location = new System.Drawing.Point(421, 103);
            this.txbBuscar.Name = "txbBuscar";
            this.txbBuscar.Size = new System.Drawing.Size(221, 22);
            this.txbBuscar.TabIndex = 3;
            // 
            // btnBuscar
            // 
            this.btnBuscar.Location = new System.Drawing.Point(491, 158);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(75, 23);
            this.btnBuscar.TabIndex = 4;
            this.btnBuscar.Text = "buscar";
            this.btnBuscar.UseVisualStyleBackColor = true;
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            // 
            // txbEmail
            // 
            this.txbEmail.Location = new System.Drawing.Point(62, 27);
            this.txbEmail.Name = "txbEmail";
            this.txbEmail.Size = new System.Drawing.Size(209, 22);
            this.txbEmail.TabIndex = 0;
            // 
            // txbAsunto
            // 
            this.txbAsunto.Location = new System.Drawing.Point(62, 64);
            this.txbAsunto.Name = "txbAsunto";
            this.txbAsunto.Size = new System.Drawing.Size(209, 22);
            this.txbAsunto.TabIndex = 1;
            // 
            // txbMensaje
            // 
            this.txbMensaje.Location = new System.Drawing.Point(62, 104);
            this.txbMensaje.Name = "txbMensaje";
            this.txbMensaje.Size = new System.Drawing.Size(209, 22);
            this.txbMensaje.TabIndex = 2;
            // 
            // btnAdjuntar
            // 
            this.btnAdjuntar.Location = new System.Drawing.Point(110, 154);
            this.btnAdjuntar.Name = "btnAdjuntar";
            this.btnAdjuntar.Size = new System.Drawing.Size(90, 50);
            this.btnAdjuntar.TabIndex = 3;
            this.btnAdjuntar.Text = "button1";
            this.btnAdjuntar.UseVisualStyleBackColor = true;
            this.btnAdjuntar.Click += new System.EventHandler(this.btnAdjuntar_Click);
            // 
            // btnEnviar
            // 
            this.btnEnviar.Location = new System.Drawing.Point(110, 210);
            this.btnEnviar.Name = "btnEnviar";
            this.btnEnviar.Size = new System.Drawing.Size(90, 52);
            this.btnEnviar.TabIndex = 4;
            this.btnEnviar.Text = "button2";
            this.btnEnviar.UseVisualStyleBackColor = true;
            this.btnEnviar.Click += new System.EventHandler(this.btnEnviar_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(306, 70);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(64, 16);
            this.label1.TabIndex = 5;
            this.label1.Text = "ASUNTO";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(306, 110);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(71, 16);
            this.label2.TabIndex = 6;
            this.label2.Text = "MENSAJE";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(232, 171);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(81, 16);
            this.label3.TabIndex = 7;
            this.label3.Text = "ADJUNTAR";
            // 
            // EMAIL
            // 
            this.EMAIL.AutoSize = true;
            this.EMAIL.Location = new System.Drawing.Point(306, 33);
            this.EMAIL.Name = "EMAIL";
            this.EMAIL.Size = new System.Drawing.Size(46, 16);
            this.EMAIL.TabIndex = 8;
            this.EMAIL.Text = "EMAIL";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(232, 228);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(57, 16);
            this.label4.TabIndex = 9;
            this.label4.Text = "ENVIAR";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(33, 22);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(66, 16);
            this.label5.TabIndex = 14;
            this.label5.Text = "NOMBRE";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(33, 60);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(45, 16);
            this.label6.TabIndex = 15;
            this.label6.Text = "EDAD";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(33, 98);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(55, 16);
            this.label7.TabIndex = 16;
            this.label7.Text = "NOTA 1";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(33, 139);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(55, 16);
            this.label8.TabIndex = 17;
            this.label8.Text = "NOTA 2";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(33, 189);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(55, 16);
            this.label9.TabIndex = 18;
            this.label9.Text = "NOTA 3";
            // 
            // pbEstado
            // 
            this.pbEstado.Image = global::gestor_del_parcial.Properties.Resources.Captura_de_pantalla_2025_08_26_1932381;
            this.pbEstado.Location = new System.Drawing.Point(31, 220);
            this.pbEstado.Name = "pbEstado";
            this.pbEstado.Size = new System.Drawing.Size(151, 115);
            this.pbEstado.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbEstado.TabIndex = 2;
            this.pbEstado.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.tabControl1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.tabControl1.ResumeLayout(false);
            this.tpRegistro.ResumeLayout(false);
            this.tpRegistro.PerformLayout();
            this.tpVisualizacion.ResumeLayout(false);
            this.tpVisualizacion.PerformLayout();
            this.tpEmail.ResumeLayout(false);
            this.tpEmail.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgtDatos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbEstado)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tpVisualizacion;
        private System.Windows.Forms.TabPage tpRegistro;
        private System.Windows.Forms.TabPage tpEmail;
        private System.Windows.Forms.ListBox lstLog;
        private System.Windows.Forms.Button btnGuardarCSV;
        private System.Windows.Forms.Button btnCargarCSV;
        private System.Windows.Forms.Button btnRegistar;
        private System.Windows.Forms.CheckBox chkArte;
        private System.Windows.Forms.CheckBox chkMusica;
        private System.Windows.Forms.CheckBox chkDeportes;
        private System.Windows.Forms.RadioButton rdoFemenino;
        private System.Windows.Forms.RadioButton rdoMasculino;
        private System.Windows.Forms.TextBox txbNota3;
        private System.Windows.Forms.TextBox txbNota2;
        private System.Windows.Forms.TextBox txbNota1;
        private System.Windows.Forms.TextBox txbEdad;
        private System.Windows.Forms.TextBox txbNombre;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.TextBox txbBuscar;
        private System.Windows.Forms.PictureBox pbEstado;
        private System.Windows.Forms.ListBox lstNombres;
        private System.Windows.Forms.DataGridView dgtDatos;
        private System.Windows.Forms.Button btnAdjuntar;
        private System.Windows.Forms.TextBox txbMensaje;
        private System.Windows.Forms.TextBox txbAsunto;
        private System.Windows.Forms.TextBox txbEmail;
        private System.Windows.Forms.Button btnEnviar;
        private System.Windows.Forms.Label EMAIL;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
    }
}


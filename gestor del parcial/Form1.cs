using GestorEstudiantes.Clases; 
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace GestorEstudiantes
{
    public partial class Form1 : Form
    {
        
        
        private string archivoAdjunto = "";
       
        private ArregloEstudiantes storage = new ArregloEstudiantes();

        public Form1()

        {
            InitializeComponent();
        }

        private void btnRegistar_Click(object sender, EventArgs e)
        {
            
            var nombre = txbNombre.Text.Trim();
            if (string.IsNullOrEmpty(nombre)) { MessageBox.Show("Ingrese un nombre"); return; }
            if (!int.TryParse(txbEdad.Text.Trim(), out int edad)) { MessageBox.Show("Edad inválida"); return; }

            var inv = System.Globalization.CultureInfo.InvariantCulture;
            if (!double.TryParse(txbNota1.Text.Trim().Replace(',', '.'), System.Globalization.NumberStyles.Any, inv, out double n1)) { MessageBox.Show("Nota1 inválida"); return; }
            if (!double.TryParse(txbNota2.Text.Trim().Replace(',', '.'), System.Globalization.NumberStyles.Any, inv, out double n2)) { MessageBox.Show("Nota2 inválida"); return; }
            if (!double.TryParse(txbNota3.Text.Trim().Replace(',', '.'), System.Globalization.NumberStyles.Any, inv, out double n3)) { MessageBox.Show("Nota3 inválida"); return; }

            
            string genero = "";
            if (rdoMasculino.Checked) genero = "Masculino";
            else if (rdoFemenino.Checked) genero = "Femenino";

            
            var acts = new List<string>();
            if (chkDeportes.Checked) acts.Add("Deportes");
            if (chkMusica.Checked) acts.Add("Música");
            if (chkArte.Checked) acts.Add("Arte");

            
            var est = new Estudiante
            {
                Nombre = nombre,
                Edad = edad,
                Nota1 = n1,
                Nota2 = n2,
                Nota3 = n3,
                Genero = genero,
                Actividades = string.Join(";", acts)
            };

            
            storage.Add(est);

            
            lstLog.Items.Insert(0, $"{DateTime.Now:HH:mm:ss} - Registrado: {est.Nombre} (Prom: {est.Promedio} - {est.Estado})");

            
            txbNombre.Clear();
            txbEdad.Clear();
            txbNota1.Clear();
            txbNota2.Clear();
            txbNota3.Clear();
            rdoMasculino.Checked = false;
            rdoFemenino.Checked = false;
            chkDeportes.Checked = false;
            chkMusica.Checked = false;
            chkArte.Checked = false;

            ActualizarGrid();
            ActualizarListaNombres();
      
        }

        private void ActualizarGrid()
        {
            var lista = storage.ToList()
                .Select(x => new { x.Nombre, x.Edad, x.Nota1, x.Nota2, x.Nota3, Promedio = x.Promedio, Estado = x.Estado })
                .ToList();

            dgtDatos.DataSource = null; 
            dgtDatos.DataSource = lista;
        }

        
        private void ActualizarListaNombres()
        {
            lstNombres.Items.Clear();
            foreach (var e in storage.ToList())
                lstNombres.Items.Add(e.Nombre);
        }

        
        private void MostrarDetallesPorNombre(string nombre)
        {
            var est = storage.ToList()
                .FirstOrDefault(x => x.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase));

            if (est == null) return;

            
            if (est.Promedio >= 3.0)
                pbEstado.Image = gestor_del_parcial.Properties.Resources.aprobado;
            else
                pbEstado.Image = gestor_del_parcial.Properties.Resources.reprobado;

            
            lstLog.Items.Insert(0, $"{DateTime.Now:HH:mm:ss} - Detalles de {est.Nombre}: Prom {est.Promedio}, {est.Estado}");
        }

        private void dgtDatos_SelectionChanged(object sender, EventArgs e)
        {
            if (dgtDatos.CurrentRow == null) return;
            string nombre = dgtDatos.CurrentRow.Cells["Nombre"].Value?.ToString();
            MostrarDetallesPorNombre(nombre);
        }

        private void lstNombres_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstNombres.SelectedItem == null) return;
            MostrarDetallesPorNombre(lstNombres.SelectedItem.ToString());
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            var q = txbBuscar.Text.Trim();
            if (string.IsNullOrEmpty(q))
            {
                MessageBox.Show("Ingrese un nombre para buscar");
                return;
            }

            var found = storage.ToList()
                .FirstOrDefault(x => x.Nombre.Equals(q, StringComparison.OrdinalIgnoreCase));

            if (found == null)
            {
                MessageBox.Show("Estudiante no encontrado");
                return;
            }

            
            foreach (DataGridViewRow row in dgtDatos.Rows)
            {
                if (row.Cells["Nombre"].Value?.ToString() == found.Nombre)
                {
                    row.Selected = true;
                    dgtDatos.FirstDisplayedScrollingRowIndex = row.Index;
                    break;
                }
            }

            lstLog.Items.Insert(0, $"{DateTime.Now:HH:mm:ss} - Encontrado: {found.Nombre}");
        }

        private void dgtDatos_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var nombre = dgtDatos.Rows[e.RowIndex].Cells["Nombre"].Value?.ToString();
            ConfirmarYEliminar(nombre);
        }

        
        private void lstNombres_DoubleClick(object sender, EventArgs e)
        {
            if (lstNombres.SelectedItem == null) return;
            ConfirmarYEliminar(lstNombres.SelectedItem.ToString());
        }

        
        private void ConfirmarYEliminar(string nombre)
        {
            if (MessageBox.Show($"¿Eliminar a {nombre}?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            var list = storage.ToList();
            int idx = list.FindIndex(x => x.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase));
            if (idx >= 0)
            {
                storage.RemoveAt(idx);
                ActualizarGrid();
                ActualizarListaNombres();
                lstLog.Items.Insert(0, $"{DateTime.Now:HH:mm:ss} - Eliminado: {nombre}");
            }
        }

        private void btnAdjuntar_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    archivoAdjunto = ofd.FileName;
                    label1.Text = "Adjunto: " + System.IO.Path.GetFileName(archivoAdjunto);
                }
            }
        }

        private void btnEnviar_Click(object sender, EventArgs e)
        {
            string destino = txbEmail.Text.Trim();
            string asunto = txbAsunto.Text.Trim();
            string cuerpo = txbMensaje.Text.Trim();

            
            if (!destino.EndsWith("@gmail.com", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Solo se permiten correos de Gmail", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                MailMessage mail = new MailMessage();
                mail.From = new MailAddress("tucorreo@gmail.com");
                mail.To.Add(destino);
                mail.Subject = asunto;
                mail.Body = cuerpo;

                if (!string.IsNullOrEmpty(archivoAdjunto))
                {
                    mail.Attachments.Add(new Attachment(archivoAdjunto));
                }

                SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
                smtp.Credentials = new NetworkCredential("tucorreo@gmail.com", "tu_contraseña_app");
                smtp.EnableSsl = true;

                smtp.Send(mail);

                MessageBox.Show("Correo enviado exitosamente");
                lstLog.Items.Insert(0, $"{DateTime.Now:HH:mm:ss} - Correo enviado a {destino}");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al enviar correo: " + ex.Message);
            }
        }
    }


}




        
    


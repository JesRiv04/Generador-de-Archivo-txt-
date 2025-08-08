using System;
using System.IO;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Examen2
{
    public partial class Form1: Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnCrear_Click(object sender, EventArgs e)
        {
            string rutaArchivo = Path.Combine(@"C:\Users\Public\Documents", txtNombre.Text + ".txt");
            string contenido = "Curriculum Vitae" + Environment.NewLine + txtNombre.Text + Environment.NewLine + "Datos Personales:" + Environment.NewLine + rtxtPersonales.Text + Environment.NewLine + "Datos Academicos:" + Environment.NewLine
                + rtxtAcademicos.Text + Environment.NewLine + "Conocimientos Generales:" + Environment.NewLine + rtxtGenerales.Text;
            if(!string.IsNullOrWhiteSpace(txtNombre.Text) &&
               !string.IsNullOrWhiteSpace(rtxtPersonales.Text) &&
               !string.IsNullOrWhiteSpace(rtxtAcademicos.Text) &&
               !string.IsNullOrWhiteSpace(rtxtGenerales.Text))
            {
                try
                {
                    File.WriteAllText(rutaArchivo, contenido);
                    MessageBox.Show("Archivo guardado correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al guardar el archivo: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Complete los campos faltantes", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                
            }
        }
    }
}

namespace Examen2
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
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblNombre = new System.Windows.Forms.Label();
            this.lblDatosPersonales = new System.Windows.Forms.Label();
            this.lblDatosAcademicos = new System.Windows.Forms.Label();
            this.lblConocimientosGenerales = new System.Windows.Forms.Label();
            this.btnCrear = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.rtxtPersonales = new System.Windows.Forms.RichTextBox();
            this.rtxtAcademicos = new System.Windows.Forms.RichTextBox();
            this.rtxtGenerales = new System.Windows.Forms.RichTextBox();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Times New Roman", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.Location = new System.Drawing.Point(404, 11);
            this.lblTitulo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(250, 39);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Curriculum Vitae";
            this.lblTitulo.Click += new System.EventHandler(this.label1_Click);
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNombre.Location = new System.Drawing.Point(47, 95);
            this.lblNombre.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(80, 22);
            this.lblNombre.TabIndex = 1;
            this.lblNombre.Text = "Nombre:";
            // 
            // lblDatosPersonales
            // 
            this.lblDatosPersonales.AutoSize = true;
            this.lblDatosPersonales.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDatosPersonales.Location = new System.Drawing.Point(47, 161);
            this.lblDatosPersonales.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDatosPersonales.Name = "lblDatosPersonales";
            this.lblDatosPersonales.Size = new System.Drawing.Size(153, 22);
            this.lblDatosPersonales.TabIndex = 2;
            this.lblDatosPersonales.Text = "Datos Personales:";
            // 
            // lblDatosAcademicos
            // 
            this.lblDatosAcademicos.AutoSize = true;
            this.lblDatosAcademicos.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDatosAcademicos.Location = new System.Drawing.Point(47, 281);
            this.lblDatosAcademicos.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDatosAcademicos.Name = "lblDatosAcademicos";
            this.lblDatosAcademicos.Size = new System.Drawing.Size(164, 22);
            this.lblDatosAcademicos.TabIndex = 3;
            this.lblDatosAcademicos.Text = "Datos Academicos:";
            // 
            // lblConocimientosGenerales
            // 
            this.lblConocimientosGenerales.AutoSize = true;
            this.lblConocimientosGenerales.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConocimientosGenerales.Location = new System.Drawing.Point(47, 391);
            this.lblConocimientosGenerales.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblConocimientosGenerales.Name = "lblConocimientosGenerales";
            this.lblConocimientosGenerales.Size = new System.Drawing.Size(219, 22);
            this.lblConocimientosGenerales.TabIndex = 4;
            this.lblConocimientosGenerales.Text = "Conocimientos Generales:";
            // 
            // btnCrear
            // 
            this.btnCrear.BackColor = System.Drawing.Color.Cyan;
            this.btnCrear.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCrear.Location = new System.Drawing.Point(745, 272);
            this.btnCrear.Margin = new System.Windows.Forms.Padding(4);
            this.btnCrear.Name = "btnCrear";
            this.btnCrear.Size = new System.Drawing.Size(195, 41);
            this.btnCrear.TabIndex = 5;
            this.btnCrear.Text = "Generar Archivo";
            this.btnCrear.UseVisualStyleBackColor = false;
            this.btnCrear.Click += new System.EventHandler(this.btnCrear_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Cyan;
            this.panel1.Controls.Add(this.lblTitulo);
            this.panel1.Location = new System.Drawing.Point(-1, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1067, 60);
            this.panel1.TabIndex = 6;
            // 
            // txtNombre
            // 
            this.txtNombre.Location = new System.Drawing.Point(52, 122);
            this.txtNombre.Margin = new System.Windows.Forms.Padding(4);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(287, 22);
            this.txtNombre.TabIndex = 7;
            // 
            // rtxtPersonales
            // 
            this.rtxtPersonales.Location = new System.Drawing.Point(52, 188);
            this.rtxtPersonales.Margin = new System.Windows.Forms.Padding(4);
            this.rtxtPersonales.Name = "rtxtPersonales";
            this.rtxtPersonales.Size = new System.Drawing.Size(287, 72);
            this.rtxtPersonales.TabIndex = 11;
            this.rtxtPersonales.Text = "";
            // 
            // rtxtAcademicos
            // 
            this.rtxtAcademicos.Location = new System.Drawing.Point(52, 308);
            this.rtxtAcademicos.Margin = new System.Windows.Forms.Padding(4);
            this.rtxtAcademicos.Name = "rtxtAcademicos";
            this.rtxtAcademicos.Size = new System.Drawing.Size(287, 72);
            this.rtxtAcademicos.TabIndex = 12;
            this.rtxtAcademicos.Text = "";
            // 
            // rtxtGenerales
            // 
            this.rtxtGenerales.Location = new System.Drawing.Point(52, 418);
            this.rtxtGenerales.Margin = new System.Windows.Forms.Padding(4);
            this.rtxtGenerales.Name = "rtxtGenerales";
            this.rtxtGenerales.Size = new System.Drawing.Size(287, 72);
            this.rtxtGenerales.TabIndex = 13;
            this.rtxtGenerales.Text = "";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1067, 554);
            this.Controls.Add(this.rtxtGenerales);
            this.Controls.Add(this.rtxtAcademicos);
            this.Controls.Add(this.rtxtPersonales);
            this.Controls.Add(this.txtNombre);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnCrear);
            this.Controls.Add(this.lblConocimientosGenerales);
            this.Controls.Add(this.lblDatosAcademicos);
            this.Controls.Add(this.lblDatosPersonales);
            this.Controls.Add(this.lblNombre);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Form1";
            this.Text = "Form1";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Label lblDatosPersonales;
        private System.Windows.Forms.Label lblDatosAcademicos;
        private System.Windows.Forms.Label lblConocimientosGenerales;
        private System.Windows.Forms.Button btnCrear;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.RichTextBox rtxtPersonales;
        private System.Windows.Forms.RichTextBox rtxtAcademicos;
        private System.Windows.Forms.RichTextBox rtxtGenerales;
    }
}


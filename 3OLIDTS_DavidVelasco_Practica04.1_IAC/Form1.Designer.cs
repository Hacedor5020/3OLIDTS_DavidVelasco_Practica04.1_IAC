namespace _3OLIDTS_DavidVelasco_actividad04
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label LNombre;
        private System.Windows.Forms.Label LApellidos;
        private System.Windows.Forms.Label LTelefono;
        private System.Windows.Forms.Label LEdad;
        private System.Windows.Forms.Label LEstatura;
        private System.Windows.Forms.Label LGenero;
        private System.Windows.Forms.TextBox tbnombre;
        private System.Windows.Forms.TextBox tbapellidos;
        private System.Windows.Forms.TextBox tbtelefono;
        private System.Windows.Forms.TextBox tbedad;
        private System.Windows.Forms.TextBox tbestatura;
        private System.Windows.Forms.RadioButton rbmasculino;
        private System.Windows.Forms.RadioButton rbfemenino;
        private System.Windows.Forms.Button btguardar;
        private System.Windows.Forms.Button btlimpiar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.LNombre = new System.Windows.Forms.Label();
            this.LApellidos = new System.Windows.Forms.Label();
            this.LTelefono = new System.Windows.Forms.Label();
            this.LEdad = new System.Windows.Forms.Label();
            this.LEstatura = new System.Windows.Forms.Label();
            this.LGenero = new System.Windows.Forms.Label();

            this.tbnombre = new System.Windows.Forms.TextBox();
            this.tbapellidos = new System.Windows.Forms.TextBox();
            this.tbtelefono = new System.Windows.Forms.TextBox();
            this.tbedad = new System.Windows.Forms.TextBox();
            this.tbestatura = new System.Windows.Forms.TextBox();

            this.rbmasculino = new System.Windows.Forms.RadioButton();
            this.rbfemenino = new System.Windows.Forms.RadioButton();

            this.btguardar = new System.Windows.Forms.Button();
            this.btlimpiar = new System.Windows.Forms.Button();

            this.SuspendLayout();

            // 
            // Form
            // 
            this.ClientSize = new System.Drawing.Size(400, 500);
            this.BackColor = System.Drawing.Color.FromArgb(160, 160, 160); // Gris oscuro
            this.Text = "Formulario Elegante";

            // 
            // Labels
            // 
            this.LNombre.Text = "Nombre:";
            this.LNombre.ForeColor = System.Drawing.Color.White;
            this.LNombre.Location = new System.Drawing.Point(30, 30);
            this.LNombre.AutoSize = true;

            this.LApellidos.Text = "Apellidos:";
            this.LApellidos.ForeColor = System.Drawing.Color.White;
            this.LApellidos.Location = new System.Drawing.Point(30, 80);
            this.LApellidos.AutoSize = true;

            this.LTelefono.Text = "Teléfono:";
            this.LTelefono.ForeColor = System.Drawing.Color.White;
            this.LTelefono.Location = new System.Drawing.Point(30, 130);
            this.LTelefono.AutoSize = true;

            this.LEdad.Text = "Edad:";
            this.LEdad.ForeColor = System.Drawing.Color.White;
            this.LEdad.Location = new System.Drawing.Point(30, 180);
            this.LEdad.AutoSize = true;

            this.LEstatura.Text = "Estatura:";
            this.LEstatura.ForeColor = System.Drawing.Color.White;
            this.LEstatura.Location = new System.Drawing.Point(30, 230);
            this.LEstatura.AutoSize = true;

            this.LGenero.Text = "Género:";
            this.LGenero.ForeColor = System.Drawing.Color.White;
            this.LGenero.Location = new System.Drawing.Point(30, 280);
            this.LGenero.AutoSize = true;

            // 
            // TextBoxes
            // 
            this.tbnombre.Location = new System.Drawing.Point(150, 30);
            this.tbnombre.Size = new System.Drawing.Size(200, 22);

            this.tbapellidos.Location = new System.Drawing.Point(150, 80);
            this.tbapellidos.Size = new System.Drawing.Size(200, 22);

            this.tbtelefono.Location = new System.Drawing.Point(150, 130);
            this.tbtelefono.Size = new System.Drawing.Size(200, 22);

            this.tbedad.Location = new System.Drawing.Point(150, 180);
            this.tbedad.Size = new System.Drawing.Size(200, 22);

            this.tbestatura.Location = new System.Drawing.Point(150, 230);
            this.tbestatura.Size = new System.Drawing.Size(200, 22);

            // 
            // RadioButtons
            // 
            this.rbmasculino.Text = "Masculino";
            this.rbmasculino.ForeColor = System.Drawing.Color.White;
            this.rbmasculino.Location = new System.Drawing.Point(150, 280);
            this.rbmasculino.AutoSize = true;

            this.rbfemenino.Text = "Femenino";
            this.rbfemenino.ForeColor = System.Drawing.Color.White;
            this.rbfemenino.Location = new System.Drawing.Point(250, 280);
            this.rbfemenino.AutoSize = true;

            // 
            // Buttons
            // 
            this.btguardar.Text = "Guardar";
            this.btguardar.BackColor = System.Drawing.Color.FromArgb(0, 229, 229);
            this.btguardar.ForeColor = System.Drawing.Color.White;
            this.btguardar.Location = new System.Drawing.Point(80, 350);
            this.btguardar.Size = new System.Drawing.Size(100, 35);

            this.btlimpiar.Text = "Limpiar";
            this.btlimpiar.BackColor = System.Drawing.Color.White;
            this.btlimpiar.ForeColor = System.Drawing.Color.Black;
            this.btlimpiar.Location = new System.Drawing.Point(220, 350);
            this.btlimpiar.Size = new System.Drawing.Size(100, 35);

            // 
            // Agregar controles al Form
            // 
            this.Controls.Add(this.LNombre);
            this.Controls.Add(this.LApellidos);
            this.Controls.Add(this.LTelefono);
            this.Controls.Add(this.LEdad);
            this.Controls.Add(this.LEstatura);
            this.Controls.Add(this.LGenero);

            this.Controls.Add(this.tbnombre);
            this.Controls.Add(this.tbapellidos);
            this.Controls.Add(this.tbtelefono);
            this.Controls.Add(this.tbedad);
            this.Controls.Add(this.tbestatura);

            this.Controls.Add(this.rbmasculino);
            this.Controls.Add(this.rbfemenino);

            this.Controls.Add(this.btguardar);
            this.Controls.Add(this.btlimpiar);

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}

namespace RegistroEstudiantesEManosalvas
{
    partial class frmRegistroEstudiantes
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtCedula = new TextBox();
            lblCedula = new Label();
            lblNombres = new Label();
            txtNombres = new TextBox();
            lblApellidos = new Label();
            txtApellidos = new TextBox();
            dtpFechaNacimiento = new DateTimePicker();
            lblFechaNacimiento = new Label();
            lblCarrera = new Label();
            cmbCarrera = new ComboBox();
            cmbJornada = new ComboBox();
            lblJornada = new Label();
            btnGrabar = new Button();
            btnLimpiar = new Button();
            btnSalir = new Button();
            SuspendLayout();
            // 
            // txtCedula
            // 
            txtCedula.BackColor = SystemColors.ActiveCaption;
            txtCedula.ForeColor = SystemColors.Window;
            txtCedula.Location = new Point(179, 9);
            txtCedula.Margin = new Padding(3, 2, 3, 2);
            txtCedula.Name = "txtCedula";
            txtCedula.Size = new Size(110, 23);
            txtCedula.TabIndex = 0;
            txtCedula.TextChanged += txtCedula_TextChanged;
            // 
            // lblCedula
            // 
            lblCedula.AutoSize = true;
            lblCedula.Location = new Point(126, 9);
            lblCedula.Name = "lblCedula";
            lblCedula.Size = new Size(44, 15);
            lblCedula.TabIndex = 3;
            lblCedula.Text = "Cédula";
            lblCedula.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblNombres
            // 
            lblNombres.AutoSize = true;
            lblNombres.Location = new Point(113, 34);
            lblNombres.Name = "lblNombres";
            lblNombres.Size = new Size(56, 15);
            lblNombres.TabIndex = 5;
            lblNombres.Text = "Nombres";
            lblNombres.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtNombres
            // 
            txtNombres.BackColor = SystemColors.ActiveCaption;
            txtNombres.ForeColor = SystemColors.Window;
            txtNombres.Location = new Point(179, 34);
            txtNombres.Margin = new Padding(3, 2, 3, 2);
            txtNombres.Name = "txtNombres";
            txtNombres.Size = new Size(210, 23);
            txtNombres.TabIndex = 4;
            // 
            // lblApellidos
            // 
            lblApellidos.AutoSize = true;
            lblApellidos.Location = new Point(111, 58);
            lblApellidos.Name = "lblApellidos";
            lblApellidos.Size = new Size(56, 15);
            lblApellidos.TabIndex = 7;
            lblApellidos.Text = "Apellidos";
            lblApellidos.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtApellidos
            // 
            txtApellidos.BackColor = SystemColors.ActiveCaption;
            txtApellidos.ForeColor = SystemColors.Window;
            txtApellidos.Location = new Point(179, 58);
            txtApellidos.Margin = new Padding(3, 2, 3, 2);
            txtApellidos.Name = "txtApellidos";
            txtApellidos.Size = new Size(210, 23);
            txtApellidos.TabIndex = 6;
            // 
            // dtpFechaNacimiento
            // 
            dtpFechaNacimiento.Location = new Point(179, 83);
            dtpFechaNacimiento.Margin = new Padding(3, 2, 3, 2);
            dtpFechaNacimiento.Name = "dtpFechaNacimiento";
            dtpFechaNacimiento.Size = new Size(253, 23);
            dtpFechaNacimiento.TabIndex = 8;
            // 
            // lblFechaNacimiento
            // 
            lblFechaNacimiento.AutoSize = true;
            lblFechaNacimiento.Location = new Point(62, 84);
            lblFechaNacimiento.Name = "lblFechaNacimiento";
            lblFechaNacimiento.Size = new Size(103, 15);
            lblFechaNacimiento.TabIndex = 9;
            lblFechaNacimiento.Text = "Fecha Nacimiento";
            lblFechaNacimiento.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblCarrera
            // 
            lblCarrera.AutoSize = true;
            lblCarrera.Location = new Point(124, 109);
            lblCarrera.Name = "lblCarrera";
            lblCarrera.Size = new Size(45, 15);
            lblCarrera.TabIndex = 11;
            lblCarrera.Text = "Carrera";
            lblCarrera.TextAlign = ContentAlignment.MiddleRight;
            // 
            // cmbCarrera
            // 
            cmbCarrera.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCarrera.FormattingEnabled = true;
            cmbCarrera.Items.AddRange(new object[] { "Tecnología Superior en Acción Pastoral", "Tecnología Superior en Asitencia Pedagógica", "Tecnología Superior en Administración", "Tecnología Superior en Desarollo de Software" });
            cmbCarrera.Location = new Point(179, 108);
            cmbCarrera.Margin = new Padding(3, 2, 3, 2);
            cmbCarrera.Name = "cmbCarrera";
            cmbCarrera.Size = new Size(302, 23);
            cmbCarrera.TabIndex = 12;
            // 
            // cmbJornada
            // 
            cmbJornada.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbJornada.FormattingEnabled = true;
            cmbJornada.Items.AddRange(new object[] { "Vespertina", "Nocturna" });
            cmbJornada.Location = new Point(179, 134);
            cmbJornada.Margin = new Padding(3, 2, 3, 2);
            cmbJornada.Name = "cmbJornada";
            cmbJornada.Size = new Size(302, 23);
            cmbJornada.TabIndex = 14;
            // 
            // lblJornada
            // 
            lblJornada.AutoSize = true;
            lblJornada.Location = new Point(124, 134);
            lblJornada.Name = "lblJornada";
            lblJornada.Size = new Size(48, 15);
            lblJornada.TabIndex = 13;
            lblJornada.Text = "Jornada";
            lblJornada.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnGrabar
            // 
            btnGrabar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnGrabar.ForeColor = Color.FromArgb(0, 192, 0);
            btnGrabar.Location = new Point(141, 175);
            btnGrabar.Margin = new Padding(3, 2, 3, 2);
            btnGrabar.Name = "btnGrabar";
            btnGrabar.Size = new Size(82, 22);
            btnGrabar.TabIndex = 15;
            btnGrabar.Text = "Grabar";
            btnGrabar.UseVisualStyleBackColor = true;
            btnGrabar.Click += btnGrabar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLimpiar.ForeColor = Color.Yellow;
            btnLimpiar.Location = new Point(228, 175);
            btnLimpiar.Margin = new Padding(3, 2, 3, 2);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(82, 22);
            btnLimpiar.TabIndex = 16;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnSalir
            // 
            btnSalir.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSalir.ForeColor = Color.Red;
            btnSalir.Location = new Point(316, 175);
            btnSalir.Margin = new Padding(3, 2, 3, 2);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(82, 22);
            btnSalir.TabIndex = 17;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // frmRegistroEstudiantes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(521, 232);
            Controls.Add(btnSalir);
            Controls.Add(btnLimpiar);
            Controls.Add(btnGrabar);
            Controls.Add(cmbJornada);
            Controls.Add(lblJornada);
            Controls.Add(cmbCarrera);
            Controls.Add(lblCarrera);
            Controls.Add(lblFechaNacimiento);
            Controls.Add(dtpFechaNacimiento);
            Controls.Add(lblApellidos);
            Controls.Add(txtApellidos);
            Controls.Add(lblNombres);
            Controls.Add(txtNombres);
            Controls.Add(lblCedula);
            Controls.Add(txtCedula);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 2, 3, 2);
            Name = "frmRegistroEstudiantes";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Registro Estudiantes";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtCedula;
        private Label lblCedula;
        private Label lblNombres;
        private TextBox txtNombres;
        private Label lblApellidos;
        private TextBox txtApellidos;
        private DateTimePicker dtpFechaNacimiento;
        private Label lblFechaNacimiento;
        private Label lblCarrera;
        private ComboBox cmbCarrera;
        private ComboBox cmbJornada;
        private Label lblJornada;
        private Button btnGrabar;
        private Button btnLimpiar;
        private Button btnSalir;
    }
}

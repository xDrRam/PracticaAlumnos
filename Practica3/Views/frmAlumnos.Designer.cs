namespace WinMySQL.Views
{
    partial class frmAlumnos
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            splitContainer1 = new SplitContainer();
            btnEliminar = new Button();
            btnModificar = new Button();
            btnAgregar = new Button();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            txtApMaterno = new TextBox();
            txtApPaterno = new TextBox();
            txtNombre = new TextBox();
            txtNoControl = new TextBox();
            btnImportar = new Button();
            txtAlumno = new TextBox();
            label1 = new Label();
            dgvAlumnos = new DataGridView();
            ofdExcel = new OpenFileDialog();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAlumnos).BeginInit();
            SuspendLayout();
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Margin = new Padding(2);
            splitContainer1.Name = "splitContainer1";
            splitContainer1.Orientation = Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(btnEliminar);
            splitContainer1.Panel1.Controls.Add(btnModificar);
            splitContainer1.Panel1.Controls.Add(btnAgregar);
            splitContainer1.Panel1.Controls.Add(label5);
            splitContainer1.Panel1.Controls.Add(label4);
            splitContainer1.Panel1.Controls.Add(label3);
            splitContainer1.Panel1.Controls.Add(label2);
            splitContainer1.Panel1.Controls.Add(txtApMaterno);
            splitContainer1.Panel1.Controls.Add(txtApPaterno);
            splitContainer1.Panel1.Controls.Add(txtNombre);
            splitContainer1.Panel1.Controls.Add(txtNoControl);
            splitContainer1.Panel1.Controls.Add(btnImportar);
            splitContainer1.Panel1.Controls.Add(txtAlumno);
            splitContainer1.Panel1.Controls.Add(label1);
            splitContainer1.Panel1.Paint += splitContainer1_Panel1_Paint;
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(dgvAlumnos);
            splitContainer1.Size = new Size(913, 383);
            splitContainer1.SplitterDistance = 88;
            splitContainer1.SplitterWidth = 2;
            splitContainer1.TabIndex = 0;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(268, 57);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(75, 23);
            btnEliminar.TabIndex = 13;
            btnEliminar.Text = "ELIMINAR";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click_1;
            // 
            // btnModificar
            // 
            btnModificar.Location = new Point(181, 57);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(81, 23);
            btnModificar.TabIndex = 12;
            btnModificar.Text = "MODIFICAR";
            btnModificar.UseVisualStyleBackColor = true;
            btnModificar.Click += btnModificar_Click_1;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(100, 56);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(75, 23);
            btnAgregar.TabIndex = 11;
            btnAgregar.Text = "ALTA";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click_1;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(405, 18);
            label5.Name = "label5";
            label5.Size = new Size(59, 15);
            label5.TabIndex = 10;
            label5.Text = "NOMBRE:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(666, 52);
            label4.Name = "label4";
            label4.Size = new Size(96, 15);
            label4.TabIndex = 9;
            label4.Text = "Apeido Materno:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(657, 18);
            label3.Name = "label3";
            label3.Size = new Size(96, 15);
            label3.TabIndex = 8;
            label3.Text = "NUM CONTROL:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(369, 54);
            label2.Name = "label2";
            label2.Size = new Size(95, 15);
            label2.TabIndex = 7;
            label2.Text = "Apeido Paterno: ";
            // 
            // txtApMaterno
            // 
            txtApMaterno.Location = new Point(772, 46);
            txtApMaterno.Name = "txtApMaterno";
            txtApMaterno.Size = new Size(115, 23);
            txtApMaterno.TabIndex = 6;
            // 
            // txtApPaterno
            // 
            txtApPaterno.Location = new Point(480, 49);
            txtApPaterno.Name = "txtApPaterno";
            txtApPaterno.Size = new Size(115, 23);
            txtApPaterno.TabIndex = 5;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(480, 15);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(115, 23);
            txtNombre.TabIndex = 4;
            // 
            // txtNoControl
            // 
            txtNoControl.Location = new Point(772, 17);
            txtNoControl.Name = "txtNoControl";
            txtNoControl.Size = new Size(115, 23);
            txtNoControl.TabIndex = 3;
            // 
            // btnImportar
            // 
            btnImportar.Location = new Point(17, 59);
            btnImportar.Margin = new Padding(2);
            btnImportar.Name = "btnImportar";
            btnImportar.Size = new Size(78, 20);
            btnImportar.TabIndex = 2;
            btnImportar.Text = "Importar";
            btnImportar.UseVisualStyleBackColor = true;
            btnImportar.Click += btnImportar_Click;
            // 
            // txtAlumno
            // 
            txtAlumno.Location = new Point(17, 28);
            txtAlumno.Margin = new Padding(2);
            txtAlumno.Name = "txtAlumno";
            txtAlumno.Size = new Size(295, 23);
            txtAlumno.TabIndex = 1;
            txtAlumno.TextChanged += txtAlumno_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(17, 11);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(50, 15);
            label1.TabIndex = 0;
            label1.Text = "Alumno";
            // 
            // dgvAlumnos
            // 
            dgvAlumnos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAlumnos.Dock = DockStyle.Fill;
            dgvAlumnos.Location = new Point(0, 0);
            dgvAlumnos.Margin = new Padding(2);
            dgvAlumnos.Name = "dgvAlumnos";
            dgvAlumnos.RowHeadersWidth = 62;
            dgvAlumnos.Size = new Size(913, 293);
            dgvAlumnos.TabIndex = 0;
            // 
            // frmAlumnos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(913, 383);
            Controls.Add(splitContainer1);
            Margin = new Padding(2);
            Name = "frmAlumnos";
            Text = "Alumnos";
            Load += frmAlumnos_Load;
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel1.PerformLayout();
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvAlumnos).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer splitContainer1;
        private Button btnImportar;
        private TextBox txtAlumno;
        private Label label1;
        private OpenFileDialog ofdExcel;
        private DataGridView dgvAlumnos;
        private TextBox txtApMaterno;
        private TextBox txtApPaterno;
        private TextBox txtNombre;
        private TextBox txtNoControl;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Button btnEliminar;
        private Button btnModificar;
        private Button btnAgregar;
    }
}
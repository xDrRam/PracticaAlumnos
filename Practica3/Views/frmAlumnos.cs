using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO; 
using System.Text;
using System.Windows.Forms;
using WinMySQL.Clases;

namespace WinMySQL.Views
{
    public partial class frmAlumnos : Form
    {
        Datos datos = new Datos();

        public frmAlumnos()
        {
            InitializeComponent();
        }
        private void btnImportar_Click(object sender, EventArgs e)
        {
            String path;
            DialogResult dr = ofdExcel.ShowDialog();
            if (dr == DialogResult.OK)
            {
                path = ofdExcel.FileName;
                ExcelPackage.License.SetNonCommercialPersonal("Luis Mota"); //Libreria funcion no Comercial
                using (var package = new ExcelPackage(new FileInfo(path)))
                {
                    ExcelWorksheet worksheet = package.Workbook.Worksheets[0];
                    int rowCount = worksheet.Dimension.Rows;
                    int colCount = worksheet.Dimension.Columns;
                    DataTable dt = new DataTable();
                    for (int col = 1; col <= colCount; col++)
                    {
                        dt.Columns.Add(worksheet.Cells[1, col].Value.ToString());
                    }
                    for (int row = 2; row <= rowCount; row++)
                    {
                        DataRow drNew = dt.NewRow();
                        for (int col = 1; col <= colCount; col++)
                        {
                            drNew[col - 1] = worksheet.Cells[row, col].Value.ToString();
                        }
                        dt.Rows.Add(drNew);
                        String comando = $"Insert Into Alumnos(nocontrol,nombre," +
                            $"paterno,materno) Values('{drNew.ItemArray[0]}','" +
                            $"{drNew.ItemArray[1]}','{drNew.ItemArray[2]}','" +
                            $"{drNew.ItemArray[3]}')";
                        datos.ejecutarComando(comando);
                    }
                }
                Busqueda();
            }
        }

        private void frmAlumnos_Load(object sender, EventArgs e)
        {
            Busqueda();
        }

        private void txtAlumno_TextChanged(object sender, EventArgs e)
        {
            Busqueda();
        }

        private void Busqueda()
        {
            DataSet ds = datos.ejecutar($"Select nocontrol,nombre,paterno,materno From Alumnos" +
                $" Where nombre like '{txtAlumno.Text}%'");
            if (ds != null)
            {
                dgvAlumnos.DataSource = ds.Tables[0];
            }
        }
        private void Limpiar()
        {
            txtNoControl.Clear();
            txtNombre.Clear();
            txtApPaterno.Clear();
            txtApMaterno.Clear();
            txtNoControl.Focus();
        }

        // Llenamos los TextBoxes automáticamente al hacer clic en un alumno de la tabla
        private void dgvAlumnos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvAlumnos.Rows[e.RowIndex];
                txtNoControl.Text = fila.Cells["nocontrol"].Value.ToString();
                txtNombre.Text = fila.Cells["nombre"].Value.ToString();
                txtApPaterno.Text = fila.Cells["paterno"].Value.ToString();
                txtApMaterno.Text = fila.Cells["materno"].Value.ToString();
            }
        }

        private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e)
        {

        }
        //ALTA
        private void btnAgregar_Click_1(object sender, EventArgs e)
        {
            string query = $"INSERT INTO Alumnos (nocontrol, nombre, paterno, materno) " +
                          $"VALUES ('{txtNoControl.Text}', '{txtNombre.Text}', '{txtApPaterno.Text}', '{txtApMaterno.Text}')";

            if (datos.ejecutarComando(query))
            {
                MessageBox.Show("Alumno registrado correctamente.");
                Busqueda(); // Volvemos a cargar la tabla
                Limpiar();
            }
            else
            {
                MessageBox.Show("Error al registrar. Verifica que el No. Control no esté repetido.");
            }
        }
        //MODIFICAR
        private void btnModificar_Click_1(object sender, EventArgs e)
        {
            string query = $"UPDATE Alumnos SET nombre='{txtNombre.Text}', " +
                                       $"paterno='{txtApPaterno.Text}', materno='{txtApMaterno.Text}' " +
                                       $"WHERE nocontrol='{txtNoControl.Text}'";

            if (datos.ejecutarComando(query))
            {
                MessageBox.Show("Datos del alumno actualizados.");
                Busqueda();
                Limpiar();
            }
        }
        //BAJA
        private void btnEliminar_Click_1(object sender, EventArgs e)
        {
            DialogResult dialogResult = MessageBox.Show("¿Seguro que deseas eliminar este alumno?", "Confirmar", MessageBoxButtons.YesNo);
            if (dialogResult == DialogResult.Yes)
            {
                string query = $"DELETE FROM Alumnos WHERE nocontrol='{txtNoControl.Text}'";

                if (datos.ejecutarComando(query))
                {
                    MessageBox.Show("Alumno eliminado.");
                    Busqueda();
                    Limpiar();
                }
            }
        }
    }
}
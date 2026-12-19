using System.Diagnostics.CodeAnalysis;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace SPE01
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            txtEditor.Enabled = false;
            txtEditor.Visible = false;
            tsHerramientas.Visible = false;

            tspbGuardado.Value = 0;
            tsslEstadoEdicion.Text = "Sin cambios";
            tsslEstadoEdicion.ForeColor = Color.DarkGreen;
            tsslCursor.Text = "Pos: 0";
            tsslHoraSistema.Text = DateTime.Now.ToString("HH:mm:ss");
        }

        private void tsmCerrar_Click(object sender, EventArgs e)
        {
            if (txtEditor.Visible)
            {
                DialogResult respuesta = MessageBox.Show
                    (
                      "¿Desea gurdar los cambios antes de cerrar?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question
                    );
                if (respuesta == DialogResult.Yes)
                {
                    MessageBox.Show("Archivo guradado correctamente", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }

            txtEditor.Clear();
            txtEditor.Enabled = false;
            txtEditor.Visible = false;
            tsHerramientas.Visible = false;
        }

        private void tsmEdicion_Click(object sender, EventArgs e)
        {
            tsHerramientas.Visible = true;
            tsbCerrar.Visible = false;
            tsbGuardar.Visible = false;

        }

        private void tsbCrear_Click(object sender, EventArgs e)
        {
            txtEditor.Clear();
            txtEditor.Visible = true;
            txtEditor.Enabled = true;
        }

        private void tsbFuente_Click(object sender, EventArgs e)
        {
            txtEditor.ForeColor = Color.Red;
        }

        private void ssEstado_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void tsbLimpiar_Click(object sender, EventArgs e)
        {
            txtEditor.Clear();
            tspbGuardado.Value = 0;
            tsslEstadoEdicion.Text = "Sin cambios";
            tsslEstadoEdicion.ForeColor = Color.DarkGreen;
            tsslCursor.Text = "Pos: 0";
            tsslHoraSistema.Text = DateTime.Now.ToString("HH:mm:ss");
            txtEditor.ForeColor = Color.Black;
        }

        private void tsmOpciones_Click(object sender, EventArgs e)
        {
            tsbCrear.Visible = false;
            tsbFuente.Visible = false;
            tsbLimpiar.Visible = false;
            tsbGuardar.Visible = true;
            tsbCerrar.Visible = true;
        }

        private void txtEditor_TextChanged(object sender, EventArgs e)
        {
            tspbGuardado.Value = 0;
            tsslCursor.Text = $"Pos: {txtEditor.SelectionStart}";
            tsslHoraSistema.Text = DateTime.Now.ToString("HH:mm:ss");

            if (txtEditor.Text.Length == 0)
            {
                tsslEstadoEdicion.Text = "Sin cambios";
                tsslEstadoEdicion.ForeColor = Color.DarkGreen;
            }
            else
            {
                tsslEstadoEdicion.Text = "Editando...";
                tsslEstadoEdicion.ForeColor = Color.DarkOrange;
            }
        }

        private void tsbGuardar_Click(object sender, EventArgs e)
        {
            tsslHoraSistema.Text = DateTime.Now.ToString("HH:mm:ss");

            if (string.IsNullOrWhiteSpace(txtEditor.Text))
            {
                tsslEstadoEdicion.Text = "Escribe algo primero";
                tsslEstadoEdicion.ForeColor = Color.DarkRed;
                return;
            }

            tspbGuardado.Value = 0;
            while (tspbGuardado.Value < tspbGuardado.Maximum)
            {
                tspbGuardado.Value = Math.Min(tspbGuardado.Maximum, tspbGuardado.Value + 10);
                Application.DoEvents();
                System.Threading.Thread.Sleep(25);
            }

            tsslEstadoEdicion.Text = "Guardado (100%)";
            tsslEstadoEdicion.ForeColor = Color.DarkGreen;
        }
    }
}

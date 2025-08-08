using DentalScheduler.Data;
using DentalScheduler.Entities;
using DentalScheduler.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;


namespace DentalScheduler
{
    public partial class MainForm : Form
    {
        private readonly User _usuario;

        public MainForm(User usuario)
        {
            InitializeComponent();
            _usuario = usuario ?? throw new ArgumentNullException(nameof(usuario));

            lblBienvenida1.Text = $"Bienvenido: {_usuario.Username}";

            btnMostrar.Click += (s, e) => AbrirEnPanel<ShowAppointments>();
            btnAgendar.Click += (s, e) => AbrirEnPanel<FormAgendar>();
            btnActualizar.Click += (s, e) => AbrirEnPanel<UpdateAppointment>();
            btnEliminar.Click += (s, e) => AbrirEnPanel<DeleteAppointment>();
            btnExportar.Click += btnExportar_Click;
            btnSalir.Click += (s, e) =>
            {
                var r = MessageBox.Show("¿Cerrar sesión?", "Confirmación",
                                        MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (r != DialogResult.Yes) return;

                
                var login = Application.OpenForms.OfType<LoginForm>().FirstOrDefault();
                if (login != null)
                {
                    var userTxt = login.Controls.Find("txtUser", true).FirstOrDefault() as TextBox;
                    var passTxt = login.Controls.Find("txtPass", true).FirstOrDefault() as TextBox;
                    if (userTxt != null) userTxt.Clear();
                    if (passTxt != null) passTxt.Clear();
                    if (userTxt != null) userTxt.Focus();
                }

                this.Close(); 
            };

        }

        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);

        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HTCAPTION = 0x2;

        private void BarraTitulo_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(this.Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0);
            }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }
        private void AbrirEnPanel<T>() where T : Form, new()
        {
            var existente = panelContenedor.Controls
                            .OfType<T>()
                            .FirstOrDefault(f => !f.IsDisposed);

            if (existente != null)
            {
                existente.BringToFront();
                return;
            }

            var frm = new T
            {
                TopLevel = false,
                FormBorderStyle = FormBorderStyle.None,
                Dock = DockStyle.Fill
            };

            frm.FormClosed += (s, e) => panelContenedor.Controls.Remove(frm);

            panelContenedor.Controls.Add(frm);
            frm.Show();
            frm.BringToFront();
        }
        private void btnExportar_Click(object sender, EventArgs e)
        {
            using (var sfd = new SaveFileDialog
            {
                Filter = "CSV (*.csv)|*.csv",
                FileName = "Citas.csv"
            })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    if (CsvExporter.Export(sfd.FileName, out string err))
                        MessageBox.Show("Archivo exportado correctamente.",
                                        "Exportar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    else
                        MessageBox.Show(err, "Error al exportar",
                                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnslide_Click(object sender, EventArgs e)
        {
            if (MenuVerticar.Width==250 )
            {
                MenuVerticar.Width = 68;
            }
            else
                MenuVerticar.Width = 250;
        }
    }
}


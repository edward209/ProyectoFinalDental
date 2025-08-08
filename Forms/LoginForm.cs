using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DentalScheduler.Entities;
using System.Runtime.InteropServices;
namespace DentalScheduler.Forms
{
    public partial class LoginForm : Form
    {
        
        private readonly Dictionary<string, User> _usuarios =
            new Dictionary<string, User>(StringComparer.OrdinalIgnoreCase)
        {
            { "admin",     new User { Username="admin",     Password="admin123",  Rol=Rol.Admin      } },
            { "recepcion", new User { Username="recepcion", Password="recep123", Rol=Rol.Recepcion  } }
        };

        public LoginForm()
        {
            InitializeComponent();

            AcceptButton = btnLogin;           
            btnLogin.Click += btnLogin_Click;
            btnSalir.Click += (s, e) => Application.Exit();
        }

        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);

        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HTCAPTION = 0x2;

        private void panelTitulo_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(this.Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0);
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string u = txtUser.Text.Trim();
            string p = txtPass.Text;

            if (_usuarios.TryGetValue(u, out User user) &&
                user.Password == p)
            {
                
                Hide();                                    
                var main = new MainForm(user);             
                main.FormClosed += (s, e2) => Show();      
                main.Show();
            }
            else
            {
                MessageBox.Show("Usuario o contraseña incorrectos.",
                                "Login",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                txtPass.Clear();
                txtPass.Focus();
            }
        }
    }
}


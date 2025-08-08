using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DentalScheduler.Data;

namespace DentalScheduler.Forms
{
    public partial class DeleteAppointment : Form
    {
        public DeleteAppointment()
        {
            InitializeComponent();
            btnEliminar.Click += btnEliminar_Click;
            btnCerrar.Click += (s, e) => Close();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("ID inválido.");
                return;
            }

            var confirm = MessageBox.Show($"¿Eliminar la cita {id}?", "Confirmar",
                                          MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            if (AppointmentRepository.Delete(id, out string mensaje))
            {
                MessageBox.Show("Cita eliminada.");
                txtId.Clear();
            }
            else
            {
                MessageBox.Show(mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}


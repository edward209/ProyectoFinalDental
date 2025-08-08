using DentalScheduler.Entities;   
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DentalScheduler.Data;      
namespace DentalScheduler.Forms
{
    public partial class FormAgendar : Form
    {
        public FormAgendar()
        {
            InitializeComponent();
            Load += FormAgendar_Load;

        }

        private void FormAgendar_Load(object sender, EventArgs e)
        {
           
            NativeMethods.SendMessage(txtPaciente.Handle, 0x1501, (IntPtr)1, "Nombre paciente");

            cmbDentista.Items.Clear();   
            cmbDentista.Items.AddRange(new[] { "Dr. Pérez", "Dra. Ramírez", "Dr. López" });
            cmbDentista.SelectedIndex = 0;

            cmbMotivo.DataSource = Enum.GetValues(typeof(Motivo));
        }

        private void btnCancelar_Click(object sender, EventArgs e) => Close();

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                string paciente = txtPaciente.Text.Trim();
                string dentista = cmbDentista.SelectedItem != null ? cmbDentista.SelectedItem.ToString() : "";
                Motivo motivo = (Motivo)cmbMotivo.SelectedItem;
                DateTime fecha = dtpFecha.Value.Date;
                DateTime hora = dtpHora.Value;
                int minutos = (int)numDuracion.Value;

                DateTime fechaHora = fecha + hora.TimeOfDay;


                if (string.IsNullOrWhiteSpace(paciente) ||
                    paciente.Any(c => !char.IsLetter(c) && !char.IsWhiteSpace(c)))
                {
                    MessageBox.Show("El nombre del paciente es obligatorio y solo puede contener letras y espacios.",
                                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPaciente.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(dentista))
                {
                    MessageBox.Show("Debe seleccionar un dentista.", "Validación",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cmbDentista.Focus();
                    return;
                }

                if (fechaHora < DateTime.Now)
                {
                    MessageBox.Show("La fecha y hora deben ser futuras.",
                                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    dtpFecha.Focus();
                    return;
                }

                if (fechaHora > DateTime.Now.AddMonths(3))
                {
                    MessageBox.Show("La cita no puede programarse a más de 3 meses.",
                                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    dtpFecha.Focus();
                    return;
                }

                int minRequerido;
                switch (motivo)
                {
                    case Motivo.Limpieza: minRequerido = 30; break;
                    case Motivo.Extraccion: minRequerido = 60; break;
                    default: minRequerido = 20; break; 
                }

                if (minutos < minRequerido)
                {
                    MessageBox.Show($"La duración mínima para '{motivo}' es de {minRequerido} minutos.",
                                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    numDuracion.Focus();
                    return;
                }

                var choque = AppointmentRepository
                             .GetAll()
                             .Any(a => a.Dentista.Equals(dentista, StringComparison.OrdinalIgnoreCase)
                                    && a.FechaHora == fechaHora);
                if (choque)
                {
                    MessageBox.Show("Ya existe una cita con ese dentista a la misma hora.",
                                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var nueva = new Appointment
                {
                    Paciente = paciente,
                    FechaHora = fechaHora,
                    Duracion = TimeSpan.FromMinutes(minutos),
                    Dentista = dentista,
                    Motivo = motivo
                };

                string mensaje;
                if (AppointmentRepository.Add(nueva, out mensaje))
                {
                    MessageBox.Show($"✅ Cita agendada – ID {nueva.Id}", "Éxito",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                    txtPaciente.Clear();
                    cmbDentista.SelectedIndex = 0;
                    cmbMotivo.SelectedIndex = 0;
                    dtpFecha.Value = DateTime.Today;
                    dtpHora.Value = DateTime.Now;
                    numDuracion.Value = minRequerido; 
                }
                else
                {
                    MessageBox.Show(mensaje, "No se pudo agendar",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al agendar: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }

    internal static class NativeMethods
    {
        private const int EM_SETCUEBANNER = 0x1501;

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        internal static extern IntPtr SendMessage(
            IntPtr hWnd, int msg, IntPtr wParam, string lParam);
    }
}



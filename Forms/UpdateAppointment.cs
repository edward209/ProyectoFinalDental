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
using DentalScheduler.Entities;
using System.Text.RegularExpressions;


namespace DentalScheduler.Forms
{
    public partial class UpdateAppointment : Form
    {
        private int _idActual = 0;

        public UpdateAppointment()
        {
            InitializeComponent();

            Load += UpdateAppointment_Load;
            btnBuscar.Click += btnBuscar_Click;
            btnGuardar.Click += btnGuardar_Click;
        }

        private bool ValidarNombrePaciente(string nombre, out string mensaje)
        {
            mensaje = "";
            if (string.IsNullOrWhiteSpace(nombre))
            {
                mensaje = "El nombre del paciente es obligatorio.";
                return false;
            }


            var rx = new Regex(@"^[A-Za-zÁÉÍÓÚáéíóúÑñÜü\s]+$");
            if (!rx.IsMatch(nombre))
            {
                mensaje = "El nombre solo puede contener letras y espacios.";
                return false;
            }
            return true;
        }

        private void UpdateAppointment_Load(object sender, EventArgs e)
        {

            if (cmbDentista.Items.Count == 0)
            {
                cmbDentista.Items.AddRange(new[] { "Dr. Pérez", "Dra. Ramírez", "Dr. López" });
                cmbDentista.SelectedIndex = 0;
            }

            if (cmbMotivo.DataSource == null)
                cmbMotivo.DataSource = Enum.GetValues(typeof(Motivo));


            if (dtpHora != null) dtpHora.ShowUpDown = true;
            if (dtpFecha != null) dtpFecha.MinDate = DateTime.Today;

            HabilitarEdicion(false);
        }

        private void HabilitarEdicion(bool activo)
        {
            foreach (Control c in Controls)
            {
                if (c.Tag != null && c.Tag.ToString() == "edit")
                    c.Enabled = activo;
            }
            btnGuardar.Enabled = activo;
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtIdBuscar.Text.Trim(), out id) || id <= 0)
            {
                MessageBox.Show("ID inválido.", "Buscar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var cita = AppointmentRepository.GetById(id);
            if (cita == null)
            {
                MessageBox.Show("ID inexistente.", "Buscar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                HabilitarEdicion(false);
                _idActual = 0;
                return;
            }

            _idActual = id;
            txtPaciente.Text = cita.Paciente;
            cmbDentista.Text = cita.Dentista;
            dtpFecha.Value = cita.FechaHora.Date;
            dtpHora.Value = DateTime.Today.Add(cita.FechaHora.TimeOfDay);
            numDuracion.Value = (decimal)cita.Duracion.TotalMinutes;
            cmbMotivo.SelectedItem = cita.Motivo;

            HabilitarEdicion(true);
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (_idActual == 0)
                {
                    MessageBox.Show("Primero busque un ID válido.", "Actualizar",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }


                string msj;
                string paciente = txtPaciente.Text.Trim();
                if (!ValidarNombrePaciente(paciente, out msj))
                {
                    MessageBox.Show(msj, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPaciente.Focus();
                    txtPaciente.SelectAll();
                    return;
                }

                if (cmbDentista.SelectedIndex < 0 || string.IsNullOrWhiteSpace(cmbDentista.Text))
                {
                    MessageBox.Show("Debe seleccionar un dentista.", "Validación",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cmbDentista.DroppedDown = true;
                    return;
                }
                if (cmbMotivo.SelectedItem == null)
                {
                    MessageBox.Show("Debe seleccionar el motivo.", "Validación",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cmbMotivo.DroppedDown = true;
                    return;
                }
                var motivo = (Motivo)cmbMotivo.SelectedItem;


                DateTime nuevaFechaHora = dtpFecha.Value.Date + dtpHora.Value.TimeOfDay;
                if (nuevaFechaHora < DateTime.Now)
                {
                    MessageBox.Show("La fecha/hora debe ser futura.", "Validación",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (nuevaFechaHora > DateTime.Now.AddMonths(3))
                {
                    MessageBox.Show("La cita no puede programarse a más de 3 meses.", "Validación",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int minutos = (int)numDuracion.Value;
                int minRequerida = 0;
                switch (motivo)
                {
                    case Motivo.Limpieza: minRequerida = 30; break;
                    case Motivo.Extraccion: minRequerida = 60; break;
                    case Motivo.Revision: minRequerida = 20; break;
                }
                if (minutos < minRequerida)
                {
                    MessageBox.Show($"La duración mínima para '{motivo}' es {minRequerida} minutos.",
                                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    numDuracion.Focus();
                    return;
                }

                var nueva = new Appointment
                {
                    Paciente = paciente,
                    Dentista = cmbDentista.Text,
                    Motivo = motivo,
                    FechaHora = nuevaFechaHora,
                    Duracion = TimeSpan.FromMinutes(minutos)
                };

                string repoMsg;
                if (AppointmentRepository.Update(_idActual, nueva, out repoMsg))
                {
                    MessageBox.Show("Cita actualizada correctamente.", "Éxito",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                    HabilitarEdicion(false);
                    _idActual = 0;
                    txtIdBuscar.Clear();
                }
                else
                {
                    MessageBox.Show(repoMsg, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar: " + ex.Message, "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}



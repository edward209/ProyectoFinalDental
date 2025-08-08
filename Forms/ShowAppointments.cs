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

namespace DentalScheduler.Forms
{
    public partial class ShowAppointments : Form
    {
        public ShowAppointments()
        {
            InitializeComponent();
            Load += (_, __) => Cargar();
            btnRefrescar.Click += (_, __) => Cargar();
        }

        private void Cargar()
        {
            var lista = AppointmentRepository
                        .GetAll()
                        .Select(a => new
                        {
                            a.Id,
                            a.Paciente,
                            a.Dentista,
                            Fecha = a.FechaHora.ToString("dd/MM/yyyy"),
                            Hora = a.FechaHora.ToString("HH:mm"),
                            Duración = (int)a.Duracion.TotalMinutes + " min",
                            a.Motivo,
                            Estado = a.EstadoActual,
                            Restan = $"{Math.Max(0, (int)a.DiasRestantes)} d / " +
                                      $"{Math.Max(0, (int)a.HorasRestantes) % 24} h"
                        })
                        .OrderBy(a => a.Fecha)
                        .ThenBy(a => a.Hora)
                        .ToList();

            dgvCitas.DataSource = lista;
        }
    }
}


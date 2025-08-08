using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using DentalScheduler.Entities;

namespace DentalScheduler.Data
{
    public static class CsvExporter
    {
        /// <summary>Exporta todas las citas a un archivo CSV.</summary>
        public static bool Export(string ruta, out string error)
        {
            error = "";
            try
            {
                var sb = new StringBuilder();
                sb.AppendLine("Id,Paciente,Dentista,Fecha,Hora,DuracionMin,Motivo,Estado");

                foreach (var c in AppointmentRepository.GetAll())
                {
                    sb.AppendLine(string.Join(",",
                        c.Id,
                        c.Paciente,
                        c.Dentista,
                        c.FechaHora.ToString("dd/MM/yyyy"),
                        c.FechaHora.ToString("HH:mm"),
                        (int)c.Duracion.TotalMinutes,
                        c.Motivo,
                        c.EstadoActual));
                }

                File.WriteAllText(ruta, sb.ToString(), Encoding.UTF8);
                return true;
            }
            catch (Exception ex) { error = ex.Message; return false; }
        }
    }
}


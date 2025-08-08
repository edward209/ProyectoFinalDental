using System;


namespace DentalScheduler.Entities
{
    public enum Motivo { Limpieza, Extraccion, Revision }

    public class Appointment
    {
        public int Id { get; set; }
        public string Paciente { get; set; }
        public DateTime FechaHora { get; set; }
        public TimeSpan Duracion { get; set; }
        public string Dentista { get; set; }
        public Motivo Motivo { get; set; }

        public TimeSpan Restante => FechaHora - DateTime.Now;
        public int DiasRestantes => (int)Math.Floor(Math.Max(0, Restante.TotalDays));
        public int HorasRestantes => (int)Math.Floor(Math.Max(0, Restante.TotalHours)) % 24;

        public string EstadoActual
        {
            get
            {
                if (Restante.TotalSeconds > 0)
                    return "Vigente";
                if (Restante.TotalMinutes > -Duracion.TotalMinutes)
                    return "En proceso";
                return "Finalizado";
            }
        }
    }
}



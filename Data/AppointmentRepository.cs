using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using DentalScheduler.Entities;


namespace DentalScheduler.Data
{
    public static class AppointmentRepository
    {
        private static readonly List<Appointment> _lista = new List<Appointment>();
        private static int _consecutivo = 1;   


        public static IEnumerable<Appointment> GetAll()
        {
            return _lista;
        }
        
        public static Appointment GetById(int id)
        {
            return _lista.FirstOrDefault(a => a.Id == id);
        }

        public static bool Add(Appointment cita, out string mensaje)
        {
            mensaje = "";

            if (cita.FechaHora < DateTime.Now)
            {
                mensaje = "La fecha/hora no puede estar en el pasado.";
                return false;
            }

            bool existe = _lista.Any(a =>
                a.Dentista.Equals(cita.Dentista, StringComparison.OrdinalIgnoreCase) &&
                a.FechaHora == cita.FechaHora);

            if (existe)
            {
                mensaje = "Ya existe una cita con ese dentista a la misma hora.";
                return false;
            }
            
            if (!_lista.Any()) _consecutivo = 1;

            cita.Id = _consecutivo++;
            _lista.Add(cita);
            return true;
        }


        public static bool Update(int id, Appointment nueva, out string mensaje)
        {
            mensaje = "";

            var existente = GetById(id);
            if (existente == null)
            {
                mensaje = "ID inexistente.";
                return false;
            }

            existente.Paciente = nueva.Paciente;
            existente.FechaHora = nueva.FechaHora;
            existente.Duracion = nueva.Duracion;
            existente.Dentista = nueva.Dentista;
            existente.Motivo = nueva.Motivo;

            return true;
        }

        public static bool Delete(int id, out string mensaje)
        {
            mensaje = "";

            var existente = GetById(id);
            if (existente == null)
            {
                mensaje = "ID inexistente.";
                return false;
            }

            _lista.Remove(existente);
            return true;
        }
    }
}



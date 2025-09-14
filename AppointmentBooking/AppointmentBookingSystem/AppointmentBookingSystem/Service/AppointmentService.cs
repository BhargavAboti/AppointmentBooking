using AppointmentBookingSystem.Model;

namespace AppointmentBookingSystem.Service
{

    public class AppointmentService
    {
        private readonly List<Appointment> _appointments = new List<Appointment>();
        private int _nextId = 1;

        public IEnumerable<Appointment> GetAllAppointments() => _appointments;

        public Appointment GetAppointment(int id) => _appointments.FirstOrDefault(a => a.Id == id);

        public Appointment CreateAppointment(Appointment appointment)
        {
            appointment.Id = _nextId++;
            _appointments.Add(appointment);
            return appointment;
        }

        public Appointment UpdateAppointment(int id, Appointment updatedAppointment)
        {
            Appointment? appointment = GetAppointment(id);
            if (appointment != null)
            {
                appointment.PatientName = updatedAppointment.PatientName;
                appointment.StartTime = updatedAppointment.StartTime;
                appointment.EndTime = updatedAppointment.EndTime;
                appointment.DoctorName = updatedAppointment.DoctorName;
            }
            return appointment;
        }

        public bool DeleteAppointment(int id)
        {
            Appointment? appointment = GetAppointment(id);
            if (appointment != null)
            {
                _appointments.Remove(appointment);
                return true;
            }
            return false;
        }

        public bool IsOverlapping(Appointment newAppointment)
        {
            return _appointments.Any(a => a.DoctorName == newAppointment.DoctorName &&
                                          a.StartTime < newAppointment.EndTime &&
                                          a.EndTime > newAppointment.StartTime);
        }
    }
}

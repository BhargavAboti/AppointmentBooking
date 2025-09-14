using AppointmentBookingSystem.Model;
using AppointmentBookingSystem.Service;
using Microsoft.AspNetCore.Mvc;

namespace AppointmentBookingSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppointmentsController : ControllerBase
    {
        private readonly AppointmentService _appointmentService;

        public AppointmentsController(AppointmentService appointmentService)
        {
            _appointmentService = appointmentService;
        }

        [HttpGet]
        public IActionResult GetAppointments()
        {
            var appointments = _appointmentService.GetAllAppointments();
            return Ok(appointments);
        }

        [HttpPost]
        public IActionResult BookAppointment([FromBody] Appointment appointment)
        {
            if (string.IsNullOrEmpty(appointment.PatientName) || string.IsNullOrEmpty(appointment.DoctorName))
            {
                return BadRequest("Patient and Doctor name are required.");
            }

            if (_appointmentService.IsOverlapping(appointment))
            {
                return Conflict("Doctor already has appointment in this time slot.");
            }

            var createdAppointment = _appointmentService.CreateAppointment(appointment);
            return CreatedAtAction(nameof(GetAppointments), new { id = createdAppointment.Id }, createdAppointment);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateAppointment(int id, [FromBody] Appointment updatedAppointment)
        {
            var appointment = _appointmentService.UpdateAppointment(id, updatedAppointment);
            if (appointment == null)
            {
                return NotFound();
            }
            return Ok(appointment);
        }

        [HttpDelete("{id}")]
        public IActionResult CancelAppointment(int id)
        {
            var isDeleted = _appointmentService.DeleteAppointment(id);
            if (!isDeleted)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}

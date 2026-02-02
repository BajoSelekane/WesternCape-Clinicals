using Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SharedLibraries.DTOs.Appointment;
using WebApi.Data;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppointmentController : ControllerBase
    {
        private readonly WSCDbContext _dbContext;

        public AppointmentController(WSCDbContext dbContext)
        {
                _dbContext = dbContext;

        }
        // GET: api/<AppointmentController>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Appointment>>> GetAllAppointments()
        {
            return await _dbContext.Appointments.ToListAsync();
        }

        // GET api/<AppointmentController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Appointment>> GetAppointmentById(string id)
        {
            var appointment = await _dbContext.Appointments.FindAsync(id);
            return appointment ==null ? NotFound() : appointment;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AppointmentDto>>> GetAll()
        {
            var appointments = await _dbContext.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .Select(a => new AppointmentDto(
                    a.Id,
                    a.PatientId,
                    $"{a.Patient.PatientName}",
                    a.DoctorId,
                    a.Doctor.DoctorName,
                    a.AppointmentDate,
                    a.Appointment_Description
                ))
                .ToListAsync();

            return Ok(appointments);
        }

        [HttpPost]
        public async Task<ActionResult<CreateAppointmentDTO>> CreateAppointment(
     [FromBody] CreateAppointmentDTO appointmentDTO)
        {
            if (appointmentDTO == null)
            {
                return BadRequest("Appointment payload is null.");
            }

            //var patientExists = await _dbContext.Appointments
            //    .AnyAsync(a =>
            //        a.Patient.PatientName.ToLower() ==
            //        appointmentDTO.PatientName.ToLower());
            // Async version for improved performance in ASP.NET Core
            var patientExists = await _dbContext.Appointments.AnyAsync(u => u.Id == appointmentDTO.PatientId);


            if (patientExists)
            {
                ModelState.AddModelError(
                    "PatientError",
                    "Patient already exists! Please try again."
                );
                return BadRequest(ModelState);
            }

            var model = new Appointment
            {
               // Guid.NewGuid()
                PhoneNumber = appointmentDTO.PhoneNumber,
                PatientId = appointmentDTO.PatientId,
                DoctorId = appointmentDTO.DoctorId,
                AppointmentDate = appointmentDTO.AppointmentDate,
                Appointment_Description = appointmentDTO.Appointment_Description
            };

            await _dbContext.Appointments.AddAsync(model);
            await _dbContext.SaveChangesAsync();

            return CreatedAtRoute(
                "GetAppointment",
                new { id = model.PatientId },
                appointmentDTO
            );
        }

        // POST api/<AppointmentController>
        //[HttpPost]
        //public void Post([FromBody] string value)
        //{
        //}

        // PUT api/<AppointmentController>/5
        //[HttpPut("{id}")]
        //public void Put(int id, [FromBody] string value)
        //{
        //}

        // DELETE api/<AppointmentController>/5
        //[HttpDelete("{id}")]
        //public void Delete(int id)
        //{
        //}
    }
}

using Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SharedLibraries.DTOs.Patient;
using WebApi.Data;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientController : ControllerBase
    {
        private readonly WSCDbContext _dbContext;

        public PatientController(WSCDbContext dbContext)
        {
            _dbContext = dbContext;

        }
        // GET: api/patient
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Patient>>> GetAll()
        {
            var patients = await _dbContext.Patients.AsNoTracking().ToListAsync();
            return Ok(patients);
        }

        // GET: api/patient/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Patient>> GetById(string id)
        {
            var patient = await _dbContext.Patients.FindAsync(id);

            if (patient == null)
                return NotFound();

            return Ok(patient);
        }

        // POST: api/patient
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] CreatePatientDTO dto)
        {
            // Basic duplicate check example (ID Number)
            var exists = await _dbContext.Patients
                .AnyAsync(p => p.IDNumber == dto.IDNumber);

            if (exists)
            {
                ModelState.AddModelError(nameof(dto.IDNumber), "Patient with this ID Number already exists.");
                return ValidationProblem(ModelState);
            }

            var patient = new Patient
            {
                // Map Guid -> string safely
                Id = dto.id == Guid.Empty ? Guid.NewGuid().ToString() : dto.id.ToString(),

                IDNumber = dto.IDNumber,
                PatientName = dto.PatientName,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                DateOfBirth = dto.DateOfBirth,
                Appointment_Description = dto.Appointment_Description
            };

            _dbContext.Patients.Add(patient);
            await _dbContext.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = patient.Id },
                patient
            );
        }

        // PUT: api/patient/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(string id, [FromBody] CreatePatientDTO dto)
        {
            var patient = await _dbContext.Patients.FindAsync(id);

            if (patient == null)
                return NotFound();

            patient.IDNumber = dto.IDNumber;
            patient.PatientName = dto.PatientName;
            patient.Email = dto.Email;
            patient.PhoneNumber = dto.PhoneNumber;
            patient.DateOfBirth = dto.DateOfBirth;
            patient.Appointment_Description = dto.Appointment_Description;

            await _dbContext.SaveChangesAsync();

            return NoContent();
        }
        // DELETE: api/patient/{id}
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(string id)
        {
            var patient = await _dbContext.Patients.FindAsync(id);

            if (patient == null)
                return NotFound();

            // Soft delete
            patient.IsDeleted = true;
            patient.DeletedAt = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync();

            return NoContent();
        }


        //// DELETE: api/patient/{id}
        //[HttpDelete("{id}")]
        //public async Task<ActionResult> Delete(string id)
        //{
        //    var patient = await _dbContext.Patients.FindAsync(id);

        //    if (patient == null)
        //        return NotFound();

        //    _dbContext.Patients.Remove(patient);
        //    await _dbContext.SaveChangesAsync();

        //    return NoContent();
        //}
    }
}
//    // GET: api/<PatientController>
//    [HttpGet]
//    public async Task<ActionResult<IEnumerable<Patient>>> GetAllPatients()
//    {
//        return await _dbContext.Patients.ToListAsync();
//    }

//    // GET api/<PatientController>/5
//    [HttpGet("{id}")]
//    public async Task<ActionResult<Patient>> GetPatientById(string id)
//    {
//        var patient = await _dbContext.Patients.FindAsync(id);
//        return patient == null ? NotFound() : patient;
//    }
//    [HttpPost]
//    public async Task<ActionResult<CreatePatientDTO>> CreatePatientAsync(CreatePatientDTO createPatientDTO)
//    {





//        return createPatientDTO;
//    }
//}


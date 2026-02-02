using System;
using System.Collections.Generic;
using System.Text;

namespace SharedLibraries.DTOs.Appointment
{
    public record AppointmentDto(
     string Id,
     string PatientId,
     string PatientName,
     string DoctorId,
     string DoctorName,
     DateTime AppointmentDate,
     string Appointment_Description
 );

}

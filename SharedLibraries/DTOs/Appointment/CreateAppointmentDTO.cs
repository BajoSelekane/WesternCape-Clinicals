using System;
using System.Collections.Generic;
using System.Text;

namespace SharedLibraries.DTOs.Appointment
{
    public record CreateAppointmentDTO(
    //string Id,
    string PatientId,
    string PatientName,
    string DoctorId,
    string PhoneNumber,
    string DoctorName,
    DateTime AppointmentDate,
    string Appointment_Description
);

    //internal class CreateAppointmentDTO
   
}

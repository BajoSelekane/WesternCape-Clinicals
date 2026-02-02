using System;
using System.Collections.Generic;
using System.Text;
using Domain.Entities;

namespace SharedLibraries.DTOs.Patient
{
    public record CreatePatientDTO(
        Guid id,
        string IDNumber,
        string PatientName,
        string Email,
        string PhoneNumber,
        DateTime DateOfBirth,
        string Appointment_Description
        
        
        );
   
        //public required string IDNumber { get; set; }
        //public required string PatientName { get; set; }
        //public string? Email { get; set; }
        //public required string PhoneNumber { get; set; }
        //public required DateTime DateOfBirth { get; set; }
        //public required string Appointment_Description { get; set; }
        //public ICollection<Appointment> Appointments { get; set; } = [];
    
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;

namespace CMCS.Prototype.Models
{
    public class Claim
    {
        public int Id { get; set; }

        
        public string? LecturerName { get; set; }
        [Required(ErrorMessage = "Claim month is required")]
        public string? ClaimMonth { get; set; }
        [Range(0, double.MaxValue, ErrorMessage = "Hours must be zero or positive")]
        public double Hours { get; set; }
        [Range(0, double.MaxValue, ErrorMessage = "Hourly rate must be zero or positive")]
        
        public double HourlyRate { get; set; } 
        public double Total => Hours * HourlyRate;
        public string? Status { get; set; }
        // Draft, Submitted, CoordinatorReview, ManagerReview, Approved, Rejected
        public string? LecturerNotes { get; set; }
        public string? CoordinatorComment { get; set; }
        public string? ManagerComment { get; set; }
        public List<ClaimDocument> Documents { get; set; } = new();
        
        public int? LecturerId { get; set; }            // link to a Lecturer
        public Lecturer? Lecturer { get; set; }

        // Persisted JSON columns
        public string? AuditTrailJson { get; set; }
        public string? SystemFlagsJson { get; set; }

        // Not mapped convenience properties
        [NotMapped]
        public List<string> AuditTrail
        {
            get => string.IsNullOrWhiteSpace(AuditTrailJson) ? new List<string>() : JsonSerializer.Deserialize<List<string>>(AuditTrailJson);
            set => AuditTrailJson = JsonSerializer.Serialize(value ?? new List<string>());
        }

        [NotMapped]
        public List<string> SystemFlags
        {
            get => string.IsNullOrWhiteSpace(SystemFlagsJson) ? new List<string>() : JsonSerializer.Deserialize<List<string>>(SystemFlagsJson);
            set => SystemFlagsJson = JsonSerializer.Serialize(value ?? new List<string>());
        }

    }
}

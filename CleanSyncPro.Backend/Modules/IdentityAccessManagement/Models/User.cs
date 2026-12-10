using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CleanSyncPro.Backend.Modules.IdentityAccessManagement.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }

        // Required fields
        public required string FullName { get; set; }
        public required string Email { get; set; }
        public required string Phone { get; set; }
        public required string PasswordHash { get; set; }

        // Make these properties NULLABLE by adding '?' 
        public string? PreviousPasswordHash { get; set; }        // ← Add ?
        public string? SecondPreviousPasswordHash { get; set; }  // ← Add ?
        public DateTime? LastPasswordChangeAt { get; set; }

        // Security Infrastructure - Account Security
        public int FailedLoginAttempts { get; set; } = 0;
        public DateTime? LockedUntil { get; set; }
        public bool IsAccountLocked => LockedUntil.HasValue && LockedUntil.Value > DateTime.UtcNow;

        // Security Infrastructure - Security Questions
        public string? SecurityQuestion { get; set; }           // ← Add ?
        public string? SecurityAnswerHash { get; set; }         // ← Add ?

        // Other properties remain the same...
        public DateTime HireDate { get; set; } = DateTime.UtcNow;
        public decimal PerformanceScore { get; set; } = 0;
        public DateTime? LastPerformanceUpdate { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? LastLoginAt { get; set; }

        // Navigation properties
        public List<UserRole> UserRoles { get; set; } = new List<UserRole>();
        public List<Session> Sessions { get; set; } = new List<Session>();
        public List<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();
        public List<LoginAttempt> LoginAttempts { get; set; } = new List<LoginAttempt>();
        public List<SecurityAlert> SecurityAlerts { get; set; } = new List<SecurityAlert>();
    }

}

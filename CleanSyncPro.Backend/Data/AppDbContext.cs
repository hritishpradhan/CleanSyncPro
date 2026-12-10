using CleanSyncPro.Backend.Modules.AnalyticsMonitoring.Models;
using CleanSyncPro.Backend.Modules.Payments.Models;
using CleanSyncPro.Backend.Modules.IdentityAccessManagement.Models;
using CleanSyncPro.Backend.Modules.IntelligentBookingEngine.Models;
using CleanSyncPro.Backend.Modules.WorkerManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace CleanSyncPro.Backend.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // -------------------------------
        // Module 1: Identity & Access Management
        // -------------------------------
        public DbSet<User> Users { get; set; }
        public DbSet<Admin> Admins { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<Session> Sessions { get; set; }
        public DbSet<OtpToken> OtpTokens { get; set; }
        public DbSet<BackupCode> BackupCodes { get; set; }
        public DbSet<DeviceFingerprint> DeviceFingerprints { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }
        public DbSet<TotpSettings> TotpSettings { get; set; }

        // MISSING DbSets - Add these to fix compilation errors
        public DbSet<LoginAttempt> LoginAttempts { get; set; }
        public DbSet<SecurityAlert> SecurityAlerts { get; set; }
        public DbSet<RolePermission> RolePermissions { get; set; }
        public DbSet<UserPermission> UserPermissions { get; set; }
        public DbSet<ImpersonationLog> ImpersonationLogs { get; set; }
        public DbSet<PasswordHistory> PasswordHistories { get; set; }
        public DbSet<DistributedLock> DistributedLocks { get; set; }

        // -------------------------------
        // Module 2: Worker Management
        // -------------------------------
        public DbSet<Worker> Workers { get; set; }
        public DbSet<WorkerDocument> WorkerDocuments { get; set; }
        public DbSet<WorkerVerification> WorkerVerifications { get; set; }
        public DbSet<WorkforceManagement> WorkforceManagements { get; set; }
        public DbSet<QualityAssurance> QualityAssurances { get; set; }
        public DbSet<EquipmentInventory> EquipmentInventories { get; set; }
        public DbSet<LocationTrack> LocationTracks { get; set; }
        public DbSet<WorkerTask> Tasks { get; set; }
        public DbSet<Feedback> Feedbacks { get; set; }
        public DbSet<Certifications> Certifications { get; set; }
        public DbSet<WorkerTier> WorkerTier { get; set; }
        public DbSet<ScheduleConflict> ScheduleConflict { get; set; }
        public DbSet<TravelTime> TravelTime { get; set; }

        public DbSet<Tips> Tips { get; set; }

        public DbSet<Performance> Performance { get; set; }
        public DbSet<Emergency> Emergency { get; set; }
        public DbSet<Notification> Notification { get; set; }

        // -------------------------------
        // Module 3: Intelligent Booking Engine
        // -------------------------------
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<JobAssignment> JobAssignments { get; set; }
        //public DbSet<DynamicPricing> DynamicPricings { get; set; }
        public DbSet<ResourceSchedule> ResourceSchedules { get; set; }
        //public DbSet<BusinessRule> BusinessRules { get; set; }
        public DbSet<WaitlistEntry> WaitlistEntries { get; set; }
        //public DbSet<PaymentRecord> PaymentRecords { get; set; }

        // -------------------------------
        // Module 4: Financials (Payments & Subscription)
        // -------------------------------
        public DbSet<FinancialTransaction> FinancialTransactions { get; set; }
        public DbSet<Subscription> Subscriptions { get; set; }
        public DbSet<PaymentRisk> PaymentRisks { get; set; }
        public DbSet<FinancialReport> FinancialReports { get; set; }

        // -------------------------------
        // Module 5: Analytics & Monitoring
        // -------------------------------
        public DbSet<AnalyticsEvent> AnalyticsEvents { get; set; }
        public DbSet<KpiAlert> KpiAlerts { get; set; }
        public DbSet<SystemMetric> SystemMetrics { get; set; }
        public DbSet<EscalationLog> EscalationLogs { get; set; }
        public DbSet<PredictionModel> PredictionModels { get; set; }
        public DbSet<CustomerSegmentation> CustomerSegmentations { get; set; }
        public DbSet<Report> Reports { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // -------------------------------
            // IdentityAccessManagement Relationships
            // -------------------------------
            modelBuilder.Entity<Session>()
                .HasOne(s => s.User)
                .WithMany()
                .HasForeignKey(s => s.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OtpToken>()
                .HasOne(o => o.User)
                .WithMany()
                .HasForeignKey(o => o.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<BackupCode>()
                .HasOne(b => b.User)
                .WithMany()
                .HasForeignKey(b => b.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<DeviceFingerprint>()
                .HasOne(d => d.User)
                .WithMany()
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<AuditLog>()
                .HasOne(a => a.User)
                .WithMany()
                .HasForeignKey(a => a.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TotpSettings>()
                .HasOne(t => t.User)
                .WithMany()
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // NEW IAM Relationships - Add these for the new models
            modelBuilder.Entity<LoginAttempt>()
                .HasOne(la => la.User)
                .WithMany()
                .HasForeignKey(la => la.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SecurityAlert>()
                .HasOne(sa => sa.User)
                .WithMany()
                .HasForeignKey(sa => sa.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RolePermission>()
                .HasOne(rp => rp.Role)
                .WithMany()
                .HasForeignKey(rp => rp.RoleId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RolePermission>()
                .HasOne(rp => rp.Permission)
                .WithMany()
                .HasForeignKey(rp => rp.PermissionId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<UserPermission>()
                .HasOne(up => up.User)
                .WithMany()
                .HasForeignKey(up => up.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<UserPermission>()
                .HasOne(up => up.Permission)
                .WithMany()
                .HasForeignKey(up => up.PermissionId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ImpersonationLog>()
                .HasOne(il => il.Impersonator)
                .WithMany()
                .HasForeignKey(il => il.ImpersonatorId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ImpersonationLog>()
                .HasOne(il => il.TargetUser)
                .WithMany()
                .HasForeignKey(il => il.TargetUserId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<PasswordHistory>()
                .HasOne(ph => ph.User)
                .WithMany()
                .HasForeignKey(ph => ph.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // -------------------------------
            // WorkerManagement Relationships
            // -------------------------------
            modelBuilder.Entity<WorkerDocument>()
                .HasOne(w => w.Worker)
                .WithMany()
                .HasForeignKey(w => w.WorkerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<WorkerVerification>()
                .HasOne(v => v.Worker)
                .WithMany()
                .HasForeignKey(v => v.WorkerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<WorkerVerification>()
                .HasOne(v => v.Document)
                .WithMany()
                .HasForeignKey(v => v.DocumentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<WorkforceManagement>()
                .HasOne(w => w.Worker)
                .WithMany()
                .HasForeignKey(w => w.WorkerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<QualityAssurance>()
                .HasOne(q => q.Worker)
                .WithMany()
                .HasForeignKey(q => q.WorkerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<EquipmentInventory>()
                .HasOne(e => e.Worker)
                .WithMany()
                .HasForeignKey(e => e.WorkerId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<LocationTrack>()
                .HasOne(l => l.Worker)
                .WithMany()
                .HasForeignKey(l => l.WorkerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<WorkerTask>()
                .HasOne(t => t.Worker)
                .WithMany()
                .HasForeignKey(t => t.WorkerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Feedback>()
                .HasOne(f => f.Worker)
                .WithMany()
                .HasForeignKey(f => f.WorkerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Feedback>()
                .HasOne(f => f.User)
                .WithMany()
                .HasForeignKey(f => f.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Certifications>()
                .HasOne(c => c.Worker)
                .WithMany()
                .HasForeignKey(c => c.WorkerId)
                .OnDelete(DeleteBehavior.Cascade);


            modelBuilder.Entity<WorkerTier>()
                .HasOne(t => t.Worker)
                .WithMany()
                .HasForeignKey(t => t.WorkerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ScheduleConflict>()
                .HasOne(c => c.Worker)
                .WithMany()
                .HasForeignKey(c => c.WorkerId)
                .OnDelete(DeleteBehavior.Restrict);



            modelBuilder.Entity<TravelTime>()
                .HasOne(tc => tc.Worker)
                .WithMany()
                .HasForeignKey(tc => tc.WorkerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Emergency>()
                .HasOne(emergency => emergency.Worker)
                .WithMany()
                .HasForeignKey(emergency => emergency.WorkerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Notification>()
                .HasOne(notification => notification.Worker)
                .WithMany()
                .HasForeignKey(notification => notification.WorkerId)
                .OnDelete(DeleteBehavior.Restrict);



            modelBuilder.Entity<Performance>()
                .HasOne(p => p.Worker)
                .WithMany()
                .HasForeignKey(p => p.WorkerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Tips>()
              .HasOne(t => t.Worker)
              .WithMany()
              .HasForeignKey(t => t.WorkerId)
              .OnDelete(DeleteBehavior.Restrict);



            modelBuilder.Entity<Performance>()
             .HasOne(pe => pe.Worker)
             .WithMany()
             .HasForeignKey(pe => pe.WorkerId)
             .OnDelete(DeleteBehavior.Restrict);

            // -------------------------------
            // IntelligentBookingEngine Relationships
            // -------------------------------
            modelBuilder.Entity<JobAssignment>()
                .HasOne(j => j.Booking)
                .WithMany()
                .HasForeignKey(j => j.BookingId)
                .OnDelete(DeleteBehavior.Restrict);


            // -------------------------------
            // Financials Relationships
            // -------------------------------
            modelBuilder.Entity<FinancialTransaction>()
                .HasOne(f => f.User)
                .WithMany()
                .HasForeignKey(f => f.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Subscription>()
                .HasOne(s => s.User)
                .WithMany()
                .HasForeignKey(s => s.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<PaymentRisk>()
                .HasOne(p => p.User)
                .WithMany()
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // -------------------------------
            // AnalyticsMonitoring Relationships
            // -------------------------------
            modelBuilder.Entity<EscalationLog>()
                .HasOne(e => e.Alert)
                .WithMany()
                .HasForeignKey(e => e.AlertId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<AnalyticsEvent>()
                .HasOne(a => a.User)
                .WithMany()
                .HasForeignKey(a => a.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}

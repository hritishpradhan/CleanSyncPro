using CleanSyncPro.Backend.Data;
using CleanSyncPro.Backend.Modules.IntelligentBookingEngine.DTOs;
using CleanSyncPro.Backend.Modules.IntelligentBookingEngine.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CleanSyncPro.Backend.Modules.IntelligentBookingEngine.Services.Implementations
{
    public class JobAssignmentService : IJobAssignmentService
    {
        private readonly AppDbContext _context;

        public JobAssignmentService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<JobAssignmentDto>> GetAllJobAssignmentsAsync()
        {
            return await _context.JobAssignments
                .Include(j => j.Booking) // eager load related Booking data
                .Select(j => new JobAssignmentDto
                {
                    Id = j.Id,
                    BookingId = j.BookingId,
                    CustomerName = j.Booking.CustomerName,
                    ServiceType = j.Booking.ServiceType,
                    AssignedWorker = j.AssignedWorker,
                    ScheduledStartTime = j.ScheduledStartTime,
                    ScheduledEndTime = j.ScheduledEndTime,
                    RouteDetails = j.RouteDetails
                })
                .ToListAsync();
        }
    }
}

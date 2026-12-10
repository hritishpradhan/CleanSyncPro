using CleanSyncPro.Backend.Data;
using CleanSyncPro.Backend.Modules.IntelligentBookingEngine.Models;
using CleanSyncPro.Backend.Modules.IntelligentBookingEngine.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace CleanSyncPro.Backend.Modules.IntelligentBookingEngine.Repositories
{
    public class WaitlistRepository : IWaitlistRepository
    {
        private readonly AppDbContext _context;

        public WaitlistRepository(AppDbContext context)
        {
            _context = context;
        }

        // Implements IWaitlistRepository.AddAsync
        public async Task AddAsync(WaitlistEntry entry)
        {
            _context.WaitlistEntries.Add(entry);
            await _context.SaveChangesAsync();
        }

        // Extra helper: add booking directly to waitlist
        public async Task AddBookingToWaitlistAsync(Booking booking)
        {
            booking.Status = "Waitlisted";
            _context.Bookings.Add(booking);

            var waitlistEntry = new WaitlistEntry
            {
                CustomerName = booking.CustomerName,
                ServiceType = booking.ServiceType,
                RequestedDate = booking.PreferredDateTime,
                PriorityLevel = "Normal",
                AddedTime = DateTime.UtcNow,
                Status = "Pending",
                Booking = booking
            };

            _context.WaitlistEntries.Add(waitlistEntry);
            await _context.SaveChangesAsync();
        }

        public async Task<List<WaitlistEntry>> GetAllAsync()
        {
            return await _context.WaitlistEntries
                .Include(w => w.Booking)
                .ToListAsync();
        }

        public async Task<bool> PromoteAndAssignWorkerAsync(int waitlistId)
        {
            try
            {
                var waitlistEntry = await _context.WaitlistEntries
                    .Include(w => w.Booking)
                    .FirstOrDefaultAsync(w => w.Id == waitlistId);

                if (waitlistEntry?.Booking == null)
                    return false;

                var booking = waitlistEntry.Booking;

                var availableSchedule = await _context.ResourceSchedules
                    .Include(rs => rs.Worker)
                    .Where(rs =>
                        rs.ServiceType == booking.ServiceType &&
                        rs.Region == booking.Address &&
                        rs.AvailableFrom <= booking.PreferredDateTime &&
                        rs.AvailableTo >= booking.PreferredDateTime)
                    .OrderBy(rs => rs.AvailableFrom)
                    .FirstOrDefaultAsync();

                if (availableSchedule?.Worker == null)
                    return false;

                var assignedWorkerName = availableSchedule.Worker.Name;

                booking.ScheduledDateTime = booking.PreferredDateTime;
                booking.Status = "Scheduled";

                var jobAssignment = new JobAssignment
                {
                    BookingId = booking.Id,
                    AssignedWorker = assignedWorkerName,
                    ScheduledStartTime = booking.PreferredDateTime,
                    ScheduledEndTime = booking.PreferredDateTime.AddHours(2),
                    RouteDetails = "Assigned via waitlist promotion"
                };
                _context.JobAssignments.Add(jobAssignment);

                _context.WaitlistEntries.Remove(waitlistEntry);

                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> RemoveFromWaitlistAsync(int waitlistId)
        {
            var waitlistEntry = await _context.WaitlistEntries.FindAsync(waitlistId);
            if (waitlistEntry == null)
                return false;

            _context.WaitlistEntries.Remove(waitlistEntry);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}

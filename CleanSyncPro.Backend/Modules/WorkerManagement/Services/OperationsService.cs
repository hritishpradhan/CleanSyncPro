using CleanSyncPro.Backend.Data;
using CleanSyncPro.Backend.Modules.WorkerManagement.DTOs;
using CleanSyncPro.Backend.Modules.WorkerManagement.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection; // 👈 1. Add this new 'using' statement

namespace CleanSyncPro.Backend.Modules.WorkerManagement.Services.Interfaces
{
    public class OperationsService : IOperationService
    {
        private readonly Dictionary<int, (double Latitude, double Longitude)> _locations = new();
        private readonly IServiceProvider _serviceProvider; // 👈 2. Change the private field

        // 👇 3. Inject IServiceProvider in the constructor, NOT AppDbContext
        public OperationsService(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        // Methods that don't need the database are unchanged
        public (double Latitude, double Longitude)? GetLocation(int workerId) =>
            _locations.TryGetValue(workerId, out var loc) ? loc : null;

        public async Task SendNotificationAsync(int workerId, string message)
        {
            // ... your SignalR logic can be here ...

            using (var scope = _serviceProvider.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                var notification = new Notification
                {
                    WorkerId = workerId,
                    Message = message,
                    Timestamp = DateTime.UtcNow
                };

                dbContext.Notification.Add(notification);

                // This line is the most likely point of failure.
                // Check the console for errors when this runs.
                await dbContext.SaveChangesAsync();
            }
        }



        // In OperationsService.cs

        public void TriggerEmergency(int workerId, string type, string location)
        {
            // Log the event to the console for real-time monitoring
            System.Console.WriteLine($"🚨 Emergency for Worker {workerId} | Type: {type} | Location: {location}");

            // Create a scope to safely access the database context
            using (var scope = _serviceProvider.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                // Create a new Emergency entity to save to the database
                var emergency = new Emergency
                {
                    WorkerId = workerId,
                    IssueType = type,
                    Location = location,
                    Timestamp = DateTime.UtcNow
                };

                // Add the new record and save the changes
                dbContext.Emergency.Add(emergency);
                dbContext.SaveChanges();
            }
        }

        // 👇 4. Update methods that DO need the database
        public async Task UpdateLocation(GpsUpdateDto gpsUpdate)
        {
            _locations[gpsUpdate.WorkerId] = (gpsUpdate.Lat, gpsUpdate.Lng);

            // Create a temporary scope to safely get the database context
            using (var scope = _serviceProvider.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                var locationLog = new LocationTrack
                {
                    WorkerId = gpsUpdate.WorkerId,
                    Lat = gpsUpdate.Lat,
                    Lng = gpsUpdate.Lng,
                    Timestamp = DateTime.UtcNow
                };
                dbContext.LocationTracks.Add(locationLog);
                await dbContext.SaveChangesAsync();
            }
        }


        // Paste these three new methods inside your OperationsService class

        /// <summary>
        /// Retrieves a history of all notifications sent to a specific worker.
        /// </summary>
        public async Task<IEnumerable<NotificationDto>> GetNotificationHistoryAsync(int workerId)
        {
            using (var scope = _serviceProvider.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                return await dbContext.Notification
                    .Where(notification => notification.WorkerId == workerId)
                    .OrderByDescending(notification => notification.Timestamp)
                    .Select(notification => new NotificationDto // Create a new DTO for each item
                    {
                        WorkerId = notification.WorkerId,
                        Message = notification.Message
                    })
                    .ToListAsync();
            }
        }

        /// <summary>
        /// Retrieves the last recorded emergency log for a specific worker.
        /// </summary>
        public async Task<EmergencyDto?> GetLastEmergencyAsync(int workerId)
        {
            using (var scope = _serviceProvider.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                var lastEmergency = await dbContext.Emergency
                    .Where(emergency => emergency.WorkerId == workerId)
                    .OrderByDescending(emergency => emergency.Timestamp)
                    .FirstOrDefaultAsync();

                if (lastEmergency == null)
                {
                    return null; // This part is correct
                }

                // 👇 Add this missing return statement for when an emergency IS found
                return new EmergencyDto
                {
                    WorkerId = lastEmergency.WorkerId,
                    IssueType = lastEmergency.IssueType,
                    Location = lastEmergency.Location
                };
            }
        }


        /// <summary>
        /// Gets location data for a heatmap, filtered by the provided criteria.
        /// </summary>
        public async Task<object> GetHeatmapDataAsync(HeatMapRequestDto criteria)
        {
            using (var scope = _serviceProvider.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                var query = dbContext.LocationTracks.AsQueryable();

                if (criteria.StartDate.HasValue)
                {
                    query = query.Where(t => t.Timestamp >= criteria.StartDate.Value);
                }

                if (criteria.EndDate.HasValue)
                {
                    query = query.Where(t => t.Timestamp <= criteria.EndDate.Value);
                }

                if (criteria.WorkerId != null && criteria.WorkerId.Any())
                {
                    query = query.Where(t => criteria.WorkerId.Contains(t.WorkerId));
                }

                return await query
                    .AsNoTracking()
                    .Select(t => new { t.Lat, t.Lng })
                    .ToListAsync();
            }
        }
    }
}
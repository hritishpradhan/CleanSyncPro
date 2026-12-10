using CleanSyncPro.Backend.Data;
using CleanSyncPro.Backend.Modules.AnalyticsMonitoring.DTOs;
using CleanSyncPro.Backend.Modules.AnalyticsMonitoring.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CleanSyncPro.Backend.Modules.AnalyticsMonitoring.Services.Implementations
{
    public class PredictionService : IPredictionService
    {
        private readonly AppDbContext _context;

        public PredictionService(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<PredictionModelDto> GetPredictionModels()
        {
            return _context.PredictionModels.Select(m => new PredictionModelDto
            {
                ModelId = m.ModelId,
                Type = m.Type,
                Accuracy = m.Accuracy,
                TrainedAt = m.TrainedAt
            }).ToList();
        }

        public async Task<TopCustomerDto?> GetTopCustomerAsync()
        {
            var topCustomer = await _context.Bookings
                .GroupBy(b => b.UserId)
                .Select(g => new { UserId = g.Key, BookingCount = g.Count() })
                .OrderByDescending(g => g.BookingCount)
                .FirstOrDefaultAsync();

            if (topCustomer == null)
            {
                return null;
            }

            var fullName = await _context.Users
                .Where(u => u.UserId == topCustomer.UserId)
                .Select(u => u.FullName)
                .FirstOrDefaultAsync();

            return new TopCustomerDto
            {
                UserId = topCustomer.UserId,
                FullName = fullName,
                BookingCount = topCustomer.BookingCount
            };
        }

        public async Task<ChurnCustomerDto?> GetChurnCustomerAsync()
        {
            var churnCandidate = await _context.Bookings
                .GroupBy(b => b.UserId)
                .Select(g => new { UserId = g.Key, LastBooking = g.Max(b => b.ScheduledDateTime) })
                .OrderBy(g => g.LastBooking)
                .FirstOrDefaultAsync();

            if (churnCandidate == null)
            {
                return null;
            }

            var fullName = await _context.Users
                .Where(u => u.UserId == churnCandidate.UserId)
                .Select(u => u.FullName)
                .FirstOrDefaultAsync();

            int daysSince = -1;
            if (churnCandidate.LastBooking.HasValue)
            {
                daysSince = (DateTime.UtcNow - churnCandidate.LastBooking.Value).Days;
            }

            return new ChurnCustomerDto
            {
                UserId = churnCandidate.UserId,
                FullName = fullName,
                DaysSinceLastBooking = daysSince
            };
        }

        public async Task<FutureOrderValueDto> GetFutureOrderValueAsync()
        {
            var currentValue = await _context.Bookings.SumAsync(b => b.FinalPrice);

            // Simple projection adding 10% growth as future value
            var predictedValue = currentValue * 1.10m;

            return new FutureOrderValueDto
            {
                CurrentValue = currentValue,
                PredictedValue = predictedValue
            };
        }
    }
}

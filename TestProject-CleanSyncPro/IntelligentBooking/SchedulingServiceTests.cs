using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CleanSyncPro.Backend.Data;
using CleanSyncPro.Backend.Modules.IntelligentBookingEngine.DTOs;
using CleanSyncPro.Backend.Modules.IntelligentBookingEngine.Models;
using CleanSyncPro.Backend.Modules.IntelligentBookingEngine.Services.Implementations;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

namespace CleanSyncPro.Tests.IntelligentBookingEngine
{
    [TestFixture]
    public class SchedulingServiceTests
    {
        private AppDbContext _dbContext;
        private SchedulingService _service;

        [SetUp]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString()) // unique DB per test
                .Options;

            _dbContext = new AppDbContext(options);
            _service = new SchedulingService(_dbContext);
        }

        [TearDown]
        public void TearDown()
        {
            _dbContext.Dispose();
        }

        [Test]
        public async Task ScheduleJobAsync_ShouldReturnSchedule_WhenSlotAvailable()
        {
            var availableFrom = DateTime.Today.AddHours(9);
            var availableTo = DateTime.Today.AddHours(17);

            _dbContext.ResourceSchedules.Add(new ResourceSchedule
            {
                Id = 1,
                Region = "North",
                ServiceType = "Cleaning",
                AvailableFrom = availableFrom,
                AvailableTo = availableTo,
                ResourceName = "Worker A"
            });
            await _dbContext.SaveChangesAsync();

            var request = new ScheduleRequestDto
            {
                Region = "North",
                ServiceType = "Cleaning",
                PreferredStartTime = DateTime.Today.AddHours(10),
                EstimatedDurationInHours = 2
            };

            var result = await _service.ScheduleJobAsync(request);

            Assert.IsNotNull(result);
            Assert.AreEqual("Worker A", result.AssignedResource);
            Assert.AreEqual(request.PreferredStartTime.AddHours(2), result.ScheduledEndTime);
        }

        [Test]
        public async Task ScheduleJobAsync_ShouldReturnNull_WhenNoSlotAvailable()
        {
            var request = new ScheduleRequestDto
            {
                Region = "South",
                ServiceType = "Maintenance",
                PreferredStartTime = DateTime.Today.AddHours(10),
                EstimatedDurationInHours = 3
            };

            var result = await _service.ScheduleJobAsync(request);

            Assert.IsNull(result);
        }

        [Test]
        public async Task GetAvailableSlotsAsync_ShouldReturnMatchingSlots()
        {
            var date = DateTime.Today;
            _dbContext.ResourceSchedules.Add(new ResourceSchedule
            {
                Id = 2,
                Region = "East",
                ServiceType = "Repair",
                AvailableFrom = date.AddHours(8),
                AvailableTo = date.AddHours(12),
                ResourceName = "Worker B",
                IsOverflowSlot = false
            });
            await _dbContext.SaveChangesAsync();

            var input = new ScheduleInputDto
            {
                Region = "East",
                ServiceType = "Repair",
                Date = date
            };

            var result = await _service.GetAvailableSlotsAsync(input);

            Assert.AreEqual(1, result.Count());
            Assert.AreEqual("Worker B", result.First().AssignedResource);
        }

        [Test]
        public async Task GetWaitlistCountAsync_ShouldReturnCorrectCount()
        {
            _dbContext.WaitlistEntries.AddRange(
                new WaitlistEntry { Id = 1, CustomerName = "John", ServiceType = "Cleaning", RequestedDate = DateTime.Today, PriorityLevel = "High", Status = "Waiting" },
                new WaitlistEntry { Id = 2, CustomerName = "Jane", ServiceType = "Repair", RequestedDate = DateTime.Today, PriorityLevel = "Low", Status = "Waiting" }
            );
            await _dbContext.SaveChangesAsync();

            var count = await _service.GetWaitlistCountAsync();

            Assert.AreEqual(2, count);
        }

        [Test]
        public async Task GetScheduledJobsCountAsync_ShouldReturnScheduledAndConfirmedCount()
        {
            _dbContext.Bookings.AddRange(
                new Booking { Id = 1, Status = "Scheduled", CustomerName = "A", Address = "Addr1", Email = "a@test.com", Notes = "Test", ServiceType = "Cleaning" },
                new Booking { Id = 2, Status = "Confirmed", CustomerName = "B", Address = "Addr2", Email = "b@test.com", Notes = "Test", ServiceType = "Repair" },
                new Booking { Id = 3, Status = "Pending", CustomerName = "C", Address = "Addr3", Email = "c@test.com", Notes = "Test", ServiceType = "Cleaning" }
            );
            await _dbContext.SaveChangesAsync();

            var count = await _service.GetScheduledJobsCountAsync();

            Assert.AreEqual(2, count);
        }

        [Test]
        public async Task GetWaitlistAsync_ShouldReturnWaitlistEntries()
        {
            _dbContext.WaitlistEntries.Add(new WaitlistEntry
            {
                Id = 3,
                CustomerName = "Alice",
                ServiceType = "Cleaning",
                RequestedDate = DateTime.Today,
                PriorityLevel = "1",
                AddedTime = DateTime.UtcNow,
                Status = "Waiting"
            });
            await _dbContext.SaveChangesAsync();

            var result = await _service.GetWaitlistAsync();

            Assert.AreEqual(1, result.Count);
            Assert.AreEqual("Alice", result.First().CustomerName);
        }

        [Test]
        public async Task GetDistinctRegionsAsync_ShouldReturnUniqueRegions()
        {
            _dbContext.ResourceSchedules.AddRange(
                new ResourceSchedule { Id = 4, Region = "West", ServiceType = "Cleaning", AvailableFrom = DateTime.Today, AvailableTo = DateTime.Today.AddHours(5), ResourceName = "Worker C" },
                new ResourceSchedule { Id = 5, Region = "West", ServiceType = "Repair", AvailableFrom = DateTime.Today, AvailableTo = DateTime.Today.AddHours(5), ResourceName = "Worker D" },
                new ResourceSchedule { Id = 6, Region = "North", ServiceType = "Cleaning", AvailableFrom = DateTime.Today, AvailableTo = DateTime.Today.AddHours(5), ResourceName = "Worker E" }
            );
            await _dbContext.SaveChangesAsync();

            var result = await _service.GetDistinctRegionsAsync();

            CollectionAssert.AreEquivalent(new[] { "North", "West" }, result);
        }

        [Test]
        public async Task GetDistinctServiceTypesAsync_ShouldReturnUniqueServiceTypes()
        {
            _dbContext.ResourceSchedules.AddRange(
                new ResourceSchedule { Id = 7, Region = "North", ServiceType = "Cleaning", AvailableFrom = DateTime.Today, AvailableTo = DateTime.Today.AddHours(5), ResourceName = "Worker F" },
                new ResourceSchedule { Id = 8, Region = "North", ServiceType = "Cleaning", AvailableFrom = DateTime.Today, AvailableTo = DateTime.Today.AddHours(5), ResourceName = "Worker G" },
                new ResourceSchedule { Id = 9, Region = "North", ServiceType = "Repair", AvailableFrom = DateTime.Today, AvailableTo = DateTime.Today.AddHours(5), ResourceName = "Worker H" }
            );
            await _dbContext.SaveChangesAsync();

            var result = await _service.GetDistinctServiceTypesAsync();

            CollectionAssert.AreEquivalent(new[] { "Cleaning", "Repair" }, result);
        }
    }
}

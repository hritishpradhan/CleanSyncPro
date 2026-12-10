using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CleanSyncPro.Backend.Data;
using CleanSyncPro.Backend.Modules.IntelligentBookingEngine.Models;
using CleanSyncPro.Backend.Modules.IntelligentBookingEngine.Repositories;
using CleanSyncPro.Backend.Modules.WorkerManagement.Models;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

namespace CleanSyncPro.Tests.Repositories
{
    [TestFixture]
    public class WaitlistRepositoryTests
    {
        private AppDbContext _context;
        private WaitlistRepository _repository;

        [SetUp]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            _context = new AppDbContext(options);
            _repository = new WaitlistRepository(_context);
        }

        [TearDown]
        public void TearDown()
        {
            _context.Dispose();
        }

        [Test]
        public async Task AddAsync_ShouldAddWaitlistEntry()
        {
            var entry = new WaitlistEntry
            {
                CustomerName = "John Doe",
                ServiceType = "Cleaning",
                RequestedDate = DateTime.Today,
                PriorityLevel = "High",
                AddedTime = DateTime.UtcNow,
                Status = "Pending"
            };

            await _repository.AddAsync(entry);

            var stored = await _context.WaitlistEntries.FirstOrDefaultAsync();
            Assert.IsNotNull(stored);
            Assert.AreEqual("John Doe", stored.CustomerName);
        }

        [Test]
        public async Task AddBookingToWaitlistAsync_ShouldAddBookingAndWaitlistEntry()
        {
            var booking = new Booking
            {
                Id = 1,
                CustomerName = "Jane Smith",
                ServiceType = "Repair",
                PreferredDateTime = DateTime.Today.AddDays(1),
                Address = "North",
                Email = "jane@example.com",
                Notes = "Urgent request",
                Status = "Pending"
            };

            await _repository.AddBookingToWaitlistAsync(booking);

            var storedBooking = await _context.Bookings.FirstOrDefaultAsync();
            var storedWaitlist = await _context.WaitlistEntries.FirstOrDefaultAsync();

            Assert.IsNotNull(storedBooking);
            Assert.AreEqual("Waitlisted", storedBooking.Status);

            Assert.IsNotNull(storedWaitlist);
            Assert.AreEqual("Pending", storedWaitlist.Status);
            Assert.AreEqual(storedBooking.Id, storedWaitlist.Booking.Id);
        }

        [Test]
        public async Task GetAllAsync_ShouldReturnAllWaitlistEntries()
        {
            _context.WaitlistEntries.AddRange(
                new WaitlistEntry
                {
                    CustomerName = "A",
                    ServiceType = "Cleaning",
                    RequestedDate = DateTime.Today,
                    PriorityLevel = "Low",
                    AddedTime = DateTime.UtcNow,
                    Status = "Pending"
                },
                new WaitlistEntry
                {
                    CustomerName = "B",
                    ServiceType = "Repair",
                    RequestedDate = DateTime.Today,
                    PriorityLevel = "High",
                    AddedTime = DateTime.UtcNow,
                    Status = "Pending"
                }
            );
            await _context.SaveChangesAsync();

            var result = await _repository.GetAllAsync();

            Assert.AreEqual(2, result.Count);
            CollectionAssert.AreEquivalent(new[] { "A", "B" }, result.Select(r => r.CustomerName));
        }

        [Test]
        public async Task PromoteAndAssignWorkerAsync_ShouldAssignWorkerAndRemoveFromWaitlist()
        {
            var worker = new Worker
            {
                WorkerId = 1,
                Name = "Worker 1",
                CurrentLocation = "East",
                Email = "worker1@example.com",
                EmergencyContact = "Contact Person",
                Phone = "1234567890",
                SkillSet = "Cleaning",
                Tier = "Gold",
            };

            var booking = new Booking
            {
                Id = 10,
                CustomerName = "Promote Test",
                ServiceType = "Cleaning",
                PreferredDateTime = DateTime.Today.AddHours(9),
                Address = "East",
                Email = "promote@example.com",
                Notes = "Test notes",
                Status = "Pending"
            };
            var waitlist = new WaitlistEntry
            {
                Id = 5,
                CustomerName = booking.CustomerName,
                ServiceType = booking.ServiceType,
                RequestedDate = booking.PreferredDateTime,
                PriorityLevel = "Normal",
                AddedTime = DateTime.UtcNow,
                Status = "Pending",
                Booking = booking
            };
            var schedule = new ResourceSchedule
            {
                Id = 2,
                ServiceType = "Cleaning",
                Region = "East",
                AvailableFrom = DateTime.Today.AddHours(8),
                AvailableTo = DateTime.Today.AddHours(12),
                ResourceName = "Worker 1",
                Worker = worker
            };

            _context.Bookings.Add(booking);
            _context.WaitlistEntries.Add(waitlist);
            _context.ResourceSchedules.Add(schedule);
            await _context.SaveChangesAsync();

            var result = await _repository.PromoteAndAssignWorkerAsync(5);

            Assert.IsTrue(result);

            var jobAssignment = await _context.JobAssignments.FirstOrDefaultAsync();
            Assert.IsNotNull(jobAssignment);
            Assert.AreEqual("Worker 1", jobAssignment.AssignedWorker);

            var remainingWaitlist = await _context.WaitlistEntries.FirstOrDefaultAsync();
            Assert.IsNull(remainingWaitlist);
        }

        [Test]
        public async Task PromoteAndAssignWorkerAsync_ShouldReturnFalse_WhenNoWorkerFound()
        {
            var booking = new Booking
            {
                Id = 20,
                CustomerName = "No Worker",
                ServiceType = "Cleaning",
                PreferredDateTime = DateTime.Today.AddHours(9),
                Address = "West",
                Email = "noworker@example.com",
                Notes = "Test notes",
                Status = "Pending"
            };
            var waitlist = new WaitlistEntry
            {
                Id = 6,
                CustomerName = booking.CustomerName,
                ServiceType = booking.ServiceType,
                RequestedDate = booking.PreferredDateTime,
                PriorityLevel = "Normal",
                AddedTime = DateTime.UtcNow,
                Status = "Pending",
                Booking = booking
            };

            _context.Bookings.Add(booking);
            _context.WaitlistEntries.Add(waitlist);
            await _context.SaveChangesAsync();

            var result = await _repository.PromoteAndAssignWorkerAsync(6);

            Assert.IsFalse(result);
        }

        [Test]
        public async Task RemoveFromWaitlistAsync_ShouldRemoveEntry_WhenExists()
        {
            var entry = new WaitlistEntry
            {
                Id = 7,
                CustomerName = "Remove Test",
                ServiceType = "Cleaning",
                RequestedDate = DateTime.Today,
                PriorityLevel = "Low",
                AddedTime = DateTime.UtcNow,
                Status = "Pending"
            };
            _context.WaitlistEntries.Add(entry);
            await _context.SaveChangesAsync();

            var result = await _repository.RemoveFromWaitlistAsync(7);

            Assert.IsTrue(result);
            Assert.AreEqual(0, _context.WaitlistEntries.Count());
        }

        [Test]
        public async Task RemoveFromWaitlistAsync_ShouldReturnFalse_WhenNotFound()
        {
            var result = await _repository.RemoveFromWaitlistAsync(999);

            Assert.IsFalse(result);
        }
    }
}

using NUnit.Framework;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CleanSyncPro.Backend.Data;
using CleanSyncPro.Backend.Modules.IntelligentBookingEngine.Services.Implementations;
using CleanSyncPro.Backend.Modules.IntelligentBookingEngine.DTOs;
using CleanSyncPro.Backend.Modules.IntelligentBookingEngine.Models;

namespace CleanSyncPro.Tests.IntelligentBookingEngine
{
    [TestFixture]
    public class JobAssignmentServiceTests
    {
        private AppDbContext _context;
        private JobAssignmentService _service;

        [SetUp]
        public void Setup()
        {
            // Use EF Core InMemory DB for testing
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()) // new DB for each test
                .Options;

            _context = new AppDbContext(options);

            // Seed sample data
            var booking = new Booking
            {
                Id = 1,
                CustomerName = "John Doe",
                ServiceType = "Cleaning",
                Address = "123 Test Street",
                Email = "john@example.com",
                Notes = "Test booking notes",
                Status = "Pending"
            };

            var jobAssignment = new JobAssignment
            {
                Id = 1,
                BookingId = 1,
                Booking = booking,
                AssignedWorker = "Worker A",
                ScheduledStartTime = DateTime.UtcNow,
                ScheduledEndTime = DateTime.UtcNow.AddHours(2),
                RouteDetails = "Route 1"
            };

            _context.Bookings.Add(booking);
            _context.JobAssignments.Add(jobAssignment);
            _context.SaveChanges();

            _service = new JobAssignmentService(_context);
        }

        [TearDown]
        public void TearDown()
        {
            _context.Dispose();
        }

        [Test]
        public async Task GetAllJobAssignmentsAsync_Returns_JobAssignments()
        {
            // Act
            var result = await _service.GetAllJobAssignmentsAsync();

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.Count);

            var job = result.First();
            Assert.AreEqual(1, job.Id);
            Assert.AreEqual(1, job.BookingId);
            Assert.AreEqual("John Doe", job.CustomerName);
            Assert.AreEqual("Cleaning", job.ServiceType);
            Assert.AreEqual("Worker A", job.AssignedWorker);
            Assert.AreEqual("Route 1", job.RouteDetails);
        }

        [Test]
        public async Task GetAllJobAssignmentsAsync_Returns_Empty_When_NoData()
        {
            // Arrange
            _context.JobAssignments.RemoveRange(_context.JobAssignments);
            _context.Bookings.RemoveRange(_context.Bookings);
            _context.SaveChanges();

            // Act
            var result = await _service.GetAllJobAssignmentsAsync();

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Count);
        }
    }
}

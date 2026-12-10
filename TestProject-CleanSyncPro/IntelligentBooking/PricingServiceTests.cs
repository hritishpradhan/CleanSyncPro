using NUnit.Framework;
using System;
using System.Threading.Tasks;
using CleanSyncPro.Backend.Modules.IntelligentBookingEngine.Services;
using CleanSyncPro.Backend.Modules.IntelligentBookingEngine.DTOs;

namespace CleanSyncPro.Tests.IntelligentBookingEngine
{
    [TestFixture]
    public class PricingServiceTests
    {
        private PricingService _service;

        [SetUp]
        public void Setup()
        {
            _service = new PricingService();
        }

        [Test]
        public async Task CalculatePriceAsync_ShouldApplySurgeAndDiscounts()
        {
            // Arrange
            var dto = new PriceQueryDto
            {
                TimeSlot = new DateTime(2025, 8, 14, 19, 0, 0), // after 6 PM
                IsLoyalCustomer = true,
                IsEnterpriseClient = true
            };

            // Act
            var result = await _service.CalculatePriceAsync(dto);

            // Assert
            Assert.AreEqual(100m, result.BasePrice);
            Assert.AreEqual(1.5m, result.SurgeMultiplier);
            Assert.AreEqual(100m * 1.5m - 25, result.FinalPrice);
            StringAssert.Contains("surge", result.PricingDetails);
        }

        [Test]
        public async Task CalculatePriceAsync_ShouldNotApplySurge_Before6PM()
        {
            var dto = new PriceQueryDto
            {
                TimeSlot = new DateTime(2025, 8, 14, 15, 0, 0), // 3 PM
                IsLoyalCustomer = false,
                IsEnterpriseClient = false
            };

            var result = await _service.CalculatePriceAsync(dto);

            Assert.AreEqual(100m, result.BasePrice);
            Assert.AreEqual(1.0m, result.SurgeMultiplier);
            Assert.AreEqual(100m, result.FinalPrice);
        }

        [TestCase("Cleaning", 10, 120)]
        [TestCase("Maintenance", 10, 150)]
        [TestCase("Repair", 10, 200)]
        [TestCase("Other", 10, 100)]
        public async Task CalculateEstimatedPrice_ShouldReturnCorrectBasePrice(string serviceType, int hour, decimal expectedPrice)
        {
            var dateTime = new DateTime(2025, 8, 14, hour, 0, 0);

            var result = await _service.CalculateEstimatedPrice(serviceType, dateTime);

            Assert.AreEqual(expectedPrice, result);
        }

        [Test]
        public async Task CalculateEstimatedPrice_ShouldApplyEveningMultiplier()
        {
            var dateTime = new DateTime(2025, 8, 14, 19, 0, 0); // after 6 PM

            var result = await _service.CalculateEstimatedPrice("Cleaning", dateTime);

            Assert.AreEqual(144m, result); // 120 * 1.2
        }
    }
}

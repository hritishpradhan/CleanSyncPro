using NUnit.Framework;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using CleanSyncPro.Backend.Modules.IntelligentBookingEngine.Services;
using CleanSyncPro.Backend.Modules.IntelligentBookingEngine.DTOs;

namespace CleanSyncPro.Tests.IntelligentBookingEngine
{
    [TestFixture]
    public class RuleEngineTests
    {
        private RuleEngine _ruleEngine;

        [SetUp]
        public void Setup()
        {
            _ruleEngine = new RuleEngine();
        }

        [Test]
        public async Task EvaluateRulesAsync_ShouldReturnViolation_WhenBookingInPast()
        {
            // Arrange
            var request = new BookingRequestDto
            {
                PreferredDateTime = DateTime.UtcNow.AddHours(-2) // 2 hours ago
            };

            // Act
            var result = await _ruleEngine.EvaluateRulesAsync(request);

            // Assert
            Assert.IsFalse(result.IsCompliant, "Booking should not be compliant if it's in the past.");
            Assert.AreEqual(1, result.Violations.Count, "There should be exactly one violation.");
            Assert.AreEqual("Booking in the Past", result.Violations.First().RuleName);
            Assert.IsTrue(result.Violations.First().IsBlocking);
        }

        [Test]
        public async Task EvaluateRulesAsync_ShouldBeCompliant_WhenBookingInFuture()
        {
            // Arrange
            var request = new BookingRequestDto
            {
                PreferredDateTime = DateTime.UtcNow.AddDays(1) // 1 day in the future
            };

            // Act
            var result = await _ruleEngine.EvaluateRulesAsync(request);

            // Assert
            Assert.IsTrue(result.IsCompliant, "Future bookings should be compliant.");
            Assert.AreEqual(0, result.Violations.Count, "There should be no violations for a future booking.");
        }

        [Test]
        public void CheckCancellationPolicy_ShouldReturnLateCancellationViolation()
        {
            // Act
            var violations = _ruleEngine.CheckCancellationPolicy(123);

            // Assert
            Assert.AreEqual(1, violations.Count, "There should be one violation returned.");
            Assert.AreEqual("Late Cancellation", violations[0].RuleName);
            Assert.IsTrue(violations[0].IsBlocking);
            StringAssert.Contains("Must cancel 24 hours", violations[0].Description);
        }
    }
}

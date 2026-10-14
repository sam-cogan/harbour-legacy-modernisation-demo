using System.Collections.Generic;
using Harbour.Domain;
using Harbour.Domain.Models;
using NUnit.Framework;

namespace Harbour.CharacterisationTests
{
    [TestFixture]
    public class UnderwritingRulesCharacterisationTests
    {
        private static TestCaseData Case(string name, int age, string postcode, int group, int claims, int points,
            UnderwritingDecision expected)
        {
            var request = new QuoteRequest
            {
                DriverAge = age,
                Postcode = postcode,
                VehicleGroup = group,
                ClaimsLast5Years = claims,
                ConvictionPoints = points
            };
            return new TestCaseData(request, expected).SetName(name);
        }

        public static IEnumerable<TestCaseData> Cases()
        {
            return new[]
            {
            Case("Standard risk is accepted", 40, "CF10 1AA", 10, 0, 0, UnderwritingDecision.Accept),
            Case("Age 16 declined", 16, "CF10 1AA", 10, 0, 0, UnderwritingDecision.Decline),
            Case("Age 17 accepted", 17, "CF10 1AA", 10, 0, 0, UnderwritingDecision.Accept),
            Case("Age 85 accepted", 85, "CF10 1AA", 10, 0, 0, UnderwritingDecision.Accept),
            Case("Age 86 declined", 86, "CF10 1AA", 10, 0, 0, UnderwritingDecision.Decline),
            Case("Vehicle group 45 accepted", 40, "CF10 1AA", 45, 0, 0, UnderwritingDecision.Accept),
            Case("Vehicle group 46 declined", 40, "CF10 1AA", 46, 0, 0, UnderwritingDecision.Decline),
            Case("12 conviction points declined", 40, "CF10 1AA", 10, 0, 12, UnderwritingDecision.Decline),
            Case("9 conviction points referred", 40, "CF10 1AA", 10, 0, 9, UnderwritingDecision.Refer),
            Case("8 conviction points accepted", 40, "CF10 1AA", 10, 0, 8, UnderwritingDecision.Accept),
            Case("4 claims declined", 40, "CF10 1AA", 10, 4, 0, UnderwritingDecision.Decline),
            Case("3 claims referred", 40, "CF10 1AA", 10, 3, 0, UnderwritingDecision.Refer),
            Case("Age 20 in group 31 referred", 20, "CF10 1AA", 31, 0, 0, UnderwritingDecision.Refer),
            Case("Age 20 in group 30 accepted", 20, "CF10 1AA", 30, 0, 0, UnderwritingDecision.Accept),
            Case("Age 21 in group 31 accepted", 21, "CF10 1AA", 31, 0, 0, UnderwritingDecision.Accept),
            Case("Missing postcode referred", 40, "", 10, 0, 0, UnderwritingDecision.Refer),
            };
        }

        [TestCaseSource(nameof(Cases))]
        public void Decision_matches_recorded_behaviour(QuoteRequest request, UnderwritingDecision expected)
        {
            Assert.That(new UnderwritingRules().Evaluate(request), Is.EqualTo(expected));
        }
    }
}

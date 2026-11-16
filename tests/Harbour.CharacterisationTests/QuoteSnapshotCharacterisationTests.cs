using System;
using Harbour.Data;
using NUnit.Framework;

namespace Harbour.CharacterisationTests
{
    [TestFixture]
    public class QuoteSnapshotCharacterisationTests
    {
        [Test]
        public void Snapshot_round_trips_through_the_archive_serializer()
        {
            var snapshot = new QuoteSnapshot
            {
                QuoteId = 42,
                Postcode = "CF10 1AA",
                DriverAge = 40,
                VehicleGroup = 10,
                Premium = 425.00m,
                Status = "Bound",
                TakenOn = new DateTime(2026, 11, 16, 9, 30, 0)
            };

            var copy = SnapshotSerializer.Deserialize(SnapshotSerializer.Serialize(snapshot));

            Assert.That(copy.QuoteId, Is.EqualTo(42));
            Assert.That(copy.Postcode, Is.EqualTo("CF10 1AA"));
            Assert.That(copy.DriverAge, Is.EqualTo(40));
            Assert.That(copy.VehicleGroup, Is.EqualTo(10));
            Assert.That(copy.Premium, Is.EqualTo(425.00m));
            Assert.That(copy.Status, Is.EqualTo("Bound"));
            Assert.That(copy.TakenOn, Is.EqualTo(new DateTime(2026, 11, 16, 9, 30, 0)));
        }

        [Test]
        public void Payload_that_is_not_json_is_rejected_with_a_clear_error()
        {
            var legacyPayload = new byte[] { 0x00, 0x01, 0x00, 0x00, 0x00 };

            Assert.That(() => SnapshotSerializer.Deserialize(legacyPayload),
                Throws.TypeOf<NotSupportedException>().With.Message.Contains("BinaryFormatter"));
        }
    }
}

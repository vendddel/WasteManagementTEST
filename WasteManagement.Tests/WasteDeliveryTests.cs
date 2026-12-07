namespace WasteManagement.Tests
{
    [TestClass]
    public sealed class WasteDeliveryTests
    {
        [TestMethod]
        public void Constructor_ValidData_SetsProperties()
        {
            WasteDelivery delivery = new WasteDelivery("H-001", WasteType.Paper, 30);
            Assert.AreEqual("H-001", delivery.HouseholdId);
            Assert.AreEqual(WasteType.Paper, delivery.Type);
            Assert.AreEqual(30, delivery.WeightKg);
        }


        [TestMethod]
        public void IsValid_WeightIsZero_ReturnsFalse()
        {
            WasteDelivery delivery = new WasteDelivery("H-001", WasteType.Glass, 0);
            Assert.IsFalse(delivery.IsValid());
        }

        [TestMethod]
        public void IsValid_WeightIs200_ReturnsTrue()
        {
            WasteDelivery delivery = new WasteDelivery("H-001", WasteType.Glass, 200);
            Assert.IsTrue(delivery.IsValid());
        }

        [TestMethod]
        public void IsValid_EmptyHouseholdId_ReturnsFalse()
        {
            WasteDelivery delivery = new WasteDelivery("", WasteType.Glass, 30);
            Assert.IsFalse(delivery.IsValid());
        }

        [TestMethod]
        public void PricePerKg_Plastic_Returns30()
        {
            WasteDelivery delivery = new WasteDelivery("H-001", WasteType.Plastic, 10);
            Assert.AreEqual(30, delivery.PricePerKg());
        }

        [TestMethod]
        public void PricePerKg_Electronic_ReturnsZero()
        {
            WasteDelivery delivery = new WasteDelivery("H-001", WasteType.Electronic, 10);
            Assert.AreEqual(0, delivery.PricePerKg());
        }

        [TestMethod]
        public void CalculateFee_WeightEqualsFreeLimit_ReturnsZero()
        {
            WasteDelivery delivery = new WasteDelivery("H-001", WasteType.Paper, 50);
            Assert.AreEqual(0, delivery.CalculateFee());
        }

        [TestMethod]
        public void CalculateFee_PlasticAboveFreeLimit_ReturnsFeeForExtraKg()
        {
            WasteDelivery delivery = new WasteDelivery("H-001", WasteType.Plastic, 60);
            Assert.AreEqual(300, delivery.CalculateFee());
        }

        //sajat 6.feladat



        [TestMethod]
        public void CalculateFee_ExactlyAboveFreeLimit_ReturnsFeeForExtraKg()
        {
            WasteDelivery delivery = new WasteDelivery("H-001", WasteType.Glass, 51);
            Assert.AreEqual(25, delivery.CalculateFee());
        }



        [TestMethod]
        public void CalculateFee_ElectronicAboveFreeLimit_ReturnsZero()
        {
            WasteDelivery delivery = new WasteDelivery("H-001", WasteType.Electronic, 56);
            Assert.AreEqual(0, delivery.CalculateFee());
        }


    }
}

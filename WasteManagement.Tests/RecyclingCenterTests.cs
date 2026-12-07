using System;
using System.Collections.Generic;
using System.Text;

namespace WasteManagement.Tests
{
    [TestClass]
    public class RecyclingCenterTests
    {
        private RecyclingCenter _center;
        
        [TestInitialize]
        public void Init()
        {
            _center = new RecyclingCenter();
        }

        [TestMethod]
        public void DeliveryCount_NewCenter_ReturnsZero()
        {
            Assert.AreEqual(0, _center.DeliveryCount());
        }

        [TestMethod]
        public void AddDelivery_ValidDelivery_ReturnsTrue()
        {
            WasteDelivery delivery = new WasteDelivery("H-001", WasteType.Paper, 40);
            bool result = _center.AddDelivery(delivery);
            Assert.IsTrue(result);
            Assert.AreEqual(1, _center.DeliveryCount());
        }

        [TestMethod]
        public void AddDelivery_InvalidDelivery_ReturnsFalse()
        {
            WasteDelivery delivery = new WasteDelivery("H-001", WasteType.Paper, 0);
            bool result = _center.AddDelivery(delivery);
            Assert.IsFalse(result);
            Assert.AreEqual(0, _center.DeliveryCount());
        }

        //9. feladat: Az éves keret
        [TestMethod]
        public void AddDelivery_TotalReachesYearlyLimit_ReturnsTrue()
        {


            WasteDelivery delivery1 = new WasteDelivery("H-001", WasteType.Paper, 200);
            WasteDelivery delivery2 = new WasteDelivery("H-001", WasteType.Glass, 100);

             _center.AddDelivery(delivery1);
            Assert.IsTrue(_center.AddDelivery(delivery2));
        }

        [TestMethod]
        public void AddDelivery_TotalExceedsYearlyLimit_ReturnsFalse()
        {
            WasteDelivery delivery1 = new WasteDelivery("H-001", WasteType.Paper, 200);
            WasteDelivery delivery2 = new WasteDelivery("H-001", WasteType.Glass, 101);

            _center.AddDelivery(delivery1);
            Assert.IsFalse(_center.AddDelivery(delivery2));
        }

        [TestMethod]
        public void HeaviestDelivery_NoDeliveries_ReturnsNull()
        {
            Assert.IsNull(_center.HeaviestDelivery());
        }

        [TestMethod]
        public void HeaviestDelivery_WithDeliveries_ReturnsHeaviest()
        {
            WasteDelivery delivery1 = new WasteDelivery("H-001", WasteType.Paper, 50);
            WasteDelivery delivery2 = new WasteDelivery("H-001", WasteType.Glass, 100);
            WasteDelivery delivery3 = new WasteDelivery("H-001", WasteType.Electronic, 150);

            _center.AddDelivery(delivery1);
            _center.AddDelivery(delivery2);
            _center.AddDelivery(delivery3);

            Assert.AreEqual(delivery3, _center.HeaviestDelivery());
        }
    }
}

using Ies.Logo.Core;
using Ies.Logo.Core.Versioning;
using Ies.Logo.DataType.Xml;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Ies.Logo.DataType.ArAps
{
    [TestClass]
    public class ArApTests
    {
        [TestMethod]
        public void DriverRef_YalnizDoluysaYazilir()
        {
            Assert.IsFalse(new ArAp { Code = "~" }.Serialize(false).Contains("DRIVERREF"));
            StringAssert.Contains(new ArAp { Code = "~", DriverRef = 6 }.Serialize(false), "<DRIVERREF>6</DRIVERREF>");
            StringAssert.Contains(new ArAp { Code = "~", DriverRef = 0 }.Serialize(false), "<DRIVERREF>0</DRIVERREF>");
        }

        [TestMethod]
        public void DriverRef_EskiLogoSurumundeSilinir()
        {
            var xml = new ArAp { Code = "~", DriverRef = 6 }.Serialize(false);

            Assert.IsFalse(LogoFieldVersionFilter.Default.Apply(xml, (int)LogoObjectType.AR_APS, "2.33.00.01").Contains("DRIVERREF"));
            Assert.AreSame(xml, LogoFieldVersionFilter.Default.Apply(xml, (int)LogoObjectType.AR_APS, "3.01.00.00"));
        }
    }
}

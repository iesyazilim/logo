using System;
using Ies.Logo.Core;
using Ies.Logo.Core.Versioning;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Ies.Logo.ServiceAdapter
{
    [TestClass]
    public class LogoVersionParserTests
    {
        [DataTestMethod]
        [DataRow("Logo Objects 030100", "3.1.0.0")]
        [DataRow(" logo objects 030100 ", "3.1.0.0")]
        [DataRow("030100", "3.1.0.0")]
        [DataRow("023300", "2.33.0.0")]
        [DataRow("02410001", "2.41.0.1")]
        [DataRow("2.90", "2.90.0.0")]
        [DataRow("V3.01.00.02", "3.1.0.2")]
        public void GecerliBicimler_DortParcaliOkunur(string value, string expected)
        {
            Assert.AreEqual(Version.Parse(expected), LogoVersionParser.Parse(value));
        }

        [DataTestMethod]
        [DataRow(null)]
        [DataRow(" ")]
        [DataRow("Logo Objects")]
        [DataRow("30100")]
        [DataRow("0301000")]
        [DataRow("Tiger 3")]
        public void OkunamayanBicim_HataVerir(string value)
        {
            Assert.ThrowsException<LogoException>(() => LogoVersionParser.Parse(value));
        }
    }
}

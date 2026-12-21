using Ies.Logo.Core;
using Ies.Logo.Core.Configuration;
using Ies.Logo.ServiceAdapter.Versioning;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Linq;
using System.Xml.Linq;

namespace Ies.Logo.ServiceAdapter
{
    [TestClass]
    public class LogoFieldVersionFilterTests
    {
        private const string InvoiceXml = @"<?xml version=""1.0"" encoding=""ISO-8859-9""?>
<SALES_INVOICES>
  <INVOICE DBOP=""INS"">
    <NUMBER>F-1</NUMBER>
    <NEW_HEADER>yeni</NEW_HEADER>
    <OLD_HEADER>eski</OLD_HEADER>
    <TRANSACTIONS>
      <TRANSACTION>
        <MASTER_CODE>P-1</MASTER_CODE>
        <NEW_LINE>a</NEW_LINE>
      </TRANSACTION>
      <TRANSACTION>
        <MASTER_CODE>P-2</MASTER_CODE>
        <NEW_LINE>b</NEW_LINE>
      </TRANSACTION>
    </TRANSACTIONS>
  </INVOICE>
  <INVOICE DBOP=""INS"">
    <NUMBER>F-2</NUMBER>
    <NEW_HEADER>yeni</NEW_HEADER>
  </INVOICE>
</SALES_INVOICES>";

        private static readonly int Invoices = (int)LogoObjectType.SALES_INVOICES;

        private static LogoFieldVersionFilter CreateFilter() => new LogoFieldVersionFilter(b => b
            .Object(LogoObjectType.SALES_INVOICES)
                .Since("2.90", "INVOICE/NEW_HEADER", "INVOICE/TRANSACTIONS/TRANSACTION/NEW_LINE")
                .Since("2.70.00.00", "INVOICE/OLD_HEADER"));

        [DataTestMethod]
        [DataRow(null)]
        [DataRow("")]
        [DataRow("   ")]
        public void VersiyonYoksa_XmlAynenDoner(string version)
        {
            Assert.AreSame(InvoiceXml, CreateFilter().Apply(InvoiceXml, Invoices, version));
        }

        [TestMethod]
        public void EskiVersiyonda_YeniAlanlarHerYerdenSilinir()
        {
            var result = CreateFilter().Apply(InvoiceXml, Invoices, "2.85.00.00");
            var doc = XDocument.Parse(result);

            Assert.IsFalse(result.Contains("NEW_HEADER"));
            Assert.IsFalse(result.Contains("NEW_LINE"));
            Assert.IsTrue(result.Contains("<OLD_HEADER>eski</OLD_HEADER>"));
            Assert.AreEqual(2, doc.Root.Elements("INVOICE").Count());
            Assert.AreEqual(2, doc.Descendants("MASTER_CODE").Count());
            Assert.IsTrue(result.StartsWith(@"<?xml version=""1.0"" encoding=""ISO-8859-9""?>"));
        }

        [TestMethod]
        public void AlaninGeldigiVersiyondaVeSonrasinda_XmlAynenDoner()
        {
            var filter = CreateFilter();
            Assert.AreSame(InvoiceXml, filter.Apply(InvoiceXml, Invoices, "2.90"));
            Assert.AreSame(InvoiceXml, filter.Apply(InvoiceXml, Invoices, "2.90.00.00"));
            Assert.AreSame(InvoiceXml, filter.Apply(InvoiceXml, Invoices, "3.01"));
        }

        [TestMethod]
        public void KuraliOlmayanNesneTipinde_XmlAynenDoner()
        {
            Assert.AreSame(InvoiceXml, CreateFilter().Apply(InvoiceXml, (int)LogoObjectType.ITEMS, "2.50"));
        }

        [TestMethod]
        public void BoslukluDegerler_Korunur()
        {
            const string xml = @"<?xml version=""1.0"" encoding=""ISO-8859-9""?>
<SALES_INVOICES><INVOICE><NOTES1>  </NOTES1><NEW_HEADER>x</NEW_HEADER></INVOICE></SALES_INVOICES>";
            var result = CreateFilter().Apply(xml, Invoices, "2.80");
            Assert.IsTrue(result.Contains("<NOTES1>  </NOTES1>"));
            Assert.IsFalse(result.Contains("NEW_HEADER"));
        }

        [TestMethod]
        public void GecersizVersiyon_HataVerir()
        {
            Assert.ThrowsException<LogoException>(() => CreateFilter().Apply(InvoiceXml, Invoices, "iki.sekiz"));
        }

        [TestMethod]
        public void AyniAlanFarkliVersiyonlarlaKayitliysa_HataVerir()
        {
            Assert.ThrowsException<LogoException>(() => new LogoFieldVersionFilter(b => b
                .Object(LogoObjectType.SALES_INVOICES)
                    .Since("2.80", "INVOICE/X")
                    .Since("2.90", "INVOICE/X")));
        }

        [TestMethod]
        public void VarsayilanKatalog_Yuklenir()
        {
            Assert.IsNotNull(LogoFieldVersionFilter.Default);
        }

        [TestMethod]
        public void Adaptor_VersiyonYoksaXmlAynenGider()
        {
            var service = new LogoObjectServiceConsole(new LogoObjectServiceConfiguration { FirmNumber = "1" }, new ParameterConfiguration());
            Assert.AreSame(InvoiceXml, service.ApplyVersionFilter(InvoiceXml, Invoices));
        }
    }
}

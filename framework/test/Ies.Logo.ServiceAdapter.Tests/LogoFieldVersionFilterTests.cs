using Ies.Logo.Core;
using Ies.Logo.Core.Configuration;
using Ies.Logo.Core.Versioning;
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

        [DataTestMethod]
        [DataRow("2.40", false)]
        [DataRow("2.41.00.00", false)]
        [DataRow("2.41.00.01", false)]
        [DataRow("V2.41.00.01", false)]
        [DataRow("2.41.00.02", true)]
        [DataRow("2.42", true)]
        [DataRow(null, true)]
        public void NotInOrBelow_VerilenVersiyonDahilSilinir(string version, bool kalir)
        {
            var filter = new LogoFieldVersionFilter(b => b
                .Object(LogoObjectType.SALES_INVOICES)
                    .NotInOrBelow("2.41.00.01", "INVOICE/NEW_HEADER"));

            Assert.AreEqual(kalir, filter.Apply(InvoiceXml, Invoices, version).Contains("NEW_HEADER"));
        }

        [DataTestMethod]
        [DataRow(LogoObjectType.PURCHASE_DISPATCHES)]
        [DataRow(LogoObjectType.SALES_DISPATCHES)]
        public void VarsayilanKatalog_EskiIrsaliyedeOlmayanAlanlariSiler(LogoObjectType type)
        {
            var xml = $@"<{type}><DISPATCH DBOP=""INS""><NUMBER>~</NUMBER><DATE>23.12.2026</DATE><DOC_DATE>23.12.2026</DOC_DATE><DOC_TIME>1</DOC_TIME>" +
                "<EDESPATCH>1</EDESPATCH><EINVOICE_DRIVERNAME1>A</EINVOICE_DRIVERNAME1><EARCHIVEDETR_PLATENUM3>B</EARCHIVEDETR_PLATENUM3>" +
                "<TRANSACTIONS><TRANSACTION><MASTER_CODE>P</MASTER_CODE><VATEXCEPT_CODE>351</VATEXCEPT_CODE><SL_DETAILS><SERIAL_LOT_TRN><SL_CODE>L</SL_CODE>" +
                $"<TIBBICIHAZURTDATE>01.01.2026</TIBBICIHAZURTDATE></SERIAL_LOT_TRN></SL_DETAILS></TRANSACTION></TRANSACTIONS></DISPATCH></{type}>";

            var names = XDocument.Parse(LogoFieldVersionFilter.Default.Apply(xml, (int)type, "2.41.00.01")).Descendants().Select(e => e.Name.LocalName).ToArray();

            CollectionAssert.AreEqual(new[] { type.ToString(), "DISPATCH", "NUMBER", "DATE", "TRANSACTIONS", "TRANSACTION", "MASTER_CODE", "VATEXCEPT_CODE", "SL_DETAILS", "SERIAL_LOT_TRN", "SL_CODE" }, names);
            Assert.AreSame(xml, LogoFieldVersionFilter.Default.Apply(xml, (int)type, "2.41.00.02"));
            Assert.AreSame(xml, LogoFieldVersionFilter.Default.Apply(xml, (int)type, null));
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

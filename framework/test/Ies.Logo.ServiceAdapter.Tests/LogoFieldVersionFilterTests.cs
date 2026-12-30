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
        public void VarsayilanKatalog_EskiBankaFisindeSaatVeBordroBelgeNoSilinir()
        {
            const string xml = "<BANK_VOUCHERS><BANK_VOUCHER><TIME>1</TIME><TRANSACTIONS><TRANSACTION><TIME>2</TIME><DOC_NUMBER>B</DOC_NUMBER></TRANSACTION></TRANSACTIONS>"
                + "<ATTACHMENT_INVOICE><INVOICE><TIME>3</TIME></INVOICE></ATTACHMENT_INVOICE><ATTACHMENT_ROLL><CHQPN_ROLL><DOC_NUMBER>D</DOC_NUMBER><NUMBER>N</NUMBER></CHQPN_ROLL></ATTACHMENT_ROLL></BANK_VOUCHER></BANK_VOUCHERS>";
            const string expected = "<BANK_VOUCHERS><BANK_VOUCHER><TRANSACTIONS><TRANSACTION><DOC_NUMBER>B</DOC_NUMBER></TRANSACTION></TRANSACTIONS>"
                + "<ATTACHMENT_INVOICE><INVOICE><TIME>3</TIME></INVOICE></ATTACHMENT_INVOICE><ATTACHMENT_ROLL><CHQPN_ROLL><NUMBER>N</NUMBER></CHQPN_ROLL></ATTACHMENT_ROLL></BANK_VOUCHER></BANK_VOUCHERS>";

            Assert.AreEqual(expected, LogoFieldVersionFilter.Default.Apply(xml, (int)LogoObjectType.BANK_VOUCHERS, "2.33.00.01"));
            Assert.AreSame(xml, LogoFieldVersionFilter.Default.Apply(xml, (int)LogoObjectType.BANK_VOUCHERS, "2.90.00.00"));
        }

        [DataTestMethod]
        [DataRow(LogoObjectType.SD_TRANSACTIONS, "<R><SD_TRANSACTION><HOUR>2</HOUR><TIME>1</TIME></SD_TRANSACTION></R>", "<R><SD_TRANSACTION><HOUR>2</HOUR></SD_TRANSACTION></R>")]
        [DataRow(LogoObjectType.ARP_VOUCHERS, "<R><ARP_VOUCHER><TIME>1</TIME><TRANSACTIONS><TRANSACTION><DEBIT>5</DEBIT><AFFECT_COST>0</AFFECT_COST></TRANSACTION></TRANSACTIONS></ARP_VOUCHER></R>", "<R><ARP_VOUCHER><TIME>1</TIME><TRANSACTIONS><TRANSACTION><DEBIT>5</DEBIT></TRANSACTION></TRANSACTIONS></ARP_VOUCHER></R>")]
        [DataRow(LogoObjectType.GL_VOUCHERS, "<R><GL_VOUCHER><TRANSACTIONS><TRANSACTION><TAX_NR>1</TAX_NR><TCKNO>2</TCKNO></TRANSACTION></TRANSACTIONS></GL_VOUCHER></R>", "<R><GL_VOUCHER><TRANSACTIONS><TRANSACTION><TAX_NR>1</TAX_NR></TRANSACTION></TRANSACTIONS></GL_VOUCHER></R>")]
        [DataRow(LogoObjectType.ITEMS, "<R><ITEM><NAME3>a</NAME3><NAME4>b</NAME4></ITEM></R>", "<R><ITEM><NAME3>a</NAME3></ITEM></R>")]
        public void VarsayilanKatalog_EskiFisVeKartlardaOlmayanAlaniSiler(LogoObjectType type, string xml, string expected)
        {
            Assert.AreEqual(expected, LogoFieldVersionFilter.Default.Apply(xml, (int)type, "2.33.00.01"));
            Assert.AreSame(xml, LogoFieldVersionFilter.Default.Apply(xml, (int)type, "2.90.00.00"));
        }

        [DataTestMethod]
        [DataRow(LogoObjectType.PURCHASE_DISPATCHES, "DISPATCH/EINVOICE")]
        [DataRow(LogoObjectType.PURCHASE_DISPATCHES, "DISPATCH/EINVOICE_PROFILEID")]
        [DataRow(LogoObjectType.PURCHASE_DISPATCHES, "DISPATCH/EINVOICE_TYPE")]
        [DataRow(LogoObjectType.SALES_DISPATCHES, "DISPATCH/EINVOICE")]
        [DataRow(LogoObjectType.SALES_DISPATCHES, "DISPATCH/EINVOICE_PROFILEID")]
        [DataRow(LogoObjectType.SALES_DISPATCHES, "DISPATCH/EINVOICE_TYPE")]
        [DataRow(LogoObjectType.PURCHASE_INVOICES, "INVOICE/EARCHIVEDETR_INSTEADOFDESP")]
        [DataRow(LogoObjectType.PURCHASE_INVOICES, "INVOICE/EINSTEAD_OF_DISPATCH")]
        [DataRow(LogoObjectType.PURCHASE_INVOICES, "INVOICE/TRANSACTIONS/TRANSACTION/SL_DETAILS/SERIAL_LOT_TRN/TIBBICIHAZURTDATE")]
        [DataRow(LogoObjectType.SALES_INVOICES, "INVOICE/EARCHIVEDETR_INSTEADOFDESP")]
        [DataRow(LogoObjectType.SALES_INVOICES, "INVOICE/EINSTEAD_OF_DISPATCH")]
        [DataRow(LogoObjectType.SALES_INVOICES, "INVOICE/TRANSACTIONS/TRANSACTION/SL_DETAILS/SERIAL_LOT_TRN/TIBBICIHAZURTDATE")]
        [DataRow(LogoObjectType.MATERIAL_SLIPS, "SLIP/TRANSACTIONS/TRANSACTION/SL_DETAILS/SERIAL_LOT_TRN/TIBBICIHAZURTDATE")]
        [DataRow(LogoObjectType.ITEMS, "ITEM/QPROD_UNITCODE")]
        [DataRow(LogoObjectType.ITEM_PURCHASE_PRICE, "PRICE_RECORD/PROJECT_CODE")]
        [DataRow(LogoObjectType.ITEM_PURCHASE_PRICE, "PRICE_RECORD/TRANS_SPE_CODE")]
        [DataRow(LogoObjectType.SERVICE_PURCHASE_PRICE, "PRICE_RECORD/PROJECT_CODE")]
        [DataRow(LogoObjectType.SERVICE_PURCHASE_PRICE, "PRICE_RECORD/TRANS_SPE_CODE")]
        [DataRow(LogoObjectType.ITEM_SALES_PRICE, "PRICE_RECORD/PROJECT_CODE")]
        [DataRow(LogoObjectType.ITEM_SALES_PRICE, "PRICE_RECORD/TRANS_SPE_CODE")]
        [DataRow(LogoObjectType.SERVICE_SALES_PRICE, "PRICE_RECORD/PROJECT_CODE")]
        [DataRow(LogoObjectType.SERVICE_SALES_PRICE, "PRICE_RECORD/TRANS_SPE_CODE")]
        [DataRow(LogoObjectType.OHP_ACCOUNTS, "OHP_ACCOUNT/AUXIL_CODE2")]
        [DataRow(LogoObjectType.OHP_ACCOUNTS, "OHP_ACCOUNT/AUXIL_CODE3")]
        [DataRow(LogoObjectType.OHP_ACCOUNTS, "OHP_ACCOUNT/AUXIL_CODE4")]
        [DataRow(LogoObjectType.OHP_ACCOUNTS, "OHP_ACCOUNT/AUXIL_CODE5")]
        [DataRow(LogoObjectType.BANK_VOUCHERS, "BANK_VOUCHER/GUID")]
        [DataRow(LogoObjectType.BANK_VOUCHERS, "BANK_VOUCHER/TRANSACTIONS/TRANSACTION/GUID")]
        [DataRow(LogoObjectType.BANK_VOUCHERS, "BANK_VOUCHER/ATTACHMENT_ROLL/CHQPN_ROLL/GUID")]
        [DataRow(LogoObjectType.BANK_VOUCHERS, "BANK_VOUCHER/ATTACHMENT_ROLL/CHQPN_ROLL/TRANSACTIONS/TRANSACTION/GUID")]
        [DataRow(LogoObjectType.BANK_VOUCHERS, "BANK_VOUCHER/ATTACHMENT_ROLL/CHQPN_ROLL/TRANSACTIONS/TRANSACTION/TRADING_GRP")]
        [DataRow(LogoObjectType.BANK_VOUCHERS, "BANK_VOUCHER/ATTACHMENT_ROLL/CHQPN_ROLL/TRANSACTIONS/TRANSACTION/GUARANTOR2")]
        [DataRow(LogoObjectType.BANK_VOUCHERS, "BANK_VOUCHER/ATTACHMENT_ROLL/CHQPN_ROLL/BANK_TRANSACTIONS/TRANSACTION/GUID")]
        [DataRow(LogoObjectType.BANK_VOUCHERS, "BANK_VOUCHER/ATTACHMENT_ROLL/CHQPN_ROLL/BANK_TRANSACTIONS/TRANSACTION/TIME")]
        [DataRow(LogoObjectType.CQPN_ROLLS, "CHQPN_ROLL/GUID")]
        [DataRow(LogoObjectType.CQPN_ROLLS, "CHQPN_ROLL/TRANSACTIONS/TRANSACTION/GUID")]
        [DataRow(LogoObjectType.CQPN_ROLLS, "CHQPN_ROLL/TRANSACTIONS/TRANSACTION/TRADING_GRP")]
        [DataRow(LogoObjectType.CQPN_ROLLS, "CHQPN_ROLL/TRANSACTIONS/TRANSACTION/GUARANTOR2")]
        [DataRow(LogoObjectType.CQPN_ROLLS, "CHQPN_ROLL/BANK_TRANSACTIONS/TRANSACTION/GUID")]
        [DataRow(LogoObjectType.CQPN_ROLLS, "CHQPN_ROLL/BANK_TRANSACTIONS/TRANSACTION/TIME")]
        [DataRow(LogoObjectType.SD_TRANSACTIONS, "SD_TRANSACTION/ATTACHMENT_BANK/TRANSACTION/TIME")]
        [DataRow(LogoObjectType.SD_TRANSACTIONS, "SD_TRANSACTION/ATTACHMENT_BANK/TRANSACTION/GUID")]
        [DataRow(LogoObjectType.SD_TRANSACTIONS, "SD_TRANSACTION/ATTACHMENT_ARP/TRANSACTION/AFFECT_COST")]
        [DataRow(LogoObjectType.ARP_VOUCHERS, "ARP_VOUCHER/GUID")]
        [DataRow(LogoObjectType.GL_VOUCHERS, "GL_VOUCHER/TRANSACTIONS/TRANSACTION/AUXIL_CODE2")]
        [DataRow(LogoObjectType.QPRODUCTIONS, "QPRODUCTION/TRANSACTIONS/TRANSACTION/COMP_TYPE")]
        [DataRow(LogoObjectType.SD_TRANSACTIONS, "SD_TRANSACTION/ATTACHMENT_INVOICE/INVOICE/EARCHIVEDETR_INSTEADOFDESP")]
        [DataRow(LogoObjectType.SD_TRANSACTIONS, "SD_TRANSACTION/ATTACHMENT_INVOICE/INVOICE/EINSTEAD_OF_DISPATCH")]
        [DataRow(LogoObjectType.SPE_CODES, "CODES/DEFINITION2")]
        [DataRow(LogoObjectType.SPE_CODES, "CODES/DEFINITION3")]
        public void VarsayilanKatalog_Yalniz233VeAltindaOlmayanAlaniSiler(LogoObjectType type, string path)
        {
            var segments = path.Split('/');
            var xml = segments.Reverse().Aggregate("1", (icerik, ad) => ad == segments.Last() ? $"<KALAN>1</KALAN><{ad}>{icerik}</{ad}>" : $"<{ad}>{icerik}</{ad}>");
            xml = $"<R>{xml}</R>";
            var expected = xml.Replace($"<{segments.Last()}>1</{segments.Last()}>", "");

            Assert.AreEqual(expected, LogoFieldVersionFilter.Default.Apply(xml, (int)type, "2.33.00.01"));
            Assert.AreSame(xml, LogoFieldVersionFilter.Default.Apply(xml, (int)type, "2.33.00.02"));
        }

        [DataTestMethod]
        [DataRow(LogoObjectType.PURCHASE_DISPATCHES, "DISPATCH/NOTES5")]
        [DataRow(LogoObjectType.PURCHASE_DISPATCHES, "DISPATCH/NOTES6")]
        [DataRow(LogoObjectType.SALES_DISPATCHES, "DISPATCH/NOTES5")]
        [DataRow(LogoObjectType.SALES_DISPATCHES, "DISPATCH/NOTES6")]
        [DataRow(LogoObjectType.PURCHASE_INVOICES, "INVOICE/NOTES5")]
        [DataRow(LogoObjectType.PURCHASE_INVOICES, "INVOICE/NOTES6")]
        [DataRow(LogoObjectType.SALES_INVOICES, "INVOICE/NOTES5")]
        [DataRow(LogoObjectType.SALES_INVOICES, "INVOICE/NOTES6")]
        [DataRow(LogoObjectType.SALES_INVOICES, "INVOICE/DISPATCHES/DISPATCH/NOTES5")]
        [DataRow(LogoObjectType.SALES_INVOICES, "INVOICE/DISPATCHES/DISPATCH/NOTES6")]
        [DataRow(LogoObjectType.SD_TRANSACTIONS, "SD_TRANSACTION/ATTACHMENT_INVOICE/INVOICE/NOTES5")]
        [DataRow(LogoObjectType.SD_TRANSACTIONS, "SD_TRANSACTION/ATTACHMENT_INVOICE/INVOICE/NOTES6")]
        public void VarsayilanKatalog_241VeAltindaBesinciVeAltinciNotSilinir(LogoObjectType type, string path)
        {
            var segments = path.Split('/');
            var xml = "<R>" + string.Concat(segments.Select(s => $"<{s}>")) + "x" + string.Concat(segments.Reverse().Select(s => $"</{s}>")) + "</R>";

            Assert.IsFalse(LogoFieldVersionFilter.Default.Apply(xml, (int)type, "2.41.00.01").Contains($"<{segments.Last()}>"));
            Assert.AreSame(xml, LogoFieldVersionFilter.Default.Apply(xml, (int)type, "2.41.00.02"));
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

using Ies.Logo.DataType.Infrastructure;
using Ies.Logo.DataType.PriceCards.ItemSale;
using Ies.Logo.DataType.PriceCards.ServicePurchase;
using Ies.Logo.DataType.PriceCards.ServiceSale;
using Ies.Logo.DataType.Xml;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Ies.Logo.DataType.PriceCards
{
    [TestClass]
    public class PriceCardTests
    {
        [TestMethod]
        public void ItemSalePriceSerialize()
        {
            var xml = new ItemSalePrice
            {
                Dbop = Dbop.INS,
                Code = "FK-1",
                ItemCode = "M-1",
                Active = 0,
                PaymentCode = "PESIN",
                LeadTime = 3,
                ShipmentType = "2",
                AuthCode = "Y",
                TradingGroup = "T",
                GroupCode = "G",
                ProjectCode = "P",
                TransSpeCode = "H",
                ArpTradingGroup = "CT",
                ArpAuthCode = "CY"
            }.Serialize(false);

            StringAssert.StartsWith(xml.Replace("\r", string.Empty), "<?xml version=\"1.0\" encoding=\"ISO-8859-9\"?>\n<ITEM_SALES_PRICE>\n  <PRICE_RECORD DBOP=\"INS\">");
            foreach (var tag in new[] { "<CARD_CODE>FK-1</CARD_CODE>", "<OWNER_CODE>M-1</OWNER_CODE>", "<ACTIVE>0</ACTIVE>", "<PAYMENT_CODE>PESIN</PAYMENT_CODE>", "<LEAD_TIME>3</LEAD_TIME>", "<SHIPMENT_TYPE>2</SHIPMENT_TYPE>", "<CYPH_CODE>Y</CYPH_CODE>", "<TRADING_GRP>T</TRADING_GRP>", "<GRPCODE>G</GRPCODE>", "<PROJECT_CODE>P</PROJECT_CODE>", "<TRANS_SPE_CODE>H</TRANS_SPE_CODE>", "<ARP_TRDGRP>CT</ARP_TRDGRP>", "<ARP_CYPHCODE>CY</ARP_CYPHCODE>" })
                StringAssert.Contains(xml, tag);
        }

        [TestMethod]
        public void ServicePriceSerialize()
        {
            string xml = @"<?xml version=""1.0"" encoding=""ISO-8859-9""?>
<SERVICE_SALES_PRICE>
  <PRICE_RECORD DBOP=""INS"">
    <CARD_CODE>FK-2</CARD_CODE>
    <PRICE>120</PRICE>
    <VAT_INCL>0</VAT_INCL>
    <PROJECT_CODE>P</PROJECT_CODE>
    <OWNER_CODE>H-1</OWNER_CODE>
  </PRICE_RECORD>
</SERVICE_SALES_PRICE>";

            var sale = new ServiceSalePrice { Dbop = Dbop.INS, Code = "FK-2", ServiceCode = "H-1", Price = 120, ProjectCode = "P" }.Serialize(false);
            Assert.AreEqual(xml.Replace("\r", string.Empty).Replace("\n", " "), sale.Replace("\r", string.Empty).Replace("\n", " "));

            var purchase = new ServicePurchasePrice { Dbop = Dbop.INS, Code = "FK-3", ServiceCode = "H-1" }.Serialize(false);
            StringAssert.Contains(purchase, "<SERVICE_PURCHASE_PRICE>");
            StringAssert.Contains(purchase, "<OWNER_CODE>H-1</OWNER_CODE>");
        }
    }
}

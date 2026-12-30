using Ies.Logo.Core;
using Ies.Logo.DataType.Invoices;
using Ies.Logo.DataType.Xml;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace Ies.Logo.DataType.Dispatches
{
    [TestClass]
    public class DispatchTests
    {
        [DataTestMethod]
        [DataRow(30, null, LogoObjectType.SALES_DISPATCHES)]
        [DataRow(30, true, LogoObjectType.SALES_DISPATCHES)]
        [DataRow(30, false, LogoObjectType.PURCHASE_DISPATCHES)]
        [DataRow(35, null, LogoObjectType.PURCHASE_DISPATCHES)]
        [DataRow(35, true, LogoObjectType.SALES_DISPATCHES)]
        [DataRow(35, false, LogoObjectType.PURCHASE_DISPATCHES)]
        public void CustomTypeUsesIsSales(int type, bool? isSales, LogoObjectType expected)
        {
            var dispatch = new Dispatch { Type = (DispatchType)type, IsSales = isSales };

            Assert.AreEqual(expected, dispatch.GetRootElementName());
        }

        [DataTestMethod]
        [DataRow(1, LogoObjectType.PURCHASE_DISPATCHES)]
        [DataRow(5, LogoObjectType.PURCHASE_DISPATCHES)]
        [DataRow(6, LogoObjectType.PURCHASE_DISPATCHES)]
        [DataRow(10, LogoObjectType.PURCHASE_DISPATCHES)]
        [DataRow(2, LogoObjectType.SALES_DISPATCHES)]
        [DataRow(3, LogoObjectType.SALES_DISPATCHES)]
        [DataRow(4, LogoObjectType.SALES_DISPATCHES)]
        [DataRow(7, LogoObjectType.SALES_DISPATCHES)]
        [DataRow(8, LogoObjectType.SALES_DISPATCHES)]
        [DataRow(9, LogoObjectType.SALES_DISPATCHES)]
        public void StandardTypeIgnoresIsSales(int type, LogoObjectType expected)
        {
            foreach (var isSales in new bool?[] { null, true, false })
                Assert.AreEqual(expected, new Dispatch { Type = (DispatchType)type, IsSales = isSales }.GetRootElementName());
        }

        [TestMethod]
        public void IsSalesIsNotSerialized()
        {
            var dispatch = new Dispatch { Number = "~", Type = (DispatchType)30, IsSales = false };
            var xml = dispatch.Serialize(false);
            var invoiceXml = new Invoice { Dispatches = new List<Dispatch> { dispatch } }.Serialize(false);

            StringAssert.Contains(xml, "<PURCHASE_DISPATCHES>");
            StringAssert.Contains(xml, "<TYPE>30</TYPE>");
            Assert.IsFalse(xml.Contains("IsSales"));
            StringAssert.Contains(invoiceXml, "<DISPATCH");
            Assert.IsFalse(invoiceXml.Contains("IsSales"));
        }

        [TestMethod]
        public void FifthAndSixthNotesAreSerializedOnlyWhenSet()
        {
            StringAssert.Contains(Regex.Replace(new Dispatch { Type = (DispatchType)8, Notes5 = "a", Notes6 = "b" }.Serialize(false), @">\s+<", "><"), "<NOTES5>a</NOTES5><NOTES6>b</NOTES6>");
            StringAssert.Contains(Regex.Replace(new Invoice { Type = (InvoiceType)8, Notes5 = "a", Notes6 = "b" }.Serialize(false), @">\s+<", "><"), "<NOTES5>a</NOTES5><NOTES6>b</NOTES6>");

            Assert.IsFalse(new Dispatch { Type = (DispatchType)8 }.Serialize(false).Contains("NOTES5"));
            Assert.IsFalse(new Invoice { Type = (InvoiceType)8 }.Serialize(false).Contains("NOTES5"));
        }

        [TestMethod]
        public void NamesFollowLogoDefinitionCasing()
        {
            StringAssert.Contains(new Dispatch { Type = (DispatchType)8, ExchinfoTotalExAddTax = 1 }.Serialize(false), "<EXCHINFO_TOTAL_EX_ADD_tAX>");
            StringAssert.Contains(new MaterialSlips.Slip { Type = 12, DemandPeggings = new List<DemandPeggings.DemandPegging> { new DemandPeggings.DemandPegging { Projectref = 1 } } }.Serialize(false), "<PrOJECTREF>");
        }
    }
}

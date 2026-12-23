using ExtendedXmlSerializer;
using ExtendedXmlSerializer.Configuration;
using Ies.Logo.DataType.Xml;

namespace Ies.Logo.DataType.PriceCards
{
    public static class PriceRecordConfiguration
    {
        public static void Configure<T>(ITypeConfiguration<T> typeConfigurations) where T : PriceRecord
        {
            typeConfigurations.Configure();
            typeConfigurations.Name("PRICE_RECORD");

            typeConfigurations
                .Member(m => m.Code).Name("CARD_CODE")
                .Member(m => m.ClientCode).Name("ARP_CODE")
                .Member(m => m.Price).Name("PRICE")
                .Member(m => m.UnitCode).Name("UNIT_CODE")
                .Member(m => m.VatIncluded).Name("VAT_INCL")
                .Member(m => m.StartDate).Name("DATE_STARTED")
                .Member(m => m.EndDate).Name("DATE_ENDED")
                .Member(m => m.UnitConvert).Name("UNIT_CONVERT")
                .Member(m => m.StartTime).Name("BEG_TIME")
                .Member(m => m.EndTime).Name("END_TIME")
                .Member(m => m.Definition).Name("DEFINITION")
                .Member(m => m.Branch).Name("BRANCH")
                .Member(m => m.AllDivision).Name("ALL_DIVISIONS")
                .Member(m => m.Divisions).Name("DIVISION_LIST")
                .Member(m => m.Currency).Name("CURRENCY")
                .Member(m => m.OrderNr).Name("ORDER_NR")
                .Member(m => m.Priority).Name("PRIORITY")
                .Member(m => m.ArpAuxCode).Name("ARP_AUXCODE")
                .Member(m => m.ArpAuxCode2).Name("ARP_AUXCODE2")
                .Member(m => m.ArpAuxCode3).Name("ARP_AUXCODE3")
                .Member(m => m.ArpAuxCode4).Name("ARP_AUXCODE4")
                .Member(m => m.ArpAuxCode5).Name("ARP_AUXCODE5")
                .Member(m => m.Active).Name("ACTIVE")
                .Member(m => m.PaymentCode).Name("PAYMENT_CODE")
                .Member(m => m.LeadTime).Name("LEAD_TIME")
                .Member(m => m.ShipmentType).Name("SHIPMENT_TYPE")
                .Member(m => m.AuthCode).Name("CYPH_CODE")
                .Member(m => m.TradingGroup).Name("TRADING_GRP")
                .Member(m => m.GroupCode).Name("GRPCODE")
                .Member(m => m.ProjectCode).Name("PROJECT_CODE")
                .Member(m => m.TransSpeCode).Name("TRANS_SPE_CODE")
                .Member(m => m.ArpTradingGroup).Name("ARP_TRDGRP")
                .Member(m => m.ArpAuthCode).Name("ARP_CYPHCODE");
        }
    }
}

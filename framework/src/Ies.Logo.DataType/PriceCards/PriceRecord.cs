using Ies.Logo.DataType.AggregateRoot;
using Ies.Logo.DataType.PriceCards.Divisions;
using System;
using System.Collections.Generic;

namespace Ies.Logo.DataType.PriceCards
{
    /// <summary>
    /// Malzeme ve hizmet alış / satış fiyat kartlarının ortak alanları (PRICE_RECORD). Kartın sahibi (OWNER_CODE) alt sınıftadır.
    /// </summary>
    [Serializable]
    public abstract class PriceRecord : AuditedAggregateRoot
    {
        public virtual string Code { get; set; }
        public virtual string ClientCode { get; set; }
        public virtual decimal? Price { get; set; }
        public virtual string UnitCode { get; set; }
        public virtual short VatIncluded { get; set; }
        public virtual DateTime? StartDate { get; set; }
        public virtual DateTime? EndDate { get; set; }
        public virtual short? UnitConvert { get; set; }
        public virtual int? StartTime { get; set; }
        public virtual int? EndTime { get; set; }
        public virtual string Definition { get; set; }
        public virtual short? Active { get; set; }
        public virtual short? Branch { get; set; }
        public virtual short? AllDivision { get; set; }
        public virtual int? Currency { get; set; }
        public virtual int? OrderNr { get; set; }
        public virtual int? Priority { get; set; }
        public virtual string ArpAuxCode { get; set; }
        public virtual string ArpAuxCode2 { get; set; }
        public virtual string ArpAuxCode3 { get; set; }
        public virtual string ArpAuxCode4 { get; set; }
        public virtual string ArpAuxCode5 { get; set; }
        public virtual string PaymentCode { get; set; }
        public virtual int? LeadTime { get; set; }
        public virtual string ShipmentType { get; set; }
        public virtual string AuthCode { get; set; }
        public virtual string TradingGroup { get; set; }
        public virtual string GroupCode { get; set; }
        public virtual string ProjectCode { get; set; }
        public virtual string TransSpeCode { get; set; }
        public virtual string ArpTradingGroup { get; set; }
        public virtual string ArpAuthCode { get; set; }
        #region SubClasses
        public virtual List<DivisionStr> Divisions { get; set; }
        #endregion
    }
}

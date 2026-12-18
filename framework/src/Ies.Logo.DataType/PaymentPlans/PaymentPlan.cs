using System;
using System.Collections.Generic;
using Ies.Logo.Core;
using Ies.Logo.DataType.AggregateRoot;
using Ies.Logo.DataType.Infrastructure;

namespace Ies.Logo.DataType.PaymentPlans
{
    [Serializable]
    public class PaymentPlan : AuditedAggregateRoot, IRecordStatus, ISpecialCode, IDataSiteId, IDataNo
    {
        public static LogoObjectType XmlRoot => LogoObjectType.PAYMENT_PLANS;

        public string DataNumber { get => Code; set => Code = value; }
        public virtual string Code { get; set; }
        public virtual string Description { get; set; }
        public virtual Nullable<decimal> EarlyIntrate { get; set; }
        public virtual Nullable<decimal> LateIntrate { get; set; }
        public virtual Nullable<int> Counter { get; set; }
        public virtual Nullable<short> WorkDays { get; set; }
        public virtual string PpGroupCode { get; set; }
        public virtual string CrdcardCode { get; set; }
        public virtual Nullable<int> PpGroupRef { get; set; }
        public virtual string GlobalCode { get; set; }
        public virtual Nullable<short> SeperateDays { get; set; }
        public virtual Nullable<short> LastDayMonth { get; set; }

        #region Implementation
        public virtual Nullable<short> RecordStatus { get; set; }
        public virtual string AuthCode { get; set; }
        public virtual string AuxilCode { get; set; }
        public virtual Nullable<int> DataSiteId { get; set; }
        #endregion

        #region SubClasses
        public virtual List<Term> PaymentTerms { get; set; }
        [Obsolete("Logo DISCLIST'i plan seviyesinde değil her TERM içinde bekler; Term.DiscList kullanın.")]
        public virtual List<DiscPayln> DiscList { get; set; }
        #endregion
    }
}

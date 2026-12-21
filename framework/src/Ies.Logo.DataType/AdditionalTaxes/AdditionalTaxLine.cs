using System;
using Ies.Logo.DataType.Infrastructure;

namespace Ies.Logo.DataType.AdditionalTaxes
{
    [Serializable]
    public class AdditionalTaxLine : ILogo, IDataReference, IDataSiteId
    {
        public virtual Nullable<DateTime> BegDate { get; set; }
        public virtual Nullable<int> TaxType { get; set; }
        public virtual Nullable<decimal> Rate { get; set; }
        public virtual Nullable<decimal> Amount { get; set; }
        public virtual Nullable<int> UnitType { get; set; }
        public virtual string TaxTypeStr { get; set; }
        public virtual string UTypeStr { get; set; }
        public virtual string UnitSetCode { get; set; }
        public virtual string UnitCode { get; set; }
        public virtual Nullable<decimal> DiscAmnt { get; set; }
        public virtual Nullable<decimal> ExceptRate { get; set; }
        public virtual Nullable<decimal> ExceptAmount { get; set; }
        public virtual Nullable<decimal> CollectRate { get; set; }
        public virtual Nullable<decimal> CollectAmount { get; set; }
        public virtual string FicheSpeCode { get; set; }
        public virtual string TransSpeCode1 { get; set; }
        public virtual string TransSpeCode2 { get; set; }

        #region Implementation
        public virtual Nullable<int> DataReference { get; set; }
        public virtual Nullable<int> InternalReference { get; set; }
        public virtual Nullable<int> DataSiteId { get; set; }
        #endregion
    }
}

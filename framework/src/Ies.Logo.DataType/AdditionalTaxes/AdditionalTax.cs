using System;
using System.Collections.Generic;
using Ies.Logo.Core;
using Ies.Logo.DataType.AggregateRoot;
using Ies.Logo.DataType.Infrastructure;

namespace Ies.Logo.DataType.AdditionalTaxes
{
    /// <summary>
    /// Ek vergi kartı (Logo doAddTax, tip 86). Logo bu kartı NOXMLCLASS_86 köküyle döndürür ve aynı kökle kabul eder.
    /// </summary>
    [Serializable]
    public class AdditionalTax : AuditedAggregateRoot, IDataSiteId, IDataNo
    {
        public string DataNumber { get => TaxCode; set => TaxCode = value; }
        public virtual string TaxGroupId { get; set; }
        public virtual string TaxCode { get; set; }
        public virtual string TaxName { get; set; }
        public virtual Nullable<int> AddToCost { get; set; }
        public virtual Nullable<short> MultiAddTax { get; set; }
        public virtual Nullable<int> MultiOrderNr { get; set; }
        public virtual Nullable<decimal> InfoDiscAmnt { get; set; }
        public virtual Nullable<short> EffectVat { get; set; }
        public virtual string GlobalCode { get; set; }
        public virtual Nullable<short> InlineNet { get; set; }

        #region Implementation
        public virtual Nullable<int> DataSiteId { get; set; }
        #endregion

        #region SubClasses
        public virtual List<AdditionalTaxLine> Lines { get; set; }
        #endregion

        public override LogoObjectType GetRootElementName() => LogoObjectType.NOXMLCLASS_86;
    }
}

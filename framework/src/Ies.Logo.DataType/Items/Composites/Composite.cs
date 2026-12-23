using System;
using Ies.Logo.DataType.Infrastructure;

namespace Ies.Logo.DataType.Items
{
    [Serializable]
    public class Composite : ILogo, IInternalReference
    {
        public virtual string Code { get; set; }
        public virtual Nullable<decimal> Quantity { get; set; }
        public virtual Nullable<decimal> Price { get; set; }
        public virtual Nullable<decimal> SharePerc { get; set; }
        public virtual string VariantCode { get; set; }
        public virtual Nullable<int> AltItemUse { get; set; }
        public virtual Nullable<decimal> GrossUInfo1 { get; set; }
        public virtual Nullable<decimal> GrossUInfo2 { get; set; }
        public virtual Nullable<decimal> UnitConv1 { get; set; }
        public virtual Nullable<decimal> UnitConv2 { get; set; }
        public virtual Nullable<decimal> UnitConv3 { get; set; }
        public virtual Nullable<decimal> UnitConv4 { get; set; }
        public virtual Nullable<decimal> UnitConv5 { get; set; }
        public virtual Nullable<decimal> UnitConv6 { get; set; }
        public virtual Nullable<decimal> UnitConv7 { get; set; }
        public virtual Nullable<decimal> UnitConv8 { get; set; }

        #region Implementation
        public virtual Nullable<int> InternalReference { get; set; }
        #endregion
    }
}

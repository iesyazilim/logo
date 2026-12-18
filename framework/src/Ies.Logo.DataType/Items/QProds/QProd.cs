using System;
using Ies.Logo.DataType.Infrastructure;

namespace Ies.Logo.DataType.Items
{
    [Serializable]
    public class QProd : ILogo, ISourceIndex, IDepartment, IInternalReference
    {
        public virtual Nullable<decimal> Amnt { get; set; }
        public virtual Nullable<decimal> Price { get; set; }
        public virtual Nullable<decimal> Perc { get; set; }
        public virtual Nullable<int> LineNo { get; set; }
        public virtual Nullable<decimal> LostFactor { get; set; }
        public virtual ItemCardType CardType { get; set; }
        public virtual string Scode { get; set; }
        public virtual string Sdef { get; set; }
        public virtual string Uedit { get; set; }
        public virtual string Uunit { get; set; }
        public virtual Nullable<int> AltItemUse { get; set; }
        public virtual string ArpCode { get; set; }
        public virtual Nullable<short> CompType { get; set; }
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
        public virtual Nullable<short> SourceIndex { get; set; }
        public virtual Nullable<short> Department { get; set; }
        public virtual Nullable<int> InternalReference { get; set; }
        #endregion
    }
}

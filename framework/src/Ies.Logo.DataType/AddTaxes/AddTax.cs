using System;
using Ies.Logo.DataType.Infrastructure;

namespace Ies.Logo.DataType.AddTaxes
{
    [Serializable]
    public class AddTax : ILogo, IInternalReference
    {
        public virtual string AddTaxCode { get; set; }
        public virtual string AddTaxDef { get; set; }
        public virtual Nullable<short> EffectKdv { get; set; }
        public virtual Nullable<short> InlineNet { get; set; }
        public virtual Nullable<int> OrderNumber { get; set; }

        #region Implementation
        public virtual Nullable<int> InternalReference { get; set; }
        #endregion
    }
}

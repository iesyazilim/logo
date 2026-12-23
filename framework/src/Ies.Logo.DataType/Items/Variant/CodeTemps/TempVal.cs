using System;
using Ies.Logo.DataType.Infrastructure;

namespace Ies.Logo.DataType.Items
{
    [Serializable]
    public class TempVal : ILogo, IInternalReference
    {
        public virtual string CharValCode { get; set; }
        public virtual string CharAbbrev { get; set; }
        public virtual Nullable<int> ValChecked { get; set; }

        #region Implementation
        public virtual Nullable<int> InternalReference { get; set; }
        #endregion
    }
}

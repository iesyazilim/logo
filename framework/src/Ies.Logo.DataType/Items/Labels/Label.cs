using System;
using Ies.Logo.DataType.Infrastructure;

namespace Ies.Logo.DataType.Items
{
    [Serializable]
    public class Label : ILogo, IInternalReference
    {
        public virtual string Name { get; set; }
        public virtual string Definition { get; set; }
        public virtual Nullable<short> UserType { get; set; }

        #region Implementation
        public virtual Nullable<int> InternalReference { get; set; }
        #endregion
    }
}

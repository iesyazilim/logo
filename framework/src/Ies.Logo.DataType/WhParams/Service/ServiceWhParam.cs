using Ies.Logo.DataType.Infrastructure;
using System;

namespace Ies.Logo.DataType.WhParams
{
    [Serializable]
    public class ServiceWhParam : WhParam, IInternalReference
    {
        public virtual Nullable<int> LeadTime { get; set; }

        #region Implementation
        public virtual Nullable<int> InternalReference { get; set; }
        #endregion
    }
}

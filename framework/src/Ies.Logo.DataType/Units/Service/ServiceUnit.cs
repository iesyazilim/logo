using Ies.Logo.DataType.Infrastructure;
using System;

namespace Ies.Logo.DataType.Units
{
    [Serializable]
    public class ServiceUnit : Unit, IInternalReference
    {
        
        public Nullable<int> Priority { get; set; }

        #region Implementation
        public virtual Nullable<int> InternalReference { get; set; }
    
        #endregion

        #region SubClasses

        #endregion
    }
}

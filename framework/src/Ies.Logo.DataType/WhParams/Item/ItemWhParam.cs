using System;
using Ies.Logo.DataType.Infrastructure;

namespace Ies.Logo.DataType.WhParams
{
    [Serializable]
    public class ItemWhParam : WhParam, IInternalReference
    {
        public virtual Nullable<decimal> MinLevel { get; set; }
        public virtual Nullable<decimal> MaxLevel { get; set; }
        public virtual Nullable<decimal> SafetyLevel { get; set; }
        public virtual string LocationCode { get; set; }
        public virtual Nullable<DateTime> PeriodCloseDate { get; set; }
        public virtual Nullable<int> AbcCode { get; set; }
        public virtual Nullable<short> IOFlag { get; set; }
        public virtual Nullable<short> MinLevelFlag { get; set; }
        public virtual Nullable<short> MaxLevelFlag { get; set; }
        public virtual Nullable<short> SafetyLevelFlag { get; set; }
        public virtual Nullable<short> BackOrderFlag { get; set; }
        public virtual Nullable<short> OutFlag { get; set; }
        [Obsolete("Logo bu alanı WH_PARAM değil FACTORY_PARAM içinde bekler; FactoryParam.Clas kullanın.")]
        public virtual Nullable<short> Clas { get; set; }
        [Obsolete("Logo bu alanı WH_PARAM değil FACTORY_PARAM içinde bekler; FactoryParam.DominantCode kullanın.")]
        public virtual string DominantCode { get; set; }
        [Obsolete("Logo bu alanı WH_PARAM değil FACTORY_PARAM içinde bekler; FactoryParam.DominantFlag kullanın.")]
        public virtual Nullable<short> DominantFlag { get; set; }
        [Obsolete("Logo bu alanı WH_PARAM değil FACTORY_PARAM içinde bekler; FactoryParam.ProcureInven kullanın.")]
        public virtual Nullable<int> ProcureInven { get; set; }

        #region Implementation
        public virtual Nullable<int> InternalReference { get; set; }
        #endregion
    }
}

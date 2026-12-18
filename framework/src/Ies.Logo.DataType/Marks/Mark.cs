using System;
using Ies.Logo.Core;
using Ies.Logo.DataType.AggregateRoot;
using Ies.Logo.DataType.Infrastructure;

namespace Ies.Logo.DataType.Marks
{
    [Serializable]
    public class Mark : AuditedAggregateRoot, ISpecialCode, IDataSiteId, IDataNo
    {
        public static LogoObjectType XmlRoot => LogoObjectType.MARKS;

        public string DataNumber { get => Code; set => Code = value; }
        public virtual string Code { get; set; }
        public virtual string Descr { get; set; }
        public virtual string PayerId { get; set; }

        #region Implementation
        public virtual string AuthCode { get; set; }
        public virtual string AuxilCode { get; set; }
        public virtual Nullable<int> DataSiteId { get; set; }
        #endregion
    }
}

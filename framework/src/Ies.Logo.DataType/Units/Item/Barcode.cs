using Ies.Logo.DataType.Auditing;
using System;
using Ies.Logo.DataType.Infrastructure;

namespace Ies.Logo.DataType.Units
{
    [Serializable]
    public class Barcode : ILogo, IDataReference, IGlobalId, IDataSiteId, IXmlAttribute, IAuditedObject
    {
        public virtual string BARCODE { get; set; }
        public virtual Nullable<int> Type { get; set; }
        public virtual Nullable<short> WbarcodeShift { get; set; }

        #region Implementation
        public virtual Nullable<int> DataReference { get; set; }
        public virtual Nullable<int> InternalReference { get; set; }
        public virtual string GlobalId { get; set; }
        public virtual Nullable<int> DataSiteId { get; set; }
        public virtual Nullable<int> XmlAttribute { get; set; }
        public virtual Nullable<short> CreatorId { get; set; }
        public virtual Nullable<DateTime> CreationDate { get; set; }
        public virtual Nullable<short> CreationHour { get; set; }
        public virtual Nullable<short> CreationMinute { get; set; }
        public virtual Nullable<short> CreationSecond { get; set; }
        public virtual Nullable<short> LastModifierId { get; set; }
        public virtual Nullable<DateTime> LastModificationDate { get; set; }
        public virtual Nullable<short> LastModificationHour { get; set; }
        public virtual Nullable<short> LastModificationMinute { get; set; }
        public virtual Nullable<short> LastModificationSecond { get; set; }
        #endregion
    }
}

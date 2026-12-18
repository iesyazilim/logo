using System;
using Ies.Logo.Core;
using Ies.Logo.DataType.AggregateRoot;
using Ies.Logo.DataType.Infrastructure;

namespace Ies.Logo.DataType.SafeDeposits
{
    [Serializable]
    public class SafeDeposit : AuditedAggregateRoot, IRecordStatus, IAuxilCode, IAuthCode, IGlCodes, IOhpCodes, IProjectCode, IDivision, IDataSiteId, IDataNo
    {
        public static LogoObjectType XmlRoot => LogoObjectType.SAFE_DEPOSITS;

        public string DataNumber { get => Code; set => Code = value; }
        public virtual string Code { get; set; }
        public virtual string Description { get; set; }
        public virtual string UsageNote { get; set; }
        public virtual string Address1 { get; set; }
        public virtual string Address2 { get; set; }
        public virtual Nullable<int> Ccurrency { get; set; }
        public virtual Nullable<short> CurrRateType { get; set; }
        public virtual Nullable<short> FixedCurrType { get; set; }

        #region Implementation
        public virtual Nullable<short> RecordStatus { get; set; }
        public virtual string AuxilCode { get; set; }
        public virtual string AuthCode { get; set; }
        public virtual string GlCode1 { get; set; }
        public virtual string GlCode2 { get; set; }
        public virtual string GlCode3 { get; set; }
        public virtual string GlCode4 { get; set; }
        public virtual string GlCode5 { get; set; }
        public virtual string OhpCode1 { get; set; }
        public virtual string OhpCode2 { get; set; }
        public virtual string OhpCode3 { get; set; }
        public virtual string OhpCode4 { get; set; }
        public virtual string OhpCode5 { get; set; }
        public virtual string ProjectCode { get; set; }
        public virtual Nullable<short> Division { get; set; }
        public virtual Nullable<int> DataSiteId { get; set; }
        #endregion
    }
}

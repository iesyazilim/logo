using Ies.Logo.Core;
using System;

namespace Ies.Logo.DataType.PriceCards.ServicePurchase
{
    [Serializable]
    public class ServicePurchasePrice : PriceRecord
    {
        public static LogoObjectType XmlRoot => LogoObjectType.SERVICE_PURCHASE_PRICE;
        public virtual string ServiceCode { get; set; }
    }
}

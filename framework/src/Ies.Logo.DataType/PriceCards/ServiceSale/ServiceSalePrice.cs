using Ies.Logo.Core;
using System;

namespace Ies.Logo.DataType.PriceCards.ServiceSale
{
    [Serializable]
    public class ServiceSalePrice : PriceRecord
    {
        public static LogoObjectType XmlRoot => LogoObjectType.SERVICE_SALES_PRICE;
        public virtual string ServiceCode { get; set; }
    }
}

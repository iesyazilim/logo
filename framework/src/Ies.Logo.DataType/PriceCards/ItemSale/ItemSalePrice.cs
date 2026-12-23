using Ies.Logo.Core;
using System;

namespace Ies.Logo.DataType.PriceCards.ItemSale
{
    [Serializable]
    public class ItemSalePrice : PriceRecord
    {
        public static LogoObjectType XmlRoot => LogoObjectType.ITEM_SALES_PRICE;
        public virtual string ItemCode { get; set; }
    }
}

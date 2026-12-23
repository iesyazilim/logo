using Ies.Logo.Core;
using System;

namespace Ies.Logo.DataType.PriceCards.ItemPurchase
{
    [Serializable]
    public class ItemPurchasePrice : PriceRecord
    {
        public static LogoObjectType XmlRoot => LogoObjectType.ITEM_PURCHASE_PRICE;
        public virtual string ItemCode { get; set; }
    }
}

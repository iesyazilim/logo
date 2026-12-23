using Ies.Logo.Core;

namespace Ies.Logo.ServiceAdapter.Versioning
{
    /// <summary>
    /// Logo'ya sonradan eklenen alanlar ve geldikleri versiyon. Bir alan yalnız bir kez, geldiği versiyonla yazılır;
    /// bağlantıda daha eski bir LogoVersion verilmişse alan AppendDataObject'ten önce XML'den silinir.
    ///
    /// Geldiği versiyon bilinmiyorsa, olmadığı görülen en yüksek versiyon NotInOrBelow ile yazılır.
    ///
    /// Örnek:
    ///   b.Object(LogoObjectType.SALES_INVOICES)
    ///       .Since("2.90.00.00", "INVOICE/ALAN_ADI")
    ///       .Since("2.88.00.00", "INVOICE/TRANSACTIONS/TRANSACTION/ALAN_ADI")
    ///       .NotInOrBelow("2.41.00.01", "INVOICE/BASKA_ALAN");
    ///
    /// Since("2.90.00.00"): alan 2.90.00.00'da geldi; 2.90.00.00 ve üstünde gider, altında silinir.
    /// NotInOrBelow("2.41.00.01"): alan 2.41.00.01'de yok; 2.41.00.01 ve altında silinir, üstünde gider.
    /// </summary>
    internal static class FieldVersionCatalog
    {
        public static void Register(FieldVersionBuilder b)
        {
            foreach (var dispatches in new[] { LogoObjectType.PURCHASE_DISPATCHES, LogoObjectType.SALES_DISPATCHES })
                b.Object(dispatches).NotInOrBelow("2.41.00.01",
                    "DISPATCH/DOC_DATE", "DISPATCH/DOC_TIME",
                    "DISPATCH/EDESPATCH", "DISPATCH/EDESPATCH_PROFILEID", "DISPATCH/EDESPATCH_STATUS",
                    "DISPATCH/VATEXCEPT_CODE", "DISPATCH/VATEXCEPT_REASON",
                    "DISPATCH/TRANSACTIONS/TRANSACTION/VATEXCEPT_CODE", "DISPATCH/TRANSACTIONS/TRANSACTION/VATEXCEPT_REASON",
                    "DISPATCH/EINVOICE_DRIVERNAME1", "DISPATCH/EINVOICE_DRIVERSURNAME1", "DISPATCH/EINVOICE_DRIVERTCKNO1", "DISPATCH/EINVOICE_PLATENUM1", "DISPATCH/EINVOICE_CHASSISNUM1",
                    "DISPATCH/EINVOICE_DRIVERNAME2", "DISPATCH/EINVOICE_DRIVERSURNAME2", "DISPATCH/EINVOICE_DRIVERTCKNO2", "DISPATCH/EINVOICE_PLATENUM2", "DISPATCH/EINVOICE_CHASSISNUM2",
                    "DISPATCH/EINVOICE_DRIVERNAME3", "DISPATCH/EINVOICE_DRIVERSURNAME3", "DISPATCH/EINVOICE_DRIVERTCKNO3", "DISPATCH/EINVOICE_PLATENUM3", "DISPATCH/EINVOICE_CHASSISNUM3",
                    "DISPATCH/EARCHIVEDETR_DRIVERNAME1", "DISPATCH/EARCHIVEDETR_DRIVERSURNAME1", "DISPATCH/EARCHIVEDETR_DRIVERTCKNO1", "DISPATCH/EARCHIVEDETR_PLATENUM1", "DISPATCH/EARCHIVEDETR_CHASSISNUM1",
                    "DISPATCH/EARCHIVEDETR_DRIVERNAME2", "DISPATCH/EARCHIVEDETR_DRIVERSURNAME2", "DISPATCH/EARCHIVEDETR_DRIVERTCKNO2", "DISPATCH/EARCHIVEDETR_PLATENUM2", "DISPATCH/EARCHIVEDETR_CHASSISNUM2",
                    "DISPATCH/EARCHIVEDETR_DRIVERNAME3", "DISPATCH/EARCHIVEDETR_DRIVERSURNAME3", "DISPATCH/EARCHIVEDETR_DRIVERTCKNO3", "DISPATCH/EARCHIVEDETR_PLATENUM3", "DISPATCH/EARCHIVEDETR_CHASSISNUM3",
                    "DISPATCH/TRANSACTIONS/TRANSACTION/SL_DETAILS/SERIAL_LOT_TRN/TIBBICIHAZURTDATE");

            b.Object(LogoObjectType.ITEMS).NotInOrBelow("2.41.00.01", "ITEM/QPROD_UOM");

            b.Object(LogoObjectType.QPRODUCTIONS).NotInOrBelow("2.41.00.01",
                "QPRODUCTION/NOTES1", "QPRODUCTION/NOTES2", "QPRODUCTION/NOTES3", "QPRODUCTION/NOTES4");
        }
    }
}

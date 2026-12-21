namespace Ies.Logo.ServiceAdapter.Versioning
{
    /// <summary>
    /// Logo'ya sonradan eklenen alanlar ve geldikleri versiyon. Bir alan yalnız bir kez, geldiği versiyonla yazılır;
    /// bağlantıda daha eski bir LogoVersion verilmişse alan AppendDataObject'ten önce XML'den silinir.
    ///
    /// Örnek:
    ///   b.Object(LogoObjectType.SALES_INVOICES)
    ///       .Since("2.90.00.00", "INVOICE/ALAN_ADI")
    ///       .Since("2.88.00.00", "INVOICE/TRANSACTIONS/TRANSACTION/ALAN_ADI");
    /// </summary>
    internal static class FieldVersionCatalog
    {
        public static void Register(FieldVersionBuilder b)
        {
        }
    }
}

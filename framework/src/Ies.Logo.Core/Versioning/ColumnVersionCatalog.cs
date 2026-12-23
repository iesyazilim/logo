namespace Ies.Logo.Core.Versioning
{
    /// <summary>
    /// Logo tablolarına sonradan eklenen kolonlar. XML alanlarının karşılığı FieldVersionCatalog'dadır.
    /// Bağlantıda LogoVersion verilmişse, o versiyonda olmayan kolonun yerine sorgu gönderilmeden önce varsayılan değeri yazılır.
    ///
    /// Örnek:
    ///   b.Table("STFICHE")
    ///       .Since("2.90.00.00", "0", "KOLON")
    ///       .NotInOrBelow("2.41.00.01", "''", "BASKA_KOLON");
    ///
    /// Since("2.90.00.00"): kolon 2.90.00.00'da geldi; 2.90.00.00 ve üstünde okunur, altında varsayılan yazılır.
    /// NotInOrBelow("2.41.00.01"): kolon 2.41.00.01'de yok; 2.41.00.01 ve altında varsayılan yazılır, üstünde okunur.
    /// </summary>
    internal static class ColumnVersionCatalog
    {
        public static void Register(ColumnVersionBuilder b)
        {
            b.Table("STFICHE")
                .NotInOrBelow("2.41.00.01", "{alias}.DATE_", "DOCDATE")
                .NotInOrBelow("2.41.00.01", "{alias}.FTIME", "DOCTIME")
                .NotInOrBelow("2.41.00.01", "0", "EDESPATCH")
                .NotInOrBelow("2.41.00.01", "''", "VATEXCEPTCODE", "VATEXCEPTREASON");

            b.Table("STLINE")
                .NotInOrBelow("2.41.00.01", "''", "VATEXCEPTCODE", "VATEXCEPTREASON");

            b.Table("SLTRANS")
                .NotInOrBelow("2.41.00.01", "NULL", "TIBBICIHAZURTDATE");

            b.Table("EINVOICEDET").NotInOrBelow("2.41.00.01", "''",
                "DRIVERNAME1", "DRIVERSURNAME1", "DRIVERTCKNO1", "PLATENUM1", "CHASSISNUM1",
                "DRIVERNAME2", "DRIVERSURNAME2", "DRIVERTCKNO2", "PLATENUM2", "CHASSISNUM2",
                "DRIVERNAME3", "DRIVERSURNAME3", "DRIVERTCKNO3", "PLATENUM3", "CHASSISNUM3");

            b.Table("EARCHIVEDET").NotInOrBelow("2.41.00.01", "''",
                "DRIVERNAME1", "DRIVERSURNAME1", "DRIVERTCKNO1", "PLATENUM1", "CHASSISNUM1",
                "DRIVERNAME2", "DRIVERSURNAME2", "DRIVERTCKNO2", "PLATENUM2", "CHASSISNUM2",
                "DRIVERNAME3", "DRIVERSURNAME3", "DRIVERTCKNO3", "PLATENUM3", "CHASSISNUM3");
        }
    }
}

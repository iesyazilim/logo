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
                .NotInOrBelow("2.41.00.01", "''", "VATEXCEPTCODE", "VATEXCEPTREASON", "GENEXP5", "GENEXP6")
                .NotInOrBelow("2.33.00.01", "0", "EINVOICE", "EINVOICETYP");

            b.Table("INVOICE")
                .NotInOrBelow("2.41.00.01", "''", "GENEXP5", "GENEXP6");

            b.Table("SLTRANS")
                .NotInOrBelow("2.41.00.01", "NULL", "TIBBICIHAZURTDATE");

            b.Table("BNFICHE")
                .NotInOrBelow("2.41.00.01", "0", "FTIME", "EXIMVAT");

            b.Table("BNFLINE")
                .NotInOrBelow("2.41.00.01", "''", "SPECODE2");

            b.Table("CLFLINE")
                .NotInOrBelow("2.41.00.01", "0", "AFFECTCOST");

            b.Table("CSROLL")
                .NotInOrBelow("2.41.00.01", "''", "DOCODE");

            b.Table("CSCARD")
                .NotInOrBelow("2.41.00.01", "0", "STATUS");

            b.Table("EMFICHE")
                .NotInOrBelow("2.41.00.01", "0", "PROJECTREF");

            b.Table("EMFLINE")
                .NotInOrBelow("2.41.00.01", "0", "PROJECTREF")
                .NotInOrBelow("2.41.00.01", "''", "TCKNO");

            b.Table("KSLINES")
                .NotInOrBelow("2.41.00.01", "({alias}.HOUR_*16777216+{alias}.MINUTE_*65536)", "TIME_");

            b.Table("EMCENTER")
                .NotInOrBelow("2.41.00.01", "''", "SPECODE2", "SPECODE3", "SPECODE4", "SPECODE5");

            b.Table("CLCARD")
                .NotInOrBelow("2.41.00.01", "0", "PROFILEIDDESP");

            b.Table("ITEMS")
                .NotInOrBelow("2.33.00.01", "''", "NAME4");

            b.Table("SRVCARD")
                .NotInOrBelow("2.33.00.01", "''", "DEFINITION2");

            b.Table("SPECODES")
                .NotInOrBelow("2.33.00.01", "''", "DEFINITION2", "DEFINITION3");

            b.Table("SHIPINFO")
                .NotInOrBelow("2.41.00.01", "''", "TITLE");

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

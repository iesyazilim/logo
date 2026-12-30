using Ies.Logo.Core;
using Ies.Logo.Core.Configuration;
using Ies.Logo.Core.Versioning;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Ies.Logo.ServiceAdapter
{
    [TestClass]
    public class LogoColumnVersionFilterTests
    {
        private const string Old = "2.41.00.01";
        private const string From = " FROM LG_001_01_STFICHE STF WITH(NOLOCK) LEFT JOIN LG_001_01_EINVOICEDET DET WITH(NOLOCK) ON DET.STFREF = STF.LOGICALREF LEFT JOIN LG_001_01_EARCHIVEDET AS ARC ON ARC.STFREF = STF.LOGICALREF";

        private static string Apply(string query, string version = Old) => LogoColumnVersionFilter.Default.Apply(query, version);

        [DataTestMethod]
        [DataRow("SELECT STF.EDESPATCH DispatchType", "SELECT 0 DispatchType")]
        [DataRow("SELECT ISNULL(CASE WHEN STF.EINVOICE = 2 THEN ARC.PLATENUM1 ELSE DET.PLATENUM1 END,'') P", "SELECT ISNULL(CASE WHEN STF.EINVOICE = 2 THEN '' ELSE '' END,'') P")]
        [DataRow("SELECT STF.FICHENO N,STF.EDESPATCH+1 A, CASE WHEN STF.EDESPATCH=1 THEN STF.VATEXCEPTCODE\nELSE 'x' END B", "SELECT STF.FICHENO N,0+1 A, CASE WHEN 0=1 THEN ''\nELSE 'x' END B")]
        [DataRow("SELECT dbo.LogoTimeToDatetime(ISNULL(STF.DOCDATE,''),ISNULL(STF.DOCTIME,0)) D", "SELECT dbo.LogoTimeToDatetime(ISNULL(STF.DATE_,''),ISNULL(STF.FTIME,0)) D")]
        [DataRow("SELECT stf.[edespatch] A, [STF].[EDESPATCH] B", "SELECT 0 A, 0 B")]
        public void OlmayanKolon_IfadeninNeresindeOlursaOlsunDegisir(string select, string expected)
        {
            Assert.AreEqual(expected + From, Apply(select + From));
        }

        [DataTestMethod]
        [DataRow("SELECT 'STF.EDESPATCH' A, 'it''s STF.EDESPATCH' B")]
        [DataRow("SELECT 1 A /* STF.EDESPATCH */")]
        [DataRow("SELECT EDESPATCH")]
        [DataRow("SELECT STF.EDESPATCH2 A, XSTF.EDESPATCH B, DET.EDESPATCH C")]
        public void MetinYorumAliassizVeBenzerAdlar_Degismez(string select)
        {
            Assert.AreEqual(select + From, Apply(select + From));
        }

        [DataTestMethod]
        [DataRow("SELECT STF.EDESPATCH A FROM LG_001_01_STFICHE STF UNION ALL SELECT STF.EDESPATCH A FROM #T STF")]
        [DataRow("SELECT STF.EDESPATCH A FROM (SELECT X.EDESPATCH FROM #T X) STF WHERE EXISTS (SELECT 1 FROM LG_001_01_STFICHE STF)")]
        [DataRow("SELECT CLC.EDESPATCH A FROM LG_001_CLCARD CLC")]
        public void AliasBelirsizseYaDaTabloKuralsizsa_Degismez(string query)
        {
            Assert.AreEqual(query, Apply(query));
        }

        [TestMethod]
        public void AyniTabloIkiAltSorguda_IkisiDeDegisir()
        {
            Assert.AreEqual("SELECT 0 A FROM LG_001_01_STFICHE STF UNION ALL SELECT 0 A FROM LG_001_02_STFICHE STF",
                Apply("SELECT STF.EDESPATCH A FROM LG_001_01_STFICHE STF UNION ALL SELECT STF.EDESPATCH A FROM LG_001_02_STFICHE STF"));
        }

        [DataTestMethod]
        [DataRow(null, false)]
        [DataRow(" ", false)]
        [DataRow("2.40", true)]
        [DataRow("V2.41.00.01", true)]
        [DataRow("2.41.00.02", false)]
        [DataRow("2.90", false)]
        public void Versiyon_VerilenDahilAltindaDegisir(string version, bool changed)
        {
            var query = "SELECT STF.EDESPATCH A" + From;
            Assert.AreEqual(changed ? "SELECT 0 A" + From : query, Apply(query, version));
        }

        [DataTestMethod]
        [DataRow("SELECT F(K.DATE_,K.TIME_) D FROM LG_001_01_KSLINES K", "SELECT F(K.DATE_,(K.HOUR_*16777216+K.MINUTE_*65536)) D FROM LG_001_01_KSLINES K")]
        [DataRow("SELECT I.GENEXP4 A,I.GENEXP5 B,I.GENEXP6 C FROM LG_001_01_INVOICE I", "SELECT I.GENEXP4 A,'' B,'' C FROM LG_001_01_INVOICE I")]
        [DataRow("SELECT S.GENEXP5 B,S.GENEXP6 C FROM LG_001_01_STFICHE S", "SELECT '' B,'' C FROM LG_001_01_STFICHE S")]
        [DataRow("SELECT C.CODE FROM LG_001_01_CSCARD C WHERE C.STATUS = 0", "SELECT C.CODE FROM LG_001_01_CSCARD C WHERE 0 = 0")]
        [DataRow("SELECT L.VATEXCEPTCODE A FROM LG_001_01_STLINE L", "SELECT L.VATEXCEPTCODE A FROM LG_001_01_STLINE L")]
        public void VarsayilanKatalog_SorguyuBeklenenHaleGetirir(string query, string expected)
        {
            Assert.AreEqual(expected, Apply(query));
        }

        [DataTestMethod]
        [DataRow("STFICHE", "LG_001_01_STFICHE")]
        [DataRow("STFICHE", "[dbo].[LG_001_01_STFICHE]")]
        [DataRow("ITEMS", "LG_001_ITEMS")]
        [DataRow("SLSMAN", "LG_SLSMAN")]
        [DataRow("L_CURRENCYLIST", "L_CURRENCYLIST")]
        public void TabloAdi_FirmaVeDonemOnekindenBagimsizTaninir(string table, string sqlName)
        {
            var filter = new LogoColumnVersionFilter(b => b.Table(table).NotInOrBelow(Old, "0", "X"));
            Assert.AreEqual($"SELECT 0 A FROM {sqlName} T", filter.Apply($"SELECT T.X A FROM {sqlName} T", Old));
        }

        [DataTestMethod]
        [DataRow("SELECT T.EINVOICE A FROM LG_001_01_STFICHE T", "SELECT 0 A FROM LG_001_01_STFICHE T")]
        [DataRow("SELECT T.NAME4 A FROM LG_001_ITEMS T", "SELECT '' A FROM LG_001_ITEMS T")]
        [DataRow("SELECT T.DEFINITION2 A FROM LG_001_SRVCARD T", "SELECT '' A FROM LG_001_SRVCARD T")]
        [DataRow("SELECT T.DEFINITION3 A FROM LG_001_SPECODES T", "SELECT '' A FROM LG_001_SPECODES T")]
        public void VarsayilanKatalog_233deOlmayanKolon_241deOkunur(string query, string expected)
        {
            Assert.AreEqual(expected, Apply(query, "2.33.00.01"));
            Assert.AreEqual(query, Apply(query, "2.41.00.01"));
        }

        [TestMethod]
        public void Since_GeldigiVersiyondaOkunurAltindaDegisir()
        {
            var filter = new LogoColumnVersionFilter(b => b.Table("STFICHE").Since("2.90", "0", "EDESPATCH"));
            Assert.AreEqual("SELECT 0 A" + From, filter.Apply("SELECT STF.EDESPATCH A" + From, "2.89"));
            Assert.AreEqual("SELECT STF.EDESPATCH A" + From, filter.Apply("SELECT STF.EDESPATCH A" + From, "2.90.00.00"));
        }

        [TestMethod]
        public void AyniKolonIkiKezKayitliysa_HataVerir()
        {
            Assert.ThrowsException<LogoException>(() => new LogoColumnVersionFilter(b => b.Table("STFICHE").Since("2.80", "0", "X").Since("2.90", "0", "X")));
        }

        [TestMethod]
        public void Baglanti_KendiVersiyonunuUygular()
        {
            var query = "SELECT STF.EDESPATCH A" + From;
            Assert.AreEqual("SELECT 0 A" + From, new LogoConnectionConfiguration { LogoVersion = Old }.ApplyVersionFilter(query));
            Assert.AreSame(query, new LogoConnectionConfiguration().ApplyVersionFilter(query));
        }
    }
}

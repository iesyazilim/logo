using ExtendedXmlSerializer;
using ExtendedXmlSerializer.Configuration;
using Ies.Logo.DataType.Xml;

namespace Ies.Logo.DataType.AdditionalTaxes
{
    public class AdditionalTaxLineProfile : IConfigurationProfile
    {
        public static AdditionalTaxLineProfile Default { get; } = new AdditionalTaxLineProfile();

        private AdditionalTaxLineProfile() { }

        public IConfigurationContainer Get(IConfigurationContainer parameter)
        {
            var configuration = parameter.Type<AdditionalTaxLine>();

            Configure(configuration);

            return configuration;
        }

        public static void Configure<T>(ITypeConfiguration<T> typeConfigurations) where T : AdditionalTaxLine
        {
            typeConfigurations.Configure();
            typeConfigurations.Name<T>("ADDTAX_LINES");

            typeConfigurations
                .Member(m => m.BegDate).Name("BEG_DATE")
                .Member(m => m.TaxType).Name("TAX_TYPE")
                .Member(m => m.Rate).Name("RATE")
                .Member(m => m.Amount).Name("AMOUNT")
                .Member(m => m.UnitType).Name("UNIT_TYPE")
                .Member(m => m.TaxTypeStr).Name("TAX_TYPE_STR")
                .Member(m => m.UTypeStr).Name("U_TYPE_STR")
                .Member(m => m.UnitSetCode).Name("UNIT_SET_CODE")
                .Member(m => m.UnitCode).Name("UNIT_CODE")
                .Member(m => m.DiscAmnt).Name("DISCAMNT")
                .Member(m => m.ExceptRate).Name("EXCEPTRATE")
                .Member(m => m.ExceptAmount).Name("EXCEPTAMOUNT")
                .Member(m => m.CollectRate).Name("COLLECTRATE")
                .Member(m => m.CollectAmount).Name("COLLECTAMOUNT")
                .Member(m => m.FicheSpeCode).Name("FICHE_SPE_CODE")
                .Member(m => m.TransSpeCode1).Name("TRANS_SPE_CODE1")
                .Member(m => m.TransSpeCode2).Name("TRANS_SPE_CODE2")
                ;
        }
    }
}

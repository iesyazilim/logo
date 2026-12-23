using ExtendedXmlSerializer;
using ExtendedXmlSerializer.Configuration;
using Ies.Logo.DataType.Xml;

namespace Ies.Logo.DataType.AdditionalTaxes
{
    public class AdditionalTaxProfile : IConfigurationProfile
    {
        public static AdditionalTaxProfile Default { get; } = new AdditionalTaxProfile();

        private AdditionalTaxProfile() { }

        public IConfigurationContainer Get(IConfigurationContainer parameter)
        {
            var configuration = parameter.Type<AdditionalTax>();

            Configure(configuration);

            return configuration;
        }

        public static void Configure<T>(ITypeConfiguration<T> typeConfigurations) where T : AdditionalTax
        {
            typeConfigurations.Configure();
            typeConfigurations.Name<T>("ADDTAX");

            typeConfigurations
                .Member(m => m.TaxGroupId).Name("TAX_GROUP_ID")
                .Member(m => m.TaxCode).Name("TAX_CODE")
                .Member(m => m.TaxName).Name("TAX_NAME")
                .Member(m => m.AddToCost).Name("ADD_TO_COST")
                .Member(m => m.MultiAddTax).Name("MULTI_ADD_TAX")
                .Member(m => m.MultiOrderNr).Name("MULTI_ORDER_NR")
                .Member(m => m.Lines).Name("LINES")
                .Member(m => m.InfoDiscAmnt).Name("INFO_DISCAMNT")
                .Member(m => m.EffectVat).Name("EFFECT_VAT")
                .Member(m => m.GlobalCode).Name("GLOBAL_CODE")
                .Member(m => m.InlineNet).Name("INLINE_NET")
                ;
        }
    }
}

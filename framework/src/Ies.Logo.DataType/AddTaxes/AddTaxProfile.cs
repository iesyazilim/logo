using ExtendedXmlSerializer;
using ExtendedXmlSerializer.Configuration;
using Ies.Logo.DataType.Xml;

namespace Ies.Logo.DataType.AddTaxes
{
    public class AddTaxProfile : IConfigurationProfile
    {
        public static AddTaxProfile Default { get; } = new AddTaxProfile();

        private AddTaxProfile() { }

        public IConfigurationContainer Get(IConfigurationContainer parameter)
        {
            var configuration = parameter.Type<AddTax>();

            Configure(configuration);

            return configuration;
        }

        public static void Configure<T>(ITypeConfiguration<T> typeConfigurations) where T : AddTax
        {
            typeConfigurations.Configure();
            typeConfigurations.Name<T>("ADDTAX");

            typeConfigurations
                .Member(m => m.AddTaxCode).Name("ADD_TAX_CODE")
                .Member(m => m.AddTaxDef).Name("ADD_TAX_DEF")
                .Member(m => m.EffectKdv).Name("EFFECT_KDV")
                .Member(m => m.InlineNet).Name("INLINENET")
                .Member(m => m.OrderNumber).Name("ORDER_NUMBER")
                ;
        }
    }
}

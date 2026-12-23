using ExtendedXmlSerializer;
using ExtendedXmlSerializer.Configuration;
using Ies.Logo.DataType.Xml;

namespace Ies.Logo.DataType.Items
{
    public class CompositeProfile : IConfigurationProfile
    {
        public static CompositeProfile Default { get; } = new CompositeProfile();

        private CompositeProfile() { }

        public IConfigurationContainer Get(IConfigurationContainer parameter)
        {
            var configuration = parameter.Type<Composite>();

            Configure(configuration);

            return configuration;
        }

        public static void Configure<T>(ITypeConfiguration<T> typeConfigurations) where T : Composite
        {
            typeConfigurations.Configure();
            typeConfigurations.Name<T>("COMPOSITE");

            typeConfigurations
               .Member(m => m.Code).Name("CODE")
               .Member(m => m.Quantity).Name("QUANTITY")
               .Member(m => m.Price).Name("PRICE")
               .Member(m => m.SharePerc).Name("SHARE_PERC")
               .Member(m => m.VariantCode).Name("VARIANTCODE")
               .Member(m => m.AltItemUse).Name("ALT_ITEM_USE")
               .Member(m => m.GrossUInfo1).Name("GROSS_U_INFO1")
               .Member(m => m.GrossUInfo2).Name("GROSS_U_INFO2")
               .Member(m => m.UnitConv1).Name("UNIT_CONV1")
               .Member(m => m.UnitConv2).Name("UNIT_CONV2")
               .Member(m => m.UnitConv3).Name("UNIT_CONV3")
               .Member(m => m.UnitConv4).Name("UNIT_CONV4")
               .Member(m => m.UnitConv5).Name("UNIT_CONV5")
               .Member(m => m.UnitConv6).Name("UNIT_CONV6")
               .Member(m => m.UnitConv7).Name("UNIT_CONV7")
               .Member(m => m.UnitConv8).Name("UNIT_CONV8")
               ;
        }
    }
}

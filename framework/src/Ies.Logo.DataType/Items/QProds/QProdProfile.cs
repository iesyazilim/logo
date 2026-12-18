using ExtendedXmlSerializer;
using ExtendedXmlSerializer.Configuration;
using Ies.Logo.DataType.Xml;

namespace Ies.Logo.DataType.Items.QProds
{
    public class QProdProfile : IConfigurationProfile
    {
        public static QProdProfile Default { get; } = new QProdProfile();

        private QProdProfile() { }

        public IConfigurationContainer Get(IConfigurationContainer parameter)
        {
            var configuration = parameter.Type<QProd>();

            Configure(configuration);

            return configuration;
        }

        public static void Configure<T>(ITypeConfiguration<T> typeConfigurations) where T : QProd
        {
            typeConfigurations.Configure();
            typeConfigurations.Name<T>("QPROD");

            typeConfigurations
               .Member(m => m.Amnt).Name("AMNT")
               .Member(m => m.Price).Name("PRICE")
               .Member(m => m.Perc).Name("PERC")
               .Member(m => m.LineNo).Name("LINENO")
               .Member(m => m.LostFactor).Name("LOSTFACTOR")
               .Member(m => m.CardType).Name("CARDTYPE")
               .Member(m => m.Scode).Name("SCODE")
               .Member(m => m.Sdef).Name("SDEF")
               .Member(m => m.Uedit).Name("UEDIT")
               .Member(m => m.Uunit).Name("UUNIT")
               .Member(m => m.AltItemUse).Name("ALT_ITEM_USE")
               .Member(m => m.ArpCode).Name("ARP_CODE")
               .Member(m => m.CompType).Name("COMP_TYPE")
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

using ExtendedXmlSerializer;
using ExtendedXmlSerializer.Configuration;

namespace Ies.Logo.DataType.PriceCards.ServiceSale
{
    public class ServiceSalePriceProfile : IConfigurationProfile
    {
        public static ServiceSalePriceProfile Default { get; } = new ServiceSalePriceProfile();

        private ServiceSalePriceProfile() { }

        public IConfigurationContainer Get(IConfigurationContainer parameter)
        {
            var configuration = parameter.Type<ServiceSalePrice>();

            Configure(configuration);

            return configuration;
        }

        public static void Configure<T>(ITypeConfiguration<T> typeConfigurations) where T : ServiceSalePrice
        {
            PriceRecordConfiguration.Configure(typeConfigurations);

            typeConfigurations
                .Member(m => m.ServiceCode).Name("OWNER_CODE");
        }
    }
}

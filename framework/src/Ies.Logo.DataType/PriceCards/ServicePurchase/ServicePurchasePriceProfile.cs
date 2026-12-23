using ExtendedXmlSerializer;
using ExtendedXmlSerializer.Configuration;

namespace Ies.Logo.DataType.PriceCards.ServicePurchase
{
    public class ServicePurchasePriceProfile : IConfigurationProfile
    {
        public static ServicePurchasePriceProfile Default { get; } = new ServicePurchasePriceProfile();

        private ServicePurchasePriceProfile() { }

        public IConfigurationContainer Get(IConfigurationContainer parameter)
        {
            var configuration = parameter.Type<ServicePurchasePrice>();

            Configure(configuration);

            return configuration;
        }

        public static void Configure<T>(ITypeConfiguration<T> typeConfigurations) where T : ServicePurchasePrice
        {
            PriceRecordConfiguration.Configure(typeConfigurations);

            typeConfigurations
                .Member(m => m.ServiceCode).Name("OWNER_CODE");
        }
    }
}

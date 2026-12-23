using ExtendedXmlSerializer;
using ExtendedXmlSerializer.Configuration;

namespace Ies.Logo.DataType.PriceCards.ItemPurchase
{
    public class ItemPurchasePriceProfile : IConfigurationProfile
    {
        public static ItemPurchasePriceProfile Default { get; } = new ItemPurchasePriceProfile();

        private ItemPurchasePriceProfile() { }

        public IConfigurationContainer Get(IConfigurationContainer parameter)
        {
            var configuration = parameter.Type<ItemPurchasePrice>();

            Configure(configuration);

            return configuration;
        }

        public static void Configure<T>(ITypeConfiguration<T> typeConfigurations) where T : ItemPurchasePrice
        {
            PriceRecordConfiguration.Configure(typeConfigurations);

            typeConfigurations
                .Member(m => m.ItemCode).Name("OWNER_CODE");
        }
    }
}

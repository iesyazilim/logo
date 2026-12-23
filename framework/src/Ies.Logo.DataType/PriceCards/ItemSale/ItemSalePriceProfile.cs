using ExtendedXmlSerializer;
using ExtendedXmlSerializer.Configuration;

namespace Ies.Logo.DataType.PriceCards.ItemSale
{
    public class ItemSalePriceProfile : IConfigurationProfile
    {
        public static ItemSalePriceProfile Default { get; } = new ItemSalePriceProfile();

        private ItemSalePriceProfile() { }

        public IConfigurationContainer Get(IConfigurationContainer parameter)
        {
            var configuration = parameter.Type<ItemSalePrice>();

            Configure(configuration);

            return configuration;
        }

        public static void Configure<T>(ITypeConfiguration<T> typeConfigurations) where T : ItemSalePrice
        {
            PriceRecordConfiguration.Configure(typeConfigurations);

            typeConfigurations
                .Member(m => m.ItemCode).Name("OWNER_CODE");
        }
    }
}

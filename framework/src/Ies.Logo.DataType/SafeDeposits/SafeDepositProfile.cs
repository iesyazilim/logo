using ExtendedXmlSerializer;
using ExtendedXmlSerializer.Configuration;
using Ies.Logo.DataType.Xml;

namespace Ies.Logo.DataType.SafeDeposits
{
    public class SafeDepositProfile : IConfigurationProfile
    {
        public static SafeDepositProfile Default { get; } = new SafeDepositProfile();

        private SafeDepositProfile() { }

        public IConfigurationContainer Get(IConfigurationContainer parameter)
        {
            var configuration = parameter.Type<SafeDeposit>();

            Configure(configuration);

            return configuration;
        }

        public static void Configure<T>(ITypeConfiguration<T> typeConfigurations) where T : SafeDeposit
        {
            typeConfigurations.Configure();
            typeConfigurations.Name<T>("SAFE_DEPOSIT");

            typeConfigurations
                .Member(m => m.Code).Name("CODE")
                .Member(m => m.Description).Name("DESCRIPTION")
                .Member(m => m.UsageNote).Name("USAGE_NOTE")
                .Member(m => m.Address1).Name("ADDRESS1")
                .Member(m => m.Address2).Name("ADDRESS2")
                .Member(m => m.Ccurrency).Name("CCURRENCY")
                .Member(m => m.CurrRateType).Name("CURR_RATE_TYPE")
                .Member(m => m.FixedCurrType).Name("FIXED_CURR_TYPE")
                ;
        }
    }
}

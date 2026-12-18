using ExtendedXmlSerializer;
using ExtendedXmlSerializer.Configuration;
using Ies.Logo.DataType.Xml;

namespace Ies.Logo.DataType.Items
{
    public class LabelProfile : IConfigurationProfile
    {
        public static LabelProfile Default { get; } = new LabelProfile();

        private LabelProfile() { }

        public IConfigurationContainer Get(IConfigurationContainer parameter)
        {
            var configuration = parameter.Type<Label>();

            Configure(configuration);

            return configuration;
        }

        public static void Configure<T>(ITypeConfiguration<T> typeConfigurations) where T : Label
        {
            typeConfigurations.Configure();
            typeConfigurations.Name<T>("LABEL");

            typeConfigurations
                .Member(m => m.Name).Name("NAME")
                .Member(m => m.Definition).Name("DEFINITION")
                .Member(m => m.UserType).Name("USER_TYPE")
                ;
        }
    }
}

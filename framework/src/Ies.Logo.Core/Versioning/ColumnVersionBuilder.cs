using System;
using System.Collections.Generic;

namespace Ies.Logo.Core.Versioning
{
    /// <summary>
    /// Tablo kolonu → Logo'ya eklendiği versiyon kayıtlarını toplar. LG_ tablolarının adı firma ve dönem öneki olmadan ("STFICHE"), L_ tablolarının adı olduğu gibi ("L_CURRENCYLIST") yazılır.
    /// Varsayılan değer, kolon yokken sorguda yerine yazılan SQL ifadesidir; "{alias}" tablonun sorgudaki alias'ı olur.
    /// </summary>
    public sealed class ColumnVersionBuilder
    {
        internal Dictionary<string, Dictionary<string, ColumnRule>> Rules { get; } = new Dictionary<string, Dictionary<string, ColumnRule>>(StringComparer.OrdinalIgnoreCase);

        public TableRules Table(string name) => new TableRules(this, name);

        internal sealed class ColumnRule
        {
            public Version Since { get; set; }
            public string DefaultValue { get; set; }
        }

        public sealed class TableRules
        {
            private readonly ColumnVersionBuilder builder;
            private readonly string table;

            internal TableRules(ColumnVersionBuilder builder, string table)
            {
                this.builder = builder;
                this.table = table;
            }

            /// <summary>Bu kolonlar <paramref name="version"/> ile Logo'ya geldi; daha eski versiyonlarda varsayılan değer yazılır.</summary>
            public TableRules Since(string version, string defaultValue, params string[] columns) => Add(LogoVersionParser.Parse(version), defaultValue, columns);

            /// <summary>
            /// Bu kolonların <paramref name="version"/> ve altında olmadığı biliniyor, geldiği versiyon bilinmiyor.
            /// Verilen versiyonda ve daha eskilerinde varsayılan değer yazılır, üstünde kolon okunur.
            /// </summary>
            public TableRules NotInOrBelow(string version, string defaultValue, params string[] columns)
            {
                var last = LogoVersionParser.Parse(version);
                return Add(new Version(last.Major, last.Minor, last.Build, last.Revision + 1), defaultValue, columns);
            }

            private TableRules Add(Version since, string defaultValue, string[] columns)
            {
                if (!builder.Rules.TryGetValue(table, out var tableRules))
                    builder.Rules[table] = tableRules = new Dictionary<string, ColumnRule>(StringComparer.OrdinalIgnoreCase);

                foreach (var column in columns)
                {
                    if (tableRules.ContainsKey(column))
                        throw new LogoException($"{table}.{column} iki kez kayıtlı.");

                    tableRules[column] = new ColumnRule { Since = since, DefaultValue = defaultValue };
                }
                return this;
            }
        }
    }
}

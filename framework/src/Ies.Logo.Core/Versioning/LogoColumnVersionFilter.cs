using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace Ies.Logo.Core.Versioning
{
    /// <summary>
    /// Verilen Logo versiyonunda bulunmayan kolonları sorguda varsayılan değerleriyle değiştirir.
    /// Yalnız "alias.KOLON" biçimini tanır; kolonun ifade içindeki yeri (CASE, ISNULL, JOIN) önemli değildir.
    /// Metin sabitlerine, yorumlara, alias'sız kolonlara ve birden çok kaynağa verilmiş alias'lara dokunmaz.
    /// Kolon SELECT listesinde tek başınaysa sorguda sonuç adı verilmiş olmalıdır: "STF.EDESPATCH DispatchType".
    /// </summary>
    public sealed class LogoColumnVersionFilter
    {
        private const RegexOptions Options = RegexOptions.Compiled | RegexOptions.CultureInvariant | RegexOptions.IgnoreCase;
        private const string Ignored = @"'(?:[^']|'')*'|--[^\r\n]*|/\*[\s\S]*?\*/";

        private static readonly Regex IgnoredParts = new Regex(Ignored, Options);
        private static readonly Regex TableAliases = new Regex(@"\b(?:FROM|JOIN)\s+(?<table>[\w#@.\[\]]+)\s+(?:AS\s+)?\[?(?<alias>\w+)\]?", Options);
        private static readonly Regex DerivedAliases = new Regex(@"\)\s*(?:AS\s+)?\[?(?<alias>[A-Z_]\w*)\]?", Options);
        private static readonly Regex LogoTable = new Regex(@"^(?:LG_(?:\d+_){0,2}(?<name>\w+)|(?<name>L_\w+))$", Options);
        private static readonly Regex Columns = new Regex(Ignored + @"|(?<![\w.\]@#])\[?(?<alias>\w+)\]?\s*\.\s*\[?(?<column>\w+)\]?(?!\s*[.(])", Options);

        public static LogoColumnVersionFilter Default { get; } = new LogoColumnVersionFilter(ColumnVersionCatalog.Register);

        private readonly Dictionary<string, Dictionary<string, ColumnVersionBuilder.ColumnRule>> rules;

        public LogoColumnVersionFilter(Action<ColumnVersionBuilder> register)
        {
            var builder = new ColumnVersionBuilder();
            register?.Invoke(builder);
            rules = builder.Rules;
        }

        /// <summary><paramref name="logoVersion"/> boşsa sorgu olduğu gibi döner.</summary>
        public string Apply(string query, string logoVersion)
        {
            if (string.IsNullOrWhiteSpace(logoVersion) || string.IsNullOrEmpty(query))
                return query;

            var version = LogoVersionParser.Parse(logoVersion);
            var tables = FindTables(IgnoredParts.Replace(query, " "));
            if (tables.Count == 0)
                return query;

            return Columns.Replace(query, match =>
            {
                var alias = match.Groups["alias"];
                if (!alias.Success
                    || !tables.TryGetValue(alias.Value, out var table)
                    || table == null
                    || !rules[table].TryGetValue(match.Groups["column"].Value, out var rule)
                    || rule.Since <= version)
                    return match.Value;

                return rule.DefaultValue.Replace("{alias}", alias.Value);
            });
        }

        /// <summary>Alias → kuralı olan tablo. Aynı alias başka bir kaynağa da verilmişse değer null'dır.</summary>
        private Dictionary<string, string> FindTables(string query)
        {
            var tables = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            foreach (Match match in TableAliases.Matches(query))
            {
                var fullName = match.Groups["table"].Value.Replace("[", "").Replace("]", "");
                var logoTable = LogoTable.Match(fullName.Substring(fullName.LastIndexOf('.') + 1));
                var name = logoTable.Success && rules.ContainsKey(logoTable.Groups["name"].Value) ? logoTable.Groups["name"].Value : null;
                var alias = match.Groups["alias"].Value;

                tables[alias] = !tables.TryGetValue(alias, out var existing) || string.Equals(existing, name, StringComparison.OrdinalIgnoreCase) ? name : null;
            }

            foreach (Match match in DerivedAliases.Matches(query))
                if (tables.ContainsKey(match.Groups["alias"].Value))
                    tables[match.Groups["alias"].Value] = null;

            return tables;
        }
    }
}

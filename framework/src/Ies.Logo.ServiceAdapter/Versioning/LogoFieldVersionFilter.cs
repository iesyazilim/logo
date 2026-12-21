using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;

namespace Ies.Logo.ServiceAdapter.Versioning
{
    /// <summary>
    /// Verilen Logo versiyonunda bulunmayan alanları XML'den siler.
    /// Versiyon başına "nesne tipi → silinecek yollar" bir kez hesaplanıp önbellekte tutulur.
    /// </summary>
    public sealed class LogoFieldVersionFilter
    {
        public static LogoFieldVersionFilter Default { get; } = new LogoFieldVersionFilter(FieldVersionCatalog.Register);

        private readonly Dictionary<int, Dictionary<string, Version>> rules;
        private readonly ConcurrentDictionary<Version, Dictionary<int, string[][]>> removalsByVersion = new ConcurrentDictionary<Version, Dictionary<int, string[][]>>();

        public LogoFieldVersionFilter(Action<FieldVersionBuilder> register)
        {
            var builder = new FieldVersionBuilder();
            register?.Invoke(builder);
            rules = builder.Rules;
        }

        /// <summary>
        /// <paramref name="logoVersion"/> boşsa XML olduğu gibi döner. Silinecek alan yoksa da XML'e dokunulmaz.
        /// </summary>
        public string Apply(string xml, int dataType, string logoVersion)
        {
            if (string.IsNullOrWhiteSpace(logoVersion) || string.IsNullOrEmpty(xml))
                return xml;

            var version = LogoVersionParser.Parse(logoVersion);
            var removals = removalsByVersion.GetOrAdd(version, Build);

            if (!removals.TryGetValue(dataType, out var paths))
                return xml;

            var doc = XDocument.Parse(xml, LoadOptions.PreserveWhitespace);
            var changed = false;

            foreach (var segments in paths)
            {
                IEnumerable<XElement> elements = new[] { doc.Root };
                foreach (var segment in segments)
                    elements = elements.Elements(segment);

                foreach (var element in elements.ToList())
                {
                    if (element.PreviousNode is XText indent && string.IsNullOrWhiteSpace(indent.Value))
                        indent.Remove();
                    element.Remove();
                    changed = true;
                }
            }

            if (!changed)
                return xml;

            var body = doc.ToString(SaveOptions.DisableFormatting);
            return doc.Declaration != null ? doc.Declaration + "\n" + body : body;
        }

        private Dictionary<int, string[][]> Build(Version version)
        {
            var result = new Dictionary<int, string[][]>();
            foreach (var objectRules in rules)
            {
                var paths = objectRules.Value
                    .Where(r => r.Value > version)
                    .Select(r => r.Key.Split('/'))
                    .ToArray();

                if (paths.Length > 0)
                    result[objectRules.Key] = paths;
            }
            return result;
        }
    }
}

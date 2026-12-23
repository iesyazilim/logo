using Ies.Logo.Core;
using System;
using System.Collections.Generic;

namespace Ies.Logo.ServiceAdapter.Versioning
{
    /// <summary>
    /// Alan → Logo'ya eklendiği versiyon kayıtlarını toplar.
    /// Yollar kök elemanın altından başlar ve Logo XML eleman adlarıyla yazılır: "INVOICE/TRANSACTIONS/TRANSACTION/X".
    /// </summary>
    public sealed class FieldVersionBuilder
    {
        internal Dictionary<int, Dictionary<string, Version>> Rules { get; } = new Dictionary<int, Dictionary<string, Version>>();

        public ObjectRules Object(LogoObjectType objectType) => new ObjectRules(this, (int)objectType);

        public sealed class ObjectRules
        {
            private readonly FieldVersionBuilder builder;
            private readonly int dataType;

            internal ObjectRules(FieldVersionBuilder builder, int dataType)
            {
                this.builder = builder;
                this.dataType = dataType;
            }

            /// <summary>Bu alanlar <paramref name="version"/> ile Logo'ya geldi; daha eski versiyonlarda silinir.</summary>
            public ObjectRules Since(string version, params string[] paths)
            {
                var since = LogoVersionParser.Parse(version);

                if (!builder.Rules.TryGetValue(dataType, out var objectRules))
                    builder.Rules[dataType] = objectRules = new Dictionary<string, Version>(StringComparer.Ordinal);

                foreach (var raw in paths)
                {
                    var path = raw?.Trim().Trim('/');
                    if (string.IsNullOrEmpty(path) || path.Contains("//"))
                        throw new LogoException($"Geçersiz alan yolu: '{raw}' ({(LogoObjectType)dataType})");

                    if (objectRules.TryGetValue(path, out var existing) && existing != since)
                        throw new LogoException($"'{path}' ({(LogoObjectType)dataType}) iki farklı versiyonla kayıtlı: {existing} ve {since}");

                    objectRules[path] = since;
                }
                return this;
            }

            public ObjectRules Object(LogoObjectType objectType) => builder.Object(objectType);
        }
    }
}

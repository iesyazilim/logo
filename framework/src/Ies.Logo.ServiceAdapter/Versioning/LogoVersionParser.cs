using Ies.Logo.Core;
using System;

namespace Ies.Logo.ServiceAdapter.Versioning
{
    public static class LogoVersionParser
    {
        /// <summary>
        /// "2.85", "2.85.00.00" gibi değerleri 4 parçalı Version'a çevirir. Eksik parçalar 0 sayılır;
        /// böylece "2.90" ile "2.90.00.00" eşit olur (System.Version'da eşit değildir). Logo'nun gösterdiği "V2.85.00.00" biçimi de kabul edilir.
        /// </summary>
        public static Version Parse(string value)
        {
            if (string.IsNullOrWhiteSpace(value) || !Version.TryParse(value.Trim().TrimStart('V', 'v'), out Version version))
                throw new LogoException($"Logo versiyonu okunamadı: '{value}'. Beklenen biçim: 2.85.00.00");

            return new Version(version.Major, version.Minor, Math.Max(version.Build, 0), Math.Max(version.Revision, 0));
        }
    }
}

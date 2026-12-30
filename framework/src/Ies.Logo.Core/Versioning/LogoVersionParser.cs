using System;
using System.Text.RegularExpressions;

namespace Ies.Logo.Core.Versioning
{
    public static class LogoVersionParser
    {
        // LogoObjectService getInfo yanıtındaki LogoObjectsVersion: "Logo Objects 030100". Her iki hane bir parçadır, dördüncü parça yazılmaz.
        private static readonly Regex LogoObjectsRegex = new Regex(@"^(?:Logo\s*Objects\s*)?([0-9]{2})([0-9]{2})([0-9]{2})([0-9]{2})?$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        /// <summary>
        /// "2.85", "2.85.00.00" gibi değerleri 4 parçalı Version'a çevirir. Eksik parçalar 0 sayılır;
        /// böylece "2.90" ile "2.90.00.00" eşit olur (System.Version'da eşit değildir). Logo'nun gösterdiği "V2.85.00.00" biçimi de kabul edilir.
        /// Logo Objects'in "Logo Objects 030100" ya da "030100" biçimi 3.01.00.00 olarak okunur.
        /// </summary>
        public static Version Parse(string value)
        {
            string text = LogoObjectsRegex.Replace(value?.Trim() ?? string.Empty, m => $"{m.Groups[1]}.{m.Groups[2]}.{m.Groups[3]}.{(m.Groups[4].Success ? m.Groups[4].Value : "00")}");

            if (!Version.TryParse(text.TrimStart('V', 'v'), out Version version))
                throw new LogoException($"Logo versiyonu okunamadı: '{value}'. Beklenen biçim: 2.85.00.00 ya da Logo Objects 028500");

            return new Version(version.Major, version.Minor, Math.Max(version.Build, 0), Math.Max(version.Revision, 0));
        }
    }
}

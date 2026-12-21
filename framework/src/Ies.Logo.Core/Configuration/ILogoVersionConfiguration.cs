namespace Ies.Logo.Core.Configuration
{
    /// <summary>
    /// Bağlanılan Logo'nun versiyonu (ör. "2.85.00.00"). Boş bırakılırsa XML'e dokunulmaz,
    /// tüm alanlar Logo'ya gider. Doluysa o versiyonda olmayan alanlar AppendDataObject'ten önce silinir.
    /// </summary>
    public interface ILogoVersionConfiguration
    {
        string LogoVersion { get; }
    }
}

using System.Text;

namespace FFXI.Memory.Engine
{
    /// <summary>
    /// Legacy code pages used by the game client. Modern .NET does not ship them in
    /// <see cref="Encoding.GetEncoding(int)"/> unless a provider is registered, so they are taken
    /// from the provider directly instead of changing the host application's global state.
    /// </summary>
    internal static class GameText
    {
        /// <summary>Windows-1252: carries raw client bytes through a string one-to-one.</summary>
        public static readonly Encoding Raw = CodePagesEncodingProvider.Instance.GetEncoding(1252);

        /// <summary>Shift-JIS: the encoding of the client's text.</summary>
        public static readonly Encoding ShiftJis = CodePagesEncodingProvider.Instance.GetEncoding(932);
    }
}

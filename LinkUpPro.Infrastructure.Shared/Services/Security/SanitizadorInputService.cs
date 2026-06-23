using System.Text.RegularExpressions;
using System.Text.Encodings.Web;
using LinkUpPro.Core.Application.Interfaces.Security;

namespace LinkUpPro.Infrastructure.Shared.Security
{
    public class SanitizadorInputService : ISanitizadorInputService
    {
        private static readonly Regex PatronSospechoso = new Regex(
            @"<script|javascript:|on\w+\s*=|<iframe|<embed|<object",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        public string Sanitizar(string textoOriginal)
        {
            if (string.IsNullOrEmpty(textoOriginal))
            {
                return textoOriginal ?? string.Empty;
            }

            return HtmlEncoder.Default.Encode(textoOriginal);
        }

        public bool ContienePatronSospechoso(string texto)
        {
            if (string.IsNullOrEmpty(texto))
            {
                return false;
            }

            return PatronSospechoso.IsMatch(texto);
        }
    }
}
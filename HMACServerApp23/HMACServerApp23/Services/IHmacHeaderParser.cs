using HMACServerApp23.Security;

namespace HMACServerApp23.Services
{
    public interface IHmacHeaderParser
    {
        bool TryParse(string headerValue, out HmacParsedHeader parsed);
    }
}

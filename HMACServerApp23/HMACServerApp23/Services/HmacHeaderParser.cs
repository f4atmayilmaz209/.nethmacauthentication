using HMACServerApp23.Security;

namespace HMACServerApp23.Services
{
    public class HmacHeaderParser:IHmacHeaderParser
    {
        //expected header format
        //clientId| Signature| Nonce| UnixTimestamp
        public bool TryParse(string headerValue, out HmacParsedHeader parsed)
        {
            parsed = new HmacParsedHeader();
            var parts = headerValue.Split('|');
            if (parts.Length != 4)
            {
                return false;
            }
            if (!long.TryParse(parts[3], out var ts))
            {

                return false;


            }
            parsed.ClientId = parts[0].Trim();
            parsed.Signature= parts[1].Trim();
            parsed.Nonce= parts[2].Trim();
            parsed.Timestamp = ts;

            return !(string.IsNullOrWhiteSpace(parsed.ClientId) ||
                string.IsNullOrWhiteSpace(parsed.Signature) ||
                string.IsNullOrWhiteSpace(parsed.Nonce)
                
           );
        }
    }
}

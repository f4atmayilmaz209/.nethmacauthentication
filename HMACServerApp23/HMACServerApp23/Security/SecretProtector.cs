using Microsoft.AspNetCore.DataProtection;

namespace HMACServerApp23.Security
{
    public class SecretProtector:ISecretProtector
    {
        private readonly IDataProtector _protector;

        public SecretProtector(IDataProtectionProvider dp)
        {
            _protector = dp.CreateProtector("HMACServerApp.ApiClientSecrets.v1");
        }

        public string Protect(string plaintext)
        {
            return _protector.Protect(plaintext);
        }

        public string Unprotect(string proctectedValue)
        {
            return _protector.Unprotect(proctectedValue);
        }
    }
}

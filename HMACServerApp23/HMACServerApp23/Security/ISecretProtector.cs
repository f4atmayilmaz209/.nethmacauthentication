namespace HMACServerApp23.Security
{
    public interface ISecretProtector
    {
        string Protect(string plaintext);
        string Unprotect(string proctectedValue);
    }
}

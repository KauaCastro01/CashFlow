using System.Text;
using System.Security.Cryptography;

namespace CashFlow_.Utility
{
    public class Hash
    {
        private HashAlgorithm _algoritmo;
        public Hash(HashAlgorithm algoritmo)
        {
            _algoritmo = algoritmo;
        }

        public string CriptografarSenha(string senha)
        {
            var encodedValue = Encoding.UTF8.GetBytes(senha);
            var hashedValue = _algoritmo.ComputeHash(encodedValue);
            var sb = new StringBuilder();

            foreach (var b in hashedValue)
            {
                sb.Append(b.ToString("x2"));
            }

            return sb.ToString();
        }
    }
}

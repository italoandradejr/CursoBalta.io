using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace ControleDeProdutos.Seguranca
{
    public class Criptografia
    {
        private readonly byte[] _key;
        private readonly byte[] _iv;

        public Criptografia()
        {
            _key = Convert.FromBase64String("TYjgrOp6BUSzbBD+/q2jfA==");
            _iv = Convert.FromBase64String("JWSxGnyDaUm+rzCECtVTKQ==");
        }

        public string Criptografar(string valorDescriptografado)
        {
            using Aes aesAlg = Aes.Create();

            aesAlg.Key = _key;
            aesAlg.IV = _iv;

            ICryptoTransform encriptador = aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV);

            using MemoryStream msCriptografar = new MemoryStream();
            using CryptoStream csCriptografar = new CryptoStream(msCriptografar, encriptador, CryptoStreamMode.Write);
            using(StreamWriter swCriptografar = new StreamWriter(csCriptografar))
            {
                swCriptografar.Write(valorDescriptografado);
            }
            return Convert.ToBase64String(msCriptografar.ToArray());
        }
    }
}

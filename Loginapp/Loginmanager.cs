namespace Loginapp
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using MySql.Data.MySqlClient;
    using Konscious.Security.Cryptography;
    using System.Text;

    public class Loginmanager
    {

        static byte[] Argon2idHash(string password, byte[] salt)
        {
            using var argon2 = new Argon2id(Encoding.UTF8.GetBytes(password))
            {
                Salt = salt,
                DegreeOfParallelism = 1,
                MemorySize = 19456,   // KiB = 19 MiB
                Iterations = 2
            };
            return argon2.GetBytes(32);
        }

        byte[] salt = Encoding.ASCII.GetBytes("somesalt12345678"); // demo only
        Console.WriteLine(Convert.ToHexString(Argon2idHash("correct horse battery staple", salt)).ToLowerInvariant());

    }
}

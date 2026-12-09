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
        //Notimplemented yet
        public static byte[] Generatehash(string password, byte[] salt)
        {

            byte[] passwordBytes = Encoding.UTF8.GetBytes(password);

            using (var argon2 = new Argon2id(passwordBytes))
            {
                argon2.Salt = salt;

                // Argon2id-Konfiguration - ggf. in eine Konfigurationsdatei einfließen lassen
                argon2.DegreeOfParallelism = 1;
                argon2.MemorySize = 19456;
                argon2.Iterations = 2;

                // Generierung eines 32-Byte-Hashes
                return argon2.GetBytes(32);
            }
        }


        //Takes the newUser object (take care its the right one) and compares the generated hash with the stored hash from the database. Returns bool
        public bool VerifyUser(vecUserbase newUser)
        {
            // We have the technology, we can rebuild it.
            byte[] generatedHash = Generatehash(newUser.user_password, newUser.user_salt);

            //This is a compatibility function for .NET Framework 4.8, which does not have the CryptographicOperations.FixedTimeEquals method. Maybe I should have upgraded the Software for this function specifically, but now I've already done this terribleness.
            private bool CryptographicOperationsCompat(byte[] a, byte[] b)
            {
                int result = 0;

                //If Length of the 2 arrays is different, check should return 1 for something != null - maybe check that one first
                for (int i = 0; i < a.Length; i++)
                {
                    result |= a[i] ^ b[i];
                }

                return result == 0;
            }

            // Passwort aus dem Objekt überschreiben.
            newUser.user_password = "baubau123??";

            return CryptographicOperationsCompat(generatedHash, newUser.user_password_hash);
        }

    }
}

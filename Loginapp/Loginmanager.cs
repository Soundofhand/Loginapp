using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using MySql.Data.MySqlClient;
    using Konscious.Security.Cryptography;
    using System.Text;
    using System.Security.Cryptography;
    using System.Reflection;

namespace Loginapp
{
    

    public class Loginmanager 
    {

        Startfenster frm = null;
        public Loginmanager(Startfenster frm)
        {
            this.frm = frm;
        }
        //Generates the Hash using the Argon2id algorithm, takes the password and salt as input and returns the hash as a byte array, could use configuration file support
        public byte[] Generatehash(string password, byte[] salt)
        {

            byte[] passwordarray = Encoding.UTF8.GetBytes(password);

            using (var argon2 = new Argon2id(passwordarray))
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
        //Generates random salt, Argon2 does not have this function- sadly. Can Adjust bytenumber for a more complex salt
        public byte[] GenerateSalt()
            {
            //Bitte 16 Sitze für unsere Zeichen reservieren
                byte[] randomsalt = new byte[16];

            //Bitte die 16 Sitze mit (kryptographisch starken) zufälligen Bytes füllen. Thank you Kanye, very cool.
                using (var rng = RandomNumberGenerator.Create())
                {
                    rng.GetBytes(randomsalt);
                }

                return randomsalt;
            }


    //Takes the newUser object (take care its the right one) and compares the generated hash with the stored hash from the database. Returns bool
    public bool VerifyUser(vecUserbase newUser)
        {
            // We have the technology, we can rebuild it.
            byte[] generatedHash = Generatehash(newUser.user_password, newUser.user_salt);
            // Passwort aus dem Objekt überschreiben.
            //newUser.user_password = "baubau123??";
            GC.Collect();

            return CryptographicOperationsCompat(generatedHash, newUser.user_password_hash);
        }

        //Legacy function for 7.2, which i'm using, which does not have the CryptographicOperations.FixedTimeEquals method. Maybe I should have upgraded the Software for this function specifically, but now I've already done this terribleness.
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

        

        //Stiefelriemen's Stiefelriemen
        //Reduziert Loginrate um Bruteforce entgegenzutreten. Kann man noch verbessern, aber erstmal reicht es.
        public bool Loginlockout()
        {
            //Hier war ich erst bei DateTime.Now, lokale Zeit ist aber Clientabhängig und kann manipuliert werden- das hab ich selbst natürlich noch nie gemacht.
            if ((DateTime.UtcNow - this.frm.loginstamp).TotalSeconds < 10)
                return true;

            this.frm.loginstamp = DateTime.UtcNow;
            return false;
        }

    }
}

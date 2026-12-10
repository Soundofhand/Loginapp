using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


namespace Loginapp
{
    // Spezielle getter Setter Struktur von C, Klasse zur Verwaltung von Benutzerdaten mit Validierung des Formats für Benutzername und Passwort
    public class vecUserbase
    {
        private string _user_name;
        private string _user_password;
        private byte[] _user_salt;
        private byte[] _user_password_hash;

        // Benutzername: 3 bis 30 Zeichen, nicht leer. Wirft Fehlermeldung an Kopf des Nutzers wenn falsch.
        public string user_name
        {
            get { return _user_name; }
            set
            {
                if (value.Length < 3 || value.Length > 30 || string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException(
                        "Ungültige Angabe: Nutzernamen müssen zwischen 3-30 Zeichen besitzen und dürfen nicht leer sein.");

                _user_name = value;
            }
        }

        // Passwort: min. 8 Zeichen, mindestens ein Großbuchstabe, ein Kleinbuchstabe, eine Zahl und ein Sonderzeichen. Wirft Fehlermeldung an Nutzer wenn falsch.
        public string user_password
        {
            get { return _user_password; }
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Length < 8)
                {
                    throw new ArgumentException(
                        "Unvollständige Angaben");
                }

                Console.WriteLine(!value.Any(char.IsUpper)+" "+
                    !value.Any(char.IsLower) + " " +
                    !value.Any(char.IsDigit) + " " +
                    !value.Any(c => !char.IsLetterOrDigit(c)));
                //This patently sucks and is extremely convoluted but i can't think of anything better to do here.
                if (!
                    (value.Any(char.IsUpper) &&
                    value.Any(char.IsLower) &&
                    value.Any(char.IsDigit) &&
                    value.Any(c => !char.IsLetterOrDigit(c))
                    )
                 )
                {
                    throw new ArgumentException(
                    "Das Passwort muss Groß- und Kleinbuchstaben, Zahlen und Sonderzeichen enthalten.");
                }

                _user_password = value;
            }
        }

        // Speichert den bereits generierten Argon2id-Hash
        public byte[] user_password_hash
        {
            get { return _user_password_hash; }
            set
            {
                if (value == null)
                    throw new ArgumentException("Fehler in Generierung des Hashs: ungültiges Format");

                _user_password_hash = value;
            }
        }

        // Salt: Wird sowieso von uns generiert und braucht daher keine Validierung.
        //Ätschibätsch, hab trotzdem eine gecoded
        public byte[] user_salt
        {
            get { return _user_salt; }
            set
            {
                if (value == null || value.Length < 16)
                    throw new ArgumentException("Interner Fehler in Generierung oder Abruf des Salt-Werts.");

                _user_salt = value;
            }
        }
    }
}

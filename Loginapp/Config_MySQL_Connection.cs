using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;

namespace Loginapp
{
    //Ran out of time, this is AI-Generated and as such pointless and not actually implemented- too bad.
    public class Config_MySQL_Connection
    {
        private readonly string configPath =
            Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "Loginapp",
                "database.config"
            );

        // Konfiguration verschlüsselt speichern
        public void Save(string connectionString)
        {
            byte[] data = Encoding.UTF8.GetBytes(connectionString);

            byte[] encryptedData = ProtectedData.Protect(
                data,
                null,
                DataProtectionScope.CurrentUser
            );

            Directory.CreateDirectory(Path.GetDirectoryName(configPath));

            File.WriteAllText(
                configPath,
                Convert.ToBase64String(encryptedData)
            );
        }

        // Konfiguration laden und entschlüsseln
        public string Load()
        {
            if (!File.Exists(configPath))
                return null;

            string encryptedString = File.ReadAllText(configPath);

            byte[] encryptedData = Convert.FromBase64String(encryptedString);

            byte[] decryptedData = ProtectedData.Unprotect(
                encryptedData,
                null,
                DataProtectionScope.CurrentUser
            );

            return Encoding.UTF8.GetString(decryptedData);
        }
    }

}

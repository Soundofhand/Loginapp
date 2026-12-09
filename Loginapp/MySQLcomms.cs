using MySql.Data.MySqlClient;
using System;

namespace Loginapp
{
    public class MySQLcomms
    {
//Standartisierte Connection-String für die Verbindung zur MySQL-Datenbank, wird in einer Konfigurationsdatei anpassbar gemacht werden
        private readonly string connectionString =
            "Server=localhost;" +
            "Database=Userbase;" +
            "Uid=root;" +
            "Pwd=;";


        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }

//Needs the Parameter from Frontend, Nullcheck maybe superfluous, because vecUserbase checks for it
        public vecUserbase GetUser(vecUserbase newUser)
        {
            /*
             * if (string.IsNullOrWhiteSpace(user_name))
                return null;
            */

// Using ist hier elegant, weil es die Verbindung automatisch schließt, auch wenn eine Exception auftritt.
            using (MySqlConnection connection = GetConnection())
            {
                connection.Open();

//Ausgelagerte SQL-Abfrage, um undurchsichtliche ParameterBlöcke zu vermeiden, die die Lesbarkeit des Codes verschlechtern
// 1. @ macht, dass ich hier Zeilenumbrüche nicht escapen muss
// 2. @ Dient in MySQL.data als Platzhalter für Parameter, die ich später mit AddWithValue füllen kann, um SQL-Injection zu verhindern- geil!

                string query = @"
                    SELECT user_Name, user_Passhash, user_Salt
                    FROM users
                    WHERE user_Name = @username;";

//Query vorbereitet, jetzt dürfen wir mit 2 vorbereiteten Parametern das Command und die Connection einfach übernehmen- geil²!
                using (MySqlCommand command =
                       new MySqlCommand(query, connection))
                {
//Username immer noch der Funktionsparameter
                    command.Parameters.AddWithValue(
                        "@username", newUser.user_name);

                    using (MySqlDataReader reader =
                           command.ExecuteReader())
                    {
//Ich wollte ja eigentlich einen Kreis bilden, aber das if statement ist hier besser, weil ich nur einen User zurückgeben will. Wenn ich mehrere hätte, würde ich eine Liste zurückgeben und ein while statement nutzen und mein Entwicklerkommentare kürzer halten
                        if (reader.Read())
                        {

                            //Außerdem nochmal prüfen ob die benannten Daten hier kongruent mit Datenbank sind
                            //- done!
                            //Convertobase64string once lived here- no more. We use bytearrays now
                            newUser.user_name =
                                reader["username"].ToString();

                            newUser.user_password_hash =
                                    (byte[])reader["hashedpassword"];

                            newUser.user_salt =
                                    (byte[])reader["salt"];
                            

                            return newUser;
                        }
                    }
                }
            }

            return null;
        }
    }
}


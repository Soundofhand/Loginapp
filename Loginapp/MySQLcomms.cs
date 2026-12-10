using MySql.Data.MySqlClient;
using System;
using System.Linq.Expressions;
using System.Windows.Forms;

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
                                reader["user_Name"].ToString();

                            newUser.user_password_hash =
                                    (byte[])reader["user_Passhash"];

                            newUser.user_salt =
                                    (byte[])reader["user_Salt"];
                            

                            return newUser;
                        }
                    }
                }
            }

            return null;
        }

        // Funktion takes username, password hash and salt from frontend and inserts them into the database. 
        public string Registeruser(vecUserbase newUser)
        {
            using (MySqlConnection connection = GetConnection())
            {
                connection.Open();

                string registration_query = @"
                    INSERT INTO Users (user_Name, user_Passhash, user_Salt)
                    VALUES (@username, @userpasshash, @usersalt);";


                //Erneut parametisiert, um SQL-Injection zu verhindern, nicht weil ich vergessen habe, dass Variablen direkt in die MySQL-Abfrage schreiben kann.
                using (MySqlCommand command =
                       new MySqlCommand(registration_query, connection))
                {
                    //Username immer noch der Funktionsparameter
                    command.Parameters.AddWithValue(
                        "@username", newUser.user_name
                        );
                    command.Parameters.AddWithValue(
                        "@userpasshash", newUser.user_password_hash
                       );
                    command.Parameters.AddWithValue(
                         "@usersalt", newUser.user_salt
                        );
                    if (command.ExecuteNonQuery() == 1)
                    {
                        return "Benutzer erfolgreich registriert.";
                    }
                    else
                    {
                        return "Registrierung fehlgeschlagen.";
                    }
                }

                
            }
        }
    }
}


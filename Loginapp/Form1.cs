using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Loginapp
{
    public partial class Startfenster : Form
    {
        public DateTime loginstamp = DateTime.MinValue;

        //Finaly return, true or false, wheter login was sucessful
        private bool userisloggedin;
        public Startfenster()
        {
            InitializeComponent();
        }
        private void btn_registration_submit_Click_1(object sender, EventArgs e)
        {
            // Wrapperklasse instanziieren, ich darf nicht einfach vom Typ vecUserbase Werte zuweisen, dazu müsste ich erben, das passt mit meiner Architektur nicht zusammen
            vecUserbase newUser = new vecUserbase();
            MySQLcomms helper = new MySQLcomms();

            // Eingaben aus den TextBoxen auslesen, Werte an Setter übergeben, Nullcheck und Formatcheck wird durchgeführt
            try
            {
                newUser.user_name = txt_registration_username.Text;
                newUser.user_password = txt_registration_password.Text;
                helper.Registeruser(newUser, this);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            

            // TextBoxen leeren
            txt_registration_username.Clear();
            txt_registration_password.Clear();
            

        }


        //Wollte hier Login separat machen, aber das ist eigentlihc nicht notwendig, oder?
        //Doch, ist es, du Beppo. Wie willst du REgistrierung und Login unterscheiden, außerdem sind da 4 Buttons, soll ich jetzt immer link hinschreiben?
        //Gesagt, getan, soll ich die Komments hier noch entfernen, boss?
        //Ne lass mal, daraus kann in 10 Jahren irgendwer ein witziges Video machen, das ist doch der Sinn von Kommentaren, oder?
        private void btn_login_Click(object sender, EventArgs e)
        {
            // Wrapperklasse instanziieren, ich darf nicht einfach vom Typ vecUserbase Werte zuweisen
            vecUserbase newUser = new vecUserbase();
            MySQLcomms helper = new MySQLcomms();

            // Eingaben aus den TextBoxen auslesen, Werte an Setter übergeben, Nullcheck wird durchgeführt
            try
            {
                newUser.user_name = txt_login_username.Text;
                newUser.user_password = txt_login_password.Text;
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            //User mit Datenbank abgleichen, übernahme von Datenbankeinträgen wenn Matched
            helper.GetUser(newUser);

            // Textboxen von User Input befreien
            txt_login_username.Clear();
            txt_login_password.Clear();


            Loginmanager Login = new Loginmanager(this);
            if(Login.Loginlockout())
            {
                MessageBox.Show(
                    "Bitte warten Sie 10 Sekunden, bevor Sie einen erneuten Loginversuch starten!",
                    "Duplikatsverhinderung",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            userisloggedin = Login.VerifyUser(newUser);
        }

        private void bnt_logout_Click(object sender, EventArgs e)
        {
            userisloggedin = false;
            MessageBox.Show(
                "Wir wünschen Ihnen noch einen schönen Tag.",
                "Abmeldung erfolgreich",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}

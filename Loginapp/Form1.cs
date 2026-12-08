using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Loginapp
{
    public partial class Startfenster : Form
    {
        public Startfenster()
        {
            InitializeComponent();
        }
        private void btn_registration_submit_Click(object sender, EventArgs e)
        {
            // Wrapperklasse instanziieren, ich darf nicht einfach vom Typ vecUserbase Werte zuweisen
            vecUserbase newUser = new vecUserbase();
            // Eingaben aus den TextBoxen auslesen, Werte an Setter übergeben, Nullcheck wird durchgeführt
            newUser.user_name = txt_registration_username.Text;
            newUser.user_password = txt_registration_password.Text;

            // TextBoxen leeren
            txt_registration_username.Clear();
            txt_registration_password.Clear();

        }
        //Wollte hier Login separat machen, aber das ist eigentlihc nicht notwendig, oder?
        private void btn_login_Click(object sender, EventArgs e)
        {

        }
    }
}

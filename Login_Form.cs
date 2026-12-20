using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace DifferentialEquationGrapherPrototype
{
    public partial class Login_Form : Form
    {
        public Login_Form()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }
        private void Login_Form_Load(object sender, EventArgs e)
        {

        }

        //adding in functionality for when create acnt btn is clicked
        private void create_acnt_btn_Click(object sender, EventArgs e)
        {
            Create_account create_account_form = new Create_account();
            create_account_form.ShowDialog(this);// that opens a new window on top of this
        }
        // also adding in functionality for show pwd btn click so users can check what they're typing the password is
        private void show_pwd_btn_Click(object sender, EventArgs e)
        {
            //
            if (password_box.PasswordChar == '*')
            {
                password_box.PasswordChar = '\0'; // shows exactly what the user types ( "no hiding character")
                show_pwd_btn.Text = "Hide Password👁️";
            }
            else
            {
                password_box.PasswordChar = '*';
                show_pwd_btn.Text = "Show Password👁️";
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace DifferentialEquationGrapherPrototype
{
    public partial class Create_account : Form
    {
        private const int minimum_username_length = 5;
        private const int maximum_username_length = 20;
        private const int minimum_pwd_lentgh = 8;
        private const int maximum_pwd_length = 20;
        private const string dob_format = "dd/MM/yyyy";
        private const int earlier_birth_yr = 1900; // dead
        public Create_account()
        {
            InitializeComponent();

            // now I assign the reasonable consts I set above to the etxt fields in create accoutn page
            // each box's limits come from a single constants above
            username_box.MaxLength = maximum_username_length;
            password_box.MaxLength = maximum_pwd_length;
            confirm_password_box.MaxLength = maximum_pwd_length;
            dob_box.MaxLength = dob_format.Length;
        }
         
        private void Create_account_load(object sender, EventArgs e)
        {

        }
        // wriitng all the logic to create a new account
        private void create_acnt_btn_Click(object sender, EventArgs e)
        {
            // choosing to trim off all the whitespace on each & every field but the pwd (as 
            string username = username_box.Text.Trim();
            string pwd = password_box.Text;
            string confirmed_pwd = confirm_password_box.Text;
            string email = email_box.Text.Trim();
        }
    }
}

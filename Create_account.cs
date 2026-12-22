using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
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
            // 1st, pulling all the text off the interface into variables to work with
            // choosing to trim off all the whitespace on each & every field but the pwd (as whitespace could be a valid pwd piece)
            string username = username_box.Text.Trim();
            string pwd = password_box.Text;
            string confirmed_pwd = confirm_password_box.Text;
            string dob_text = dob_box.Text.Trim();
            string email = email_box.Text.Trim();

            // firstly, need to check if any of the user input boxes are emtpy (which isn't a valid create account step)
            if (username == "" || pwd == "" || confirmed_pwd == "" || dob_text == "" || email == "")
            {
                // tell the user to go back and fill in everything
                error_msg_label.Text = "Fill in every box";
                return; // have to leave the function because the user will have to click teh button again after re-entering
            }

            // now checking the length of entries
            if (username.Length < minimum_username_length || username.Length > maximum_username_length)
            {
                error_msg_label.Text = "Usernames need" + minimum_username_length + " to " + maximum_username_length + " characters.";
                return;
            }
            if (pwd.Length < minimum_pwd_lentgh || pwd.Length > maximum_pwd_length)
            {
                error_msg_label.Text = "Passwords need" + minimum_pwd_lentgh + " to " + maximum_pwd_length + " characters.";
                return;
            }

            // now checking if both the original and re-entered pwds are exactly the same
            if (pwd != confirmed_pwd)
            {
                error_msg_label.Text = "The passwords don't match";
                return;
            }

            // now I'm checking the format on the dob entry, as it needs to be in British format (dd/mm/yyyy) and of a certain length
            // so 31/02/2009 fails because feb doesn't have 31 days for instance
            // using https://learn.microsoft.com/en-us/dotnet/api/system.datetime.tryparseexact?view=net-11.0 for getting the British dtae check
            if (!DateTime.TryParseExact(dob_text, dob_format, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dob))
            {
                error_msg_label.Text = "Enter your date of birth in the format DD/MM/YYYY";
                return;
            }
            // making sure now that the dob is a reasonable age (dead people can't sign up)
            if (dob.Year < earlier_birth_yr || dob >= DateTime.Today)
            {
                error_msg_label.Text = "Enter your date of birth " + earlier_birth_yr + " up to yesterday.";
                return;
            }
            
            // now just running a basic email validation
            if (!email.Contains("@") || !email.Contains("."))
            {
                error_msg_label.Text = "Enter a valid email.";
                return;
            }

            // if every check up to now has passed, the function won't have retunred yet so the error msg can just be cleared
            error_msg_label.Text = "";

            //msg box to inform the user account creation was a success
            MessageBox.Show("all checks passed, account creation connecting in db");
        }
    }
}

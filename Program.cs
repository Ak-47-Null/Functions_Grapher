using System;
using System.Windows.Forms;

namespace DifferentialEquationGrapherPrototype;

internal static class Program
{
    [STAThread]
    private static void Main()
    {

        //ApplicationConfiguration.Initialize();
        //// temporary check to see if db opens & has a User_accounts table
        //int user_account_count = Database_Helper.CountHowManyUserAccounts();
        //MessageBox.Show("Connected to graphing.db successfully! " + user_account_count + " user accounts");

        //// another temp check testing the password demo
        //var hashed_pwd = PasswordHelper.Hash_passwords_together("Password123!");
        //bool correct_accepted_pwd = PasswordHelper.VerifyThePassword("Password123!", hashed_pwd.Hash, hashed_pwd.Salt); // password user typed, hash from db, salt from db
        //bool wrong_accepted_pwd = PasswordHelper.VerifyThePassword("WrongPassword", hashed_pwd.Hash, hashed_pwd.Salt); // password user typed, hash from db, salt from db
        //bool hash_changed = hashed_pwd.Hash != PasswordHelper.Hash_passwords_together("Password123!").Hash;
        //// now testing the wrong password to check if it works as intended when user types in wrong value

        //string hashing_check_text = "correct accepted: " + correct_accepted_pwd + ", wrong accepted: " + wrong_accepted_pwd;
        //MessageBox.Show(hashing_check_text + ", new hash each time: " + hash_changed, "Hashing check");

        // temp preview to show login form
        Login_Form login_preview_test = new Login_Form();
        login_preview_test.ShowDialog();

        Application.Run(new MainForm());
        //
    }
}

using System;
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.Data.Sqlite;

namespace DifferentialEquationGrapherPrototype
{
    //this is designed to be a single class that all parts of the graphing program can use to open Graphing.db
    // the idea is to prevent messy bits of code throughout the program that try to access the db
    internal class Database_Helper
    {
        // Inputting all the db settings up here so there's only 1 place we need to change them
        private const string db_filename = "Graphing.db";
        private const string db_folder_path = "Databases";

        // using microsoft sqlite library to open a connection w/ the db
        public static SqliteConnection OpenUpAConnection() {
            // I need Graphing.db to be copied next to the .exe when the program buils
            string path_of_db = Path.Combine(AppContext.BaseDirectory, db_folder_path, db_filename); // gets current base directory and combines with db filename

            // specifying all the connection settings needed
            SqliteConnectionStringBuilder connection_settings = new SqliteConnectionStringBuilder();
            connection_settings.DataSource = path_of_db;
            connection_settings.Mode = SqliteOpenMode.ReadWrite; // here I'm going to use readwrite so that a wrong path will throw an error instead of creating an empty db, which would cause no problems
            connection_settings.ForeignKeys = true; // turned on for no errors becoz sqlite turns it off by default

            // finally opening up the connection
            SqliteConnection connection_with_graphing_db = new SqliteConnection(connection_settings.ToString());
            connection_with_graphing_db.Open();

            // now sending the connection back to whatever requested it
            return connection_with_graphing_db;

        }


        // this is a test function for counting how many user accounts are present in the UserAccounts db

        public static int CountHowManyUserAccounts()
        {
            // I'm using the keyword "using" here because it closes the connection at the end of the method
            using SqliteConnection connection_with_Graphingdb = OpenUpAConnection(); // calling the function above
            using SqliteCommand count_command = connection_with_Graphingdb.CreateCommand(); // creating a new sql command to run on the db
            count_command.CommandText = "SELECT COUNT(*) FROM User_accounts"; // this is the actul dql to fetch the number of rows/records in the user_accounts table (i.e. num of rows)

            // I'm using ExecuteScalar here because it's for queries that give back exactly 1 value
            object? User_accounts_total_number = count_command.ExecuteScalar();
            return Convert.ToInt32(User_accounts_total_number);
        }
    }
}

using System;
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.Data.Sqlite;

namespace DifferentialEquationGrapherPrototype
{
    internal class Database_Helper
    {
        private const string db_filename = "Graphing.db";
        private const string db_folder_path = "Databases";

        public static SqliteConnection OpenUpAConnection() {
            string path_of_db = Path.Combine(AppContext.BaseDirectory, db_folder_path, db_filename); 

            SqliteConnectionStringBuilder connection_settings = new SqliteConnectionStringBuilder();
            connection_settings.DataSource = path_of_db;
            connection_settings.Mode = SqliteOpenMode.ReadWrite; 
            connection_settings.ForeignKeys = true; 

            SqliteConnection connection_with_graphing_db = new SqliteConnection(connection_settings.ToString());
            connection_with_graphing_db.Open();

            return connection_with_graphing_db;

        }



        public static int CountHowManyUserAccounts()
        {
            using SqliteConnection connection_with_Graphingdb = OpenUpAConnection(); 
            using SqliteCommand count_command = connection_with_Graphingdb.CreateCommand(); 
            count_command.CommandText = "SELECT COUNT(*) FROM User_accounts"; 

           
            object? User_accounts_total_number = count_command.ExecuteScalar();
            return Convert.ToInt32(User_accounts_total_number);
        }
    }
}

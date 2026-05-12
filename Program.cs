using System;
using Microsoft.Data.Sqlite;
using System.Linq;
using Spectre.Console;
using FinanceTrackerUsingSQlite;

namespace FinanceTrackerUsingSQlite
{
    internal class FinanceTracker 
    {
        public const string UserName = "Daunting";
        public static string finance_tracker_connection = "Data Source=Finace_database.db";
        static void Main(string[] args)
        {
            while (true)
            {
                using (var connection = new SqliteConnection("Data Source=Finace_database.db"))
                {
                    connection.Open();
                    var create_tables = connection.CreateCommand();

                    create_tables.CommandText = @"CREATE TABLE IF NOT EXISTS Categories
                 (
                 Id INTEGER PRIMARY KEY AUTOINCREMENT,
                 NAME TEXT NOT NULL UNIQUE
                 );
                 
                 CREATE TABLE IF NOT EXISTS Expenses (
                 Id INTEGER PRIMARY KEY AUTOINCREMENT,
                 AMOUNT REAL NOT NULL,
                 DESCRIPTION TEXT,
                 CATEGORYId INTEGER NOT NULL,
                 CREATEDAt TEXT NOT NULL,


                FOREIGN KEY (CATEGORYId)
                    REFERENCES Categories(Id));

                CREATE TABLE IF NOT EXISTS Budget (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                CATEGORYId INTEGER NOT NULL,
                AMOUNT REAL NOT NULL,
                MONTH INTEGER NOT NULL,
                YEAR INTEGER NOT NULL,
                FOREIGN KEY (CATEGORYId)
                    REFERENCES Categories(Id));
                 ";
                    create_tables.ExecuteNonQuery();

                    connection.Close();
                }
                FinanceBackBoneLogic.AccessCategories();
                FinanceBackBoneLogic.AccessExpenses();
                FinanceBackBoneLogic.AccessBudget();
                FinanceBackBoneLogic.UserMenu();
            }
           
        }
    }
}

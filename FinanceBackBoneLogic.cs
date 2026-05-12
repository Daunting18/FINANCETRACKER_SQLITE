using Microsoft.Data.Sqlite;
using Spectre.Console;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Diagnostics.Contracts;
using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;

namespace FinanceTrackerUsingSQlite
{
    internal class FinanceBackBoneLogic
    {
        public static List<Categories> categories = new();
        public static List<Expenses> expenses = new();
        public static List<Budget> budget_data = new();
        public static HashSet<int> seen_IDs = new();
        public static HashSet<int> seen_Expenses = new();
        public static HashSet<int> check_if_valid = new();
        public static void UserMenu()
        {
            while (true)
            {
                Console.WriteLine($"\n\n\n Welcome {FinanceTracker.UserName}! The Finance Tracker Console App is now running.\n\n\n");

                Console.WriteLine("Please detail your next action: ");

                Console.WriteLine(" 1. CATEGORIES MENU ");
                Console.WriteLine(" 2. EXPENSES MENU ");
                Console.WriteLine(" 3. BUDGET MENU ");
                Console.WriteLine(" 4. REMAINING FUNDS (BY MONTH AND YEAR)");
                Console.WriteLine(" 5. EXIT THE CONSOLE APPLICATION");

                double user_proceed = Validations.TurnToNumberMethod("Enter: ");

                switch (user_proceed)
                {
                    case 1:
                        CategoriesMenu();
                        break;
                    case 2:
                        ExpensesMenu();
                        break;
                    case 3:
                        BudgetMenu();
                        break;
                    case 4:
                        CompareExpensesAndBudget();
                        break;
                    case 5:
                        Console.WriteLine("Exited the application. Thank you!");
                        Environment.Exit(0);
                        break;
                    default:
                        Console.WriteLine("Invalid keyword.");
                        break;
                }
            }


        }

        private static void CategoriesMenu()
        {
            Console.WriteLine("\n\n\n Welcome to the Categories Menu! \n\n\n");

            Console.WriteLine("\n\n Please detail your next action: \n\n");

            Console.WriteLine("1. INSERT");
            Console.WriteLine("2. ACCESS");
            Console.WriteLine("3. DELETE");
            Console.WriteLine("4. UPDATE");

            double user_proceed_categories = Validations.TurnToNumberMethod("Enter: ");

            switch (user_proceed_categories)
            {
                case 1:
                    InsertCategories();
                    AccessCategories();
                     break;
                case 2:

                    DisplayCategories();
                    break;
                case 3:
                    DeleteCategories();
                    AccessCategories();
                    break;
                case 4:
                    UpdateCategories();
                    AccessCategories();
                    break;
                default:
                    Console.WriteLine("Invalid Keyword");
                    CategoriesMenu();
                    break;
            }
        }

        private static void InsertCategories()
        {
            Console.Clear();
            CrudMethods.HelperCRUDCategories("Please enter the NAME of this Category", 0);
            UserMenu();
        }
        public static void AccessCategories()
        {
            Console.Clear();
            using (var connection_access = new SqliteConnection(FinanceTracker.finance_tracker_connection))
            {
                connection_access.Open();
                var command_access = connection_access.CreateCommand();
                command_access.CommandText = "SELECT * FROM Categories";
                command_access.ExecuteNonQuery();
                SqliteDataReader reader_categories = command_access.ExecuteReader();
                if (reader_categories.HasRows)
                {
                    while (reader_categories.Read())
                    {
                        int check_id_if_exists = reader_categories.GetInt32(0);
                        if (seen_IDs.Add(check_id_if_exists))
                        {
                            categories.Add(new Categories
                            {
                                Id = check_id_if_exists,
                                name = reader_categories.GetString(1),
                            });
                        }
                      
                    }
                    
                }
                else
                {
                    Console.WriteLine("No entries recorded");
                    UserMenu();
                }


                connection_access.Close();
            }
            
        }

        public static void DisplayCategories()
        {
            foreach (var data_categories in categories)
            {
                Console.WriteLine($"ID: {data_categories.Id} -- Name: {data_categories.name}");
            }
        }

        private static void DeleteCategories()
        {
            Console.Clear();
            CrudMethods.HelperCRUDCategories("\n\n You are now in the DELETE Menu \n\n", 1);
            UserMenu();
        }
        private static void UpdateCategories()
        {
            Console.Clear();
            CrudMethods.HelperCRUDCategories("\n\n You are now in the UPDATE MENU \n\n", 2);
            UserMenu();
        }

        private static void ExpensesMenu()
        {
            Console.WriteLine("\n\n Welcome to the EXPENSES MENU \n\n");
            Console.WriteLine("Please detail your next action\n");

            Console.WriteLine("1. INSERT DATA");
            Console.WriteLine("2. ACCESS DATA");
            Console.WriteLine("3. DELETE DATA");
            Console.WriteLine("4. UPDATE DATA");
            Console.WriteLine("5. MONTHLY SUMMARY");
            Console.WriteLine("6. MONTHLY SUMMARY BY CATEGORY");


            int action_expenses = Validations.TurnToNumberMethod2("ACTION: ");

            switch (action_expenses)
            {
                case 1:
                    InsertExpenses();
                    AccessExpenses();
                    break;
                case 2:
                    DisplayExpenses();
                    break;
                case 3:
                    DeleteExpenses();
                    AccessExpenses();
                    break;
                case 4:
                    UpdateExpenses();
                    AccessExpenses();
                    break;
                case 5:
                    MonthlyExpenseSummary();
                    break;
                case 6:
                    MonthlyExpenseSummaryByCategory();
                    break;
                default:
                    Console.WriteLine("Invalid Keyword");
                    ExpensesMenu();
                    break;
            }

        }
        private static void InsertExpenses()
        {
            Console.Clear();
            CrudMethods.HelperCRUDExpenses("\n\n You are now in the INSERT Menu \n\n", 0);
            UserMenu();
        }


        public static void AccessExpenses()
        {
            Console.Clear();
            using (var connection_access_expenses = new SqliteConnection(FinanceTracker.finance_tracker_connection))
            {
                connection_access_expenses.Open();
                var accesss_expenses = connection_access_expenses.CreateCommand();
                accesss_expenses.CommandText = "SELECT * FROM Expenses";
                accesss_expenses.ExecuteNonQuery();
                SqliteDataReader reader_expenses = accesss_expenses.ExecuteReader();

                if (reader_expenses.HasRows)
                {
                    while (reader_expenses.Read())
                    {
                        int id_expenses = reader_expenses.GetInt32(0);
                        if (seen_Expenses.Add(id_expenses))
                        {
                            expenses.Add(new Expenses
                            {
                                Id = id_expenses,
                                Amount = reader_expenses.GetDouble(1),
                                Description = reader_expenses.GetString(2),
                                CategoryID = reader_expenses.GetInt32(3),
                                CreatedAt = reader_expenses.GetDateTime(4).ToString("yyyy-MM-dd")
                            });
                        }
                    }
                }
                else
                {
                    Console.WriteLine("No entries recorded");
                    ExpensesMenu();
                }

            }
        }

        public static void DisplayExpenses()
        {
            Console.WriteLine("\n\n -----------------------------------------------------------------------------------------------------------------------------------------\n\n");


            foreach (var expense in expenses)
            {
                var reflect = categories.Where(x => x.Id == expense.CategoryID).Select(x => x.name).FirstOrDefault();

                Console.WriteLine($" ID: {expense.Id} -- AMOUNT: {expense.Amount} -- DESCRIPTION: {expense.Description} -- CategoryID: {expense.CategoryID} -- CategoryName: {reflect} -- CreatedAt: {expense.CreatedAt}");
            }
            Console.WriteLine("\n\n -----------------------------------------------------------------------------------------------------------------------------------------\n\n");
        }

        private static void DeleteExpenses()
        {
            Console.Clear();
            CrudMethods.HelperCRUDExpenses("\n\n You are now in the DELETE Menu \n\n", 1);
            UserMenu();
        }

        private static void UpdateExpenses()
        {
            Console.Clear();
            CrudMethods.HelperCRUDExpenses("\n\n You are now in the UPDATE Menu \n\n", 2);
            UserMenu();
        }

        private static void MonthlyExpenseSummary()
        {
            Console.Clear();
            ExpensesRepository.ExpenseMonthlySummary("\n\n YOU ARE NOW IN THE MONTHLY EXPENSES MENU \n\n");
            UserMenu();
        }

        private static void MonthlyExpenseSummaryByCategory()
        {
            Console.Clear();
            ExpensesRepository.FilterExpensesByCategory("\n\n YOU ARE NOW IN THE MONTHLY EXPENSES BY CATEGORY MENU \n\n");
            UserMenu();
        }

        private static void CompareExpensesAndBudget()
        {
            Console.Clear();
            ExpensesRepository.RemainingFunds("\n\n YOU ARE NOW IN THE COMPARE EXPENSES AND BUDGET MENU \n\n");
            UserMenu();
        }
        private static void BudgetMenu()
        {
            Console.WriteLine("\n\n WELCOME TO THE BUDGET MENU \n\n");

            Console.WriteLine("1. INSERT DATA");
            Console.WriteLine("2. ACCESS DATA");
            Console.WriteLine("3. DELETE DATA");
            Console.WriteLine("4. UPDATE DATA");


            int proceed_budget = Validations.TurnToNumberMethod2("Enter: ");

            switch (proceed_budget)
            {
                case 1:
                    InsertBudget();
                    AccessBudget();
                    break;
                case 2:
                    AccessBudget();
                    break;
                case 3:
                    DeleteBudget();
                    AccessBudget();
                    break;
                case 4:
                    UpdateBudget();
                    AccessBudget();
                    break;
                default:
                    Console.WriteLine("Invalid Keyword");
                    BudgetMenu();
                    break;
            }

        }
        private static void InsertBudget()
        {
            Console.Clear();
            CrudMethods.HelperCRUDBudget("\n\n You are now in the INSERT Menu \n\n", 0);
            UserMenu();
        }

        public static void AccessBudget()
        {
            Console.Clear();
            using (var connection_access_Budget = new SqliteConnection(FinanceTracker.finance_tracker_connection))
            {
                connection_access_Budget.Open();
                var command_access_Budget = connection_access_Budget.CreateCommand();
                command_access_Budget.CommandText = "SELECT * FROM Budget";
                SqliteDataReader reader_access_budget = command_access_Budget.ExecuteReader();
                if (reader_access_budget.HasRows)
                {
                    while (reader_access_budget.Read())
                    {
                        int id_check = reader_access_budget.GetInt32(0);
                        if (check_if_valid.Add(id_check))
                        {
                            budget_data.Add(new Budget
                            {
                                Id = id_check,
                                CategoryId = reader_access_budget.GetInt32(1),
                                Amount = reader_access_budget.GetDouble(2),
                                Month = reader_access_budget.GetInt32(3),
                                Year = reader_access_budget.GetInt32(4),
                            });
                        }
                   
                    }
                }
                else
                {
                    Console.WriteLine("No entries recorded");
                    BudgetMenu();
                }

                connection_access_Budget.Close();
            }

        }

        public static void DisplayBudget()
        {
            foreach (var budget in budget_data)
            {
                var reflect_budget_categoryid_name = categories.Where(x => x.Id == budget.CategoryId).Select(x => x.name).FirstOrDefault();
                string budget_month = Enum.GetName(typeof(Validations.Months), budget.Month);
                Console.WriteLine($"ID: {budget.Id} -- CategoryID:{budget.CategoryId} -- CategoryName: {reflect_budget_categoryid_name} -- Amount: {budget.Amount} -- MONTH: {budget_month} -- YEAR: {budget.Year} ");
            }
        }
        private static void DeleteBudget()
        {
            Console.Clear();
            CrudMethods.HelperCRUDBudget("\n\n You are now in the DELETE Menu \n\n", 1);
        }
        private static void UpdateBudget()
        {
            Console.Clear();
            CrudMethods.HelperCRUDBudget("\n\n You are now in the UPDATE Menu \n\n", 2);
        }


    }
}

using Microsoft.Data.Sqlite;
using Spectre.Console;
using Spectre.Console.Rendering;
using System;
using System.Collections.Generic;
using System.Data;
using System.Reflection;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace FinanceTrackerUsingSQlite
{
    internal class ExpensesRepository
    {
        public static void ExpenseMonthlySummary(string message)
        {
            Console.WriteLine(message);
            using (var connection_ExpenseMonthlySummary = new SqliteConnection(FinanceTracker.finance_tracker_connection))
            {
                connection_ExpenseMonthlySummary.Open();
                using (SqliteCommand command_ExpenseMonthlySummary = new SqliteCommand("SELECT * FROM Expenses WHERE CREATEDAt >= @date_time1 AND CREATEDAt < @date_time2", connection_ExpenseMonthlySummary))
                {
                    int chosen_month = Validations.ValidateMonth("Choose starting month (IN FULL NAME)");
                    int chosen_year = Validations.TurnToNumberMethod2("Please enter the year of the expense allocation");
                    DateTime starting_date = new DateTime(chosen_year, chosen_month, 1);
                    DateTime end_date = starting_date.AddMonths(1);

                    using (SqliteCommand command_EXPENSE_FILTER_DATE = new SqliteCommand("SELECT EXISTS(SELECT 1 FROM Expenses WHERE CREATEDAt >= @starting_date AND CREATEDAt < @end_date)", connection_ExpenseMonthlySummary))
                    {
                        command_EXPENSE_FILTER_DATE.Parameters.AddWithValue("@starting_date", starting_date);
                        command_EXPENSE_FILTER_DATE.Parameters.AddWithValue("@end_date", end_date);
                        if (Convert.ToInt32(command_EXPENSE_FILTER_DATE.ExecuteScalar()) == 0)
                        {
                            Console.WriteLine("No expense starting and ending this month have been recorded");
                            ExpenseMonthlySummary(message);
                            return;
                        }
                    }

                    command_ExpenseMonthlySummary.Parameters.AddWithValue("@date_time1", starting_date);
                    command_ExpenseMonthlySummary.Parameters.AddWithValue("@date_time2", end_date);
                    SqliteDataReader reader_monthly_expenses = command_ExpenseMonthlySummary.ExecuteReader();

                    while (reader_monthly_expenses.Read())
                    {
                        int Id = reader_monthly_expenses.GetInt32(0);
                        double amount = reader_monthly_expenses.GetDouble(1);
                        string created_at = reader_monthly_expenses.GetString(3);

                        Console.WriteLine($"\n ID: {Id} -- AMOUNT: {amount} -- CreatedAt:{created_at} \n");
                    }

                    using (SqliteCommand command_EXPENSE_AMOUNT = new SqliteCommand("SELECT SUM(amount) FROM Expenses WHERE CREATEDAt >= @starting_date AND CREATEDAt < @end_date", connection_ExpenseMonthlySummary))
                    {
                        command_EXPENSE_AMOUNT.Parameters.AddWithValue("@starting_date", starting_date);
                        command_EXPENSE_AMOUNT.Parameters.AddWithValue("@end_date", end_date);

                        SqliteDataReader reader_amount = command_EXPENSE_AMOUNT.ExecuteReader();
                        string month = Enum.GetName(typeof(Validations.Months), chosen_month);
                        if (reader_amount.Read())
                        {
                            double total_amount = reader_amount.GetDouble(0);

                            Console.WriteLine($"TOTAL AMOUNT: {total_amount} -- MONTH: {month} -- YEAR: {chosen_year}");
                        }
                    }

                }
            }
            int again = Validations.TurnToNumberMethod2("(1) DISPLAY AGAIN, (ANY NUMBER) GO BACK TO USER MENU");

            if (again == 1)
            {
                ExpenseMonthlySummary(message);
            }
        }

        public static void FilterExpensesByCategory(string message)
        {
            Console.WriteLine(message);
            using (var connection_Filter_Monthly_Expenses = new SqliteConnection(FinanceTracker.finance_tracker_connection))
            {
                connection_Filter_Monthly_Expenses.Open();
                FinanceBackBoneLogic.AccessCategories();
                int categoryId = Validations.CategoryName_If_Exists("Please enter the category name that you would like to see the monthly expenses allocations: ");
                var reflect_categoryname = FinanceBackBoneLogic.categories.Where(x => x.Id == categoryId).FirstOrDefault();
                int month_filter = Validations.ValidateMonth("Choose starting month");
                string reflect = Enum.GetName(typeof(Validations.Months), month_filter);
                int year_filter = Validations.TurnToNumberMethod2("Please enter the year of the expenses allocation");
                DateTime starting_date = new DateTime(year_filter, month_filter, 1);
                DateTime ending_date = starting_date.AddMonths(1);
                using (SqliteCommand command = new SqliteCommand("SELECT EXISTS(SELECT 1 FROM Expenses WHERE CATEGORYId = @categoryId AND CREATEDAt >= @starting_date AND CREATEDAt < @ending_date) ", connection_Filter_Monthly_Expenses))
                {
                    command.Parameters.AddWithValue("@categoryId", categoryId);
                    command.Parameters.AddWithValue("@starting_date", starting_date);
                    command.Parameters.AddWithValue("@ending_date", ending_date);

                    if (Convert.ToInt32(command.ExecuteScalar()) != 0)
                    {
                        using (SqliteCommand main_cmd = new SqliteCommand("SELECT * FROM Expenses WHERE CATEGORYId = @categoryId AND CREATEDAt >= @starting_date AND CREATEDAt < @ending_date", connection_Filter_Monthly_Expenses))
                        {
                            main_cmd.Parameters.AddWithValue("@categoryId", categoryId);
                            main_cmd.Parameters.AddWithValue("@starting_date", starting_date);
                            main_cmd.Parameters.AddWithValue("@ending_date", ending_date);
                            SqliteDataReader reader = main_cmd.ExecuteReader();
                            while (reader.Read())
                            {
                                int id = reader.GetInt32(0);
                                double amount = reader.GetDouble(1);
                                string description = reader.GetString(2);
                                int categ = reader.GetInt32(3);
                                string createdat = reader.GetString(4);
                                Console.WriteLine($"\n ID: {id} -- AMOUNT: {amount} -- DESCRIPTION: {description} -- CATEGORY NAME:{reflect_categoryname.name} CreatedAt:{createdat} \n");
                            }
                        }
                        using (SqliteCommand sum_cmd = new SqliteCommand("SELECT SUM(amount) FROM Expenses WHERE CATEGORYId = @categoryId AND CREATEDAt >= @starting_date AND CREATEDAt < @ending_date", connection_Filter_Monthly_Expenses))
                        {
                            sum_cmd.Parameters.AddWithValue("@categoryId", categoryId);
                            sum_cmd.Parameters.AddWithValue("@starting_date", starting_date);
                            sum_cmd.Parameters.AddWithValue("@ending_date", ending_date);

                            SqliteDataReader reader_sum = sum_cmd.ExecuteReader();

                            if (reader_sum.Read())
                            {
                                double total_amount = reader_sum.GetDouble(0);

                                Console.WriteLine($"\n\n -----------------{reflect_categoryname.name}: {reflect} {year_filter} ----------------- \n\n");
                                Console.WriteLine();
                                Console.WriteLine($"CATEGORY NAME:{reflect_categoryname.name} -- TOTAL AMOUNT: {total_amount} -- MONTH: {month_filter} -- YEAR: {year_filter}");
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine("Records do not exist");
                        FinanceBackBoneLogic.UserMenu();
                    }

                }
            }
            int again = Validations.TurnToNumberMethod2("(1) DISPLAY AGAIN, (ANY NUMBER) GO BACK TO USER MENU");

            if (again == 1)
            {
                FilterExpensesByCategory(message);
            }
        }
       
    

     public static void RemainingFunds(string message)
        {
            Console.WriteLine(message);
            using (var connection_remaining_funds = new SqliteConnection(FinanceTracker.finance_tracker_connection))
            {
                connection_remaining_funds.Open();
                double total_expenses = 0;
                double total_budget = 0;
                int categoryid = Validations.CategoryName_If_Exists("Please enter the category name that you would like a remaining funds report on: ");
                var reflect_categoryname = FinanceBackBoneLogic.categories.Where(x => x.Id == categoryid).FirstOrDefault();
                int chosen_month = Validations.ValidateMonth("Choose starting month");
                int chosen_year = Validations.TurnToNumberMethod2("Please enter the year: ");
                string reflect = Enum.GetName(typeof(Validations.Months), chosen_month);
                DateTime starting_date = new DateTime(chosen_year, chosen_month, 1);
                DateTime ending_date = starting_date.AddMonths(1);
                using (SqliteCommand check_Expenses = new SqliteCommand("SELECT EXISTS(SELECT * FROM Expenses WHERE CATEGORYId = @categoryId AND CREATEDAt >= @starting_date and CREATEDAt < @ending_date)", connection_remaining_funds))
                {
                    check_Expenses.Parameters.AddWithValue("@categoryId", categoryid);
                    check_Expenses.Parameters.AddWithValue("@starting_date", starting_date);
                    check_Expenses.Parameters.AddWithValue("@ending_date", ending_date);

                    if (Convert.ToInt32(check_Expenses.ExecuteScalar()) == 0)
                    {
                        Console.WriteLine("No expenses within the specified date range exist");
                        RemainingFunds(message);
                        return;
                    }
                }
                using (SqliteCommand command = new SqliteCommand("SELECT * FROM Expenses WHERE CATEGORYId = @categoryId AND CREATEDAt >= @starting_date AND CREATEDAt < @ending_date", connection_remaining_funds))
                {
                    command.Parameters.AddWithValue("@categoryId", categoryid);
                    command.Parameters.AddWithValue("@starting_date", starting_date);
                    command.Parameters.AddWithValue("@ending_date", ending_date);

                    SqliteDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        int id = reader.GetInt32(0);
                        double amount = reader.GetDouble(1);
                        string description = reader.GetString(2);
                        int categ = reader.GetInt32(3);
                        string createdat = reader.GetString(4);
                        Console.WriteLine($"\n ID: {id} -- AMOUNT: {amount} -- DESCRIPTION: {description} -- CATEGORY NAME:{reflect_categoryname.name} CreatedAt:{createdat} \n");
                    }
                }
                using (SqliteCommand sum_cmd = new SqliteCommand("SELECT SUM(amount) FROM Expenses WHERE CATEGORYId = @categoryId AND CREATEDAt >= @starting_date AND CREATEDAt < @ending_date", connection_remaining_funds))
                {
                    sum_cmd.Parameters.AddWithValue("@categoryId", categoryid);
                    sum_cmd.Parameters.AddWithValue("@starting_date", starting_date);
                    sum_cmd.Parameters.AddWithValue("@ending_date", ending_date);

                    SqliteDataReader reader_sum = sum_cmd.ExecuteReader();
                    Console.WriteLine($"\n\n -----------------{reflect_categoryname.name}: {reflect} {chosen_year} ----------------- \n\n");
                    if (reader_sum.Read())
                    {
                        total_expenses += reader_sum.GetDouble(0);

                        Console.WriteLine();
                        Console.WriteLine($"CATEGORY NAME:{reflect_categoryname.name} -- TOTAL AMOUNT: {total_expenses} -- MONTH: {chosen_month} -- YEAR: {chosen_year}");
                    }
                }
                using (SqliteCommand check_sum_budget = new SqliteCommand("SELECT EXISTS(SELECT * FROM Budget WHERE CATEGORYId = @categoryId AND MONTH = @chosen_month AND YEAR = @chosen_year)", connection_remaining_funds))
                {
                    check_sum_budget.Parameters.AddWithValue("@categoryId", categoryid);
                    check_sum_budget.Parameters.AddWithValue("@chosen_month", chosen_month);
                    check_sum_budget.Parameters.AddWithValue("@chosen_year", chosen_year);

                    if (Convert.ToInt32(check_sum_budget.ExecuteScalar()) == 0)
                    {
                        Console.WriteLine("No budgets within the specified date range exist");
                        RemainingFunds(message);
                        return;
                    }
                }
                using (SqliteCommand command_display_budget = new SqliteCommand("SELECT * FROM Budget WHERE CATEGORYId = @categoryId AND MONTH = @chosen_month AND YEAR = @chosen_year", connection_remaining_funds))
                {
                    command_display_budget.Parameters.AddWithValue("@categoryId", categoryid);
                    command_display_budget.Parameters.AddWithValue("@chosen_month", chosen_month);
                    command_display_budget.Parameters.AddWithValue("@chosen_year", chosen_year);

                    SqliteDataReader reader = command_display_budget.ExecuteReader();
                    while (reader.Read())
                    {
                        int id = reader.GetInt32(0);
                        double amount = reader.GetDouble(1);
                        int month = reader.GetInt32(2);
                        int year = reader.GetInt32(3);
                        Console.WriteLine($"\n ID: {id} -- AMOUNT: {amount} -- CATEGORY NAME:{reflect_categoryname.name} DATE ALLOCATION:{chosen_month} {chosen_year} \n");
                    }
                }
                using (SqliteCommand sum_budget = new SqliteCommand("SELECT SUM(amount) FROM Budget WHERE CATEGORYId = @categoryId AND MONTH = @chosen_month AND YEAR = @chosen_year", connection_remaining_funds))
                {
                    sum_budget.Parameters.AddWithValue("@categoryId", categoryid);
                    sum_budget.Parameters.AddWithValue("@chosen_month", chosen_month);
                    sum_budget.Parameters.AddWithValue("@chosen_year", chosen_year);
                    SqliteDataReader reader = sum_budget.ExecuteReader();
                    
                    if (reader.Read())
                    {
                        total_budget += reader.GetDouble(0);

                        Console.WriteLine($"\n\n -----------------{reflect_categoryname.name}: {reflect} {chosen_year} ----------------- \n\n");
                        Console.WriteLine();
                        Console.WriteLine($"CATEGORY NAME:{reflect_categoryname.name} -- TOTAL AMOUNT: {total_budget} -- MONTH: {chosen_month} -- YEAR: {chosen_year}");
                    }
                }
                double remaining_funds_for_specific_month = total_budget - total_expenses;
                Console.WriteLine($"CURRENT AMOUNT OF FUNDS: {remaining_funds_for_specific_month}");
                connection_remaining_funds.Close();
            }
            int again = Validations.TurnToNumberMethod2("(1) DISPLAY AGAIN, (ANY NUMBER) GO BACK TO USER MENU");

            if (again == 1)
            {
                FilterExpensesByCategory(message);
            }

        }
    }
}
    
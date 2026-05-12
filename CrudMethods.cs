using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Text;

namespace FinanceTrackerUsingSQlite
{
    internal class CrudMethods
    {
        public static void HelperCRUDCategories(string message, int which_crud)
        {
            Console.WriteLine(message);
            using (var connection_CRUDCategories = new SqliteConnection(FinanceTracker.finance_tracker_connection))
            {
                string[] queries = { "INSERT INTO Categories (name) VALUES (@name)",
                    "DELETE FROM Categories WHERE Id = @Id",
                    "UPDATE Categories SET name = @name WHERE Id = @Id" };
                connection_CRUDCategories.Open();
                using (SqliteCommand command_CRUD = new SqliteCommand(queries[which_crud], connection_CRUDCategories))
                {
                    switch (which_crud)
                    {
                        case 0:
                            string name_input = Console.ReadLine();
                            command_CRUD.Parameters.AddWithValue("@name", name_input);
                            break;
                        case 1:
                            FinanceBackBoneLogic.AccessCategories();
                            Console.WriteLine("Please enter the ID of the category that you wish to erase: )");
                            int delete_Id = Validations.TurnToNumberMethod2("ID: ");
                            using (SqliteCommand delete_matched_ID = new SqliteCommand(queries[1], connection_CRUDCategories))
                            {
                                delete_matched_ID.Parameters.AddWithValue("@Id", delete_Id);
                                if (Convert.ToInt32(delete_matched_ID.ExecuteNonQuery()) == 0)
                                {
                                    Console.WriteLine("Entry of such ID does not exist");
                                    HelperCRUDCategories(message, which_crud);
                                    return;
                                }
                            }
                            command_CRUD.Parameters.AddWithValue("@Id", delete_Id);
                            break;
                        case 2:
                            FinanceBackBoneLogic.AccessCategories();
                            Console.WriteLine("Please enter the ID of the category that you wish to update");
                            int user_update_ID = Validations.TurnToNumberMethod2("ID: ");
                            using (SqliteCommand check = new SqliteCommand("SELECT EXISTS(SELECT 1 FROM Categories WHERE Id = @Id)", connection_CRUDCategories))
                            {
                                check.Parameters.AddWithValue("@Id", user_update_ID);
                                if (Convert.ToInt32(check.ExecuteScalar()) == 0)
                                {
                                    Console.WriteLine("No data entry of such ID exists");
                                    HelperCRUDCategories(message, which_crud);
                                    return;
                                }
                            }
                            Console.WriteLine("Enter new NAME for this Category");
                            string name_change = Console.ReadLine();
                            command_CRUD.Parameters.AddWithValue("@Id", user_update_ID);
                            command_CRUD.Parameters.AddWithValue("@name", name_change);
                            break;
                    }
                    command_CRUD.ExecuteNonQuery();
                    Console.WriteLine("\n\n OPERATION: Successful \n\n");
                }


            }
        }

        public static void HelperCRUDExpenses(string message, int which_crud)
        {
            Console.WriteLine(message);

            string[] queries =
                { "INSERT INTO Expenses (amount, description, categoryid, createdat) VALUES (@amount, @description, @categoryid, @createdat)",
                  "DELETE FROM Expenses WHERE Id = @Id",
                  "UPDATE Expenses SET amount = @amount, description = @description, categoryid = @categoryid, createdat = @createdat"
                };

            using (var connection_CRUDExpenses = new SqliteConnection(FinanceTracker.finance_tracker_connection))
            {
                connection_CRUDExpenses.Open();
                using (SqliteCommand command_CRUDExpenses = new SqliteCommand(queries[which_crud], connection_CRUDExpenses))
                {
                    switch (which_crud)
                    {
                        case 0:
                            FinanceBackBoneLogic.AccessCategories();
                            double amount_expenses = Validations.TurnToNumberMethod("Please enter the amount of the expense");
                            string description_expenses = Validations.LimitCharacters("Please enter the description of this expense");
                            int categoryId = Validations.TurnToNumberMethod2("CategoryID: ");
                            int validated_categoryId = Validations.ValidateCategoryID(categoryId);
                            string createdat = Validations.Validate_Date();
                            command_CRUDExpenses.Parameters.AddWithValue("@amount", amount_expenses);
                            command_CRUDExpenses.Parameters.AddWithValue("@description", description_expenses);
                            command_CRUDExpenses.Parameters.AddWithValue("@categoryid", validated_categoryId);
                            command_CRUDExpenses.Parameters.AddWithValue("@createdat", createdat);
                            break;
                        case 1:
                            FinanceBackBoneLogic.AccessExpenses();
                            Console.WriteLine("Please enter the ID of the entry expense that you wish to erase");
                            int delete_expense_ID = Validations.TurnToNumberMethod2("ID: ");
                            using (SqliteCommand checking = new SqliteCommand(queries[1], connection_CRUDExpenses))
                            {
                                checking.Parameters.AddWithValue("@Id", delete_expense_ID);

                                if (Convert.ToInt32(checking.ExecuteNonQuery()) == 0)
                                {
                                    Console.WriteLine("A data entry of such ID does not exist");
                                    HelperCRUDExpenses(message, which_crud);
                                    return;
                                }
                            }
                            command_CRUDExpenses.Parameters.AddWithValue("@Id", delete_expense_ID);
                            break;
                        case 2:
                            FinanceBackBoneLogic.AccessExpenses();
                            int update_expense_ID = Validations.TurnToNumberMethod2("ID: ");
                            using (SqliteCommand command_check = new SqliteCommand("SELECT EXISTS(SELECT 1 FROM Expenses WHERE Id = @Id)", connection_CRUDExpenses))
                            {
                                command_check.Parameters.AddWithValue("@Id", update_expense_ID);
                                if (Convert.ToInt32(command_check.ExecuteScalar()) == 0)
                                {
                                    Console.WriteLine("A data entry of such ID does not exist");
                                    HelperCRUDExpenses(message, which_crud);
                                    return;
                                }
                            }
                            double amount_expenses_updated = Validations.TurnToNumberMethod("Please enter the amount of the expense");
                            string description_expenses_updated = Validations.LimitCharacters("Please enter the description of this expense");
                            int categoryId_updated = Validations.TurnToNumberMethod2("ID: ");
                            int validated_categoryId_updated = Validations.ValidateCategoryID(categoryId_updated);
                            string createdat_updated = Validations.Validate_Date();
                            command_CRUDExpenses.Parameters.AddWithValue("@amount", amount_expenses_updated);
                            command_CRUDExpenses.Parameters.AddWithValue("@description", description_expenses_updated);
                            command_CRUDExpenses.Parameters.AddWithValue("@categoryid", categoryId_updated);
                            command_CRUDExpenses.Parameters.AddWithValue("@createdat", createdat_updated);
                            break;
                    }
                    command_CRUDExpenses.ExecuteNonQuery();
                    Console.WriteLine("\n\n OPERATION: Successful \n\n");
                }
            }
        }

        public static void HelperCRUDBudget(string message, int which_crud)
        {
            using (var connection_CRUDBudget = new SqliteConnection(FinanceTracker.finance_tracker_connection))
            {
                Console.WriteLine(message);
                string[] queries =
               { "INSERT INTO Budget (categoryid, amount, month, year) VALUES (@categoryid, @amount, @month, @year)",
                  "DELETE FROM Budget WHERE Id = @Id",
                  "UPDATE Budget SET categoryid = @categoryid, amount = @amount, month = @month, year = @year"
                };

                connection_CRUDBudget.Open();
                using (SqliteCommand command_CRUDBudget = new SqliteCommand(queries[which_crud], connection_CRUDBudget))
                {
                    switch (which_crud)
                    {
                        case 0:
                            FinanceBackBoneLogic.AccessCategories();
                            int categoryId_budget = Validations.TurnToNumberMethod2("Please enter your category ID");
                            int validated_categoryId = Validations.ValidateCategoryID(categoryId_budget);
                            double amount = Validations.TurnToNumberMethod("Please enter the amount limit for this budget allocation");
                            int month = Validations.ValidateMonth("Choose month:");
                            int year = Validations.TurnToNumberMethod2("Choose year");
                            command_CRUDBudget.Parameters.AddWithValue("@categoryid", validated_categoryId);
                            command_CRUDBudget.Parameters.AddWithValue("@amount", amount);
                            command_CRUDBudget.Parameters.AddWithValue("@month", month);
                            command_CRUDBudget.Parameters.AddWithValue("@year", year);
                            break;
                        case 1:
                            FinanceBackBoneLogic.AccessBudget();
                            int delete_id = Validations.TurnToNumberMethod2("Please enter the ID of the data entry you wish to erase");
                            using (SqliteCommand command_check_delete_budget = new SqliteCommand(queries[which_crud], connection_CRUDBudget))
                            {
                                command_check_delete_budget.Parameters.AddWithValue("@Id", delete_id);
                                if (Convert.ToInt32(command_check_delete_budget.ExecuteNonQuery()) == 0)
                                {
                                    Console.WriteLine("No ID of such entry exists");
                                    HelperCRUDBudget(message, which_crud);
                                    return;
                                }

                            }
                            command_CRUDBudget.Parameters.AddWithValue("@Id", delete_id);
                            break;
                        case 2:
                            FinanceBackBoneLogic.AccessBudget();
                            int update_ID = Validations.TurnToNumberMethod2("Please enter the ID of the budget allocation that you would like to update");
                            using (SqliteCommand command_check_update_budget = new SqliteCommand("SELECT EXISTS(SELECT 1 FROM Budget WHERE Id = @Id)", connection_CRUDBudget))
                            {
                                command_check_update_budget.Parameters.AddWithValue("@Id", update_ID);
                                if (Convert.ToInt32(command_check_update_budget.ExecuteScalar()) == 0)
                                {
                                    Console.WriteLine("No ID of such entry exists");
                                    HelperCRUDBudget(message, which_crud);
                                    return;
                                }
                            }
                            int update_budget_categoryid = Validations.TurnToNumberMethod2("Please enter the updated CATEGORYID: ");
                            int validated_update_categoryId = Validations.ValidateCategoryID(update_budget_categoryid);
                            double update_budget_amountlimit = Validations.TurnToNumberMethod("Please enter the updated Amount Limit: ");
                            int update_month = Validations.ValidateMonth("Choose updated month: ");
                            int update_year = Validations.TurnToNumberMethod2("Choose updated year: ");
                            command_CRUDBudget.Parameters.AddWithValue("@Id", update_ID);
                            command_CRUDBudget.Parameters.AddWithValue("@categoryid", validated_update_categoryId);
                            command_CRUDBudget.Parameters.AddWithValue("@amount", update_budget_amountlimit);
                            command_CRUDBudget.Parameters.AddWithValue("@year", update_year);
                            break;
                    }
                    command_CRUDBudget.ExecuteNonQuery();
                    Console.WriteLine("\n\n OPERATION: Successful \n\n");
                }

            }
        }
    }
}
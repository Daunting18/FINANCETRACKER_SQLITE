using Microsoft.Data.Sqlite;
using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace FinanceTrackerUsingSQlite
{
    internal class Validations
    {
        public enum Months
        {
            January = 1, 
            February = 2,
            March = 3,
            April= 4,
            May = 5,
            June = 6,
            July = 7,
            August = 8,
            September = 9,
            October= 10,
            November = 11,
            December = 12
        }

        public static int ValidateCategoryID(int id_subject_to_validation)
        {
            while (!FinanceBackBoneLogic.categories.Any(x=> x.Id == id_subject_to_validation))
            {
                Console.WriteLine("This category ID does not exist in the database");
                id_subject_to_validation = Convert.ToInt32(Console.ReadLine());
            }

            var name_display = FinanceBackBoneLogic.categories.FirstOrDefault(x => x.Id == id_subject_to_validation);

            Console.WriteLine($"Category ID: {id_subject_to_validation} -- CategoryName: {name_display.name}");
            return id_subject_to_validation;
        }

        public static int CategoryName_If_Exists(string message)
        {
            while (true)
            {
                Console.WriteLine(message);
                string category_name = Console.ReadLine();
                var categz = FinanceBackBoneLogic.categories.FirstOrDefault(x => x.name == category_name);
                if (categz != null)
                {
                    return categz.Id;
                }
                Console.WriteLine("\n The CATEGORY NAME you entered does not exist!\n");
            }
            
        }

        public static string LimitCharacters(string warning)
        {
            Console.WriteLine(warning);

            string to_be_shortened = Console.ReadLine();

            while (to_be_shortened.Length >= 30 && to_be_shortened != null)
            {
                Console.WriteLine("Descriptions are limited to 30 characters. Use them wisely.");
                to_be_shortened = Console.ReadLine();
            }
            return to_be_shortened;
        }
        public static double TurnToNumberMethod(string message)
        {
            Console.WriteLine(message);
            double result;

            string user_input = Console.ReadLine();

            while (!Double.TryParse(user_input, out result))
            {
                Console.WriteLine("Please enter a number");
                user_input = Console.ReadLine();

            }
            result = Convert.ToDouble(user_input);
            return result;
        }
        public static int TurnToNumberMethod2(string message)
        {
            int result;

            Console.WriteLine(message);

            string user_input = Console.ReadLine();
            
            while (!int.TryParse(user_input, out result))
            {
                Console.WriteLine("Please enter a number");
                user_input = Console.ReadLine();
            }

            result = Convert.ToInt32(user_input);
            return result;
        }
        public static string Validate_Date()
        {
            DateTime date;
            Console.WriteLine("Please enter the date: (YYYY-MM-DD)");
            string user_input = Console.ReadLine();
            while (!DateTime.TryParseExact(user_input, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
            {
                Console.WriteLine("Please enter the date in the proper format: (e.g, 2026-05-04)");
                user_input = Console.ReadLine();
            }
            string date_return = date.ToString("yyyy-MM-dd");
            return date_return;
        }

        public static int ValidateMonth(string message)
        {

            Console.WriteLine(message);
            string user_input = Console.ReadLine();

            Months selectedMonth;

            while(!Enum.TryParse(user_input, true, out selectedMonth))
            {
                Console.WriteLine("Please enter a valid month: ");
                user_input= Console.ReadLine();
            }
            int select = (int)selectedMonth;

            return select;

        }


    }
}

using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace FinanceTrackerUsingSQlite
{
    internal interface Objects
    {
        public int Id { get; set; }
        public string name { get; set; }
    }
    internal class Categories:Objects
    {
        public string name { get; set; }
        public int Id { get; set; }
    }

    internal class Expenses
    {
        public int Id { get; set; }
        public double Amount { get; set; }

        public string Description { get; set; }

        public int CategoryID { get; set; }

        public string CreatedAt { get; set; }
    }

    internal class ExpensesMonthly
    {
        public int Id { get; set; }
        public double Amount { get; set; }
        public DateTime CreatedAt { get; set; }
    }


    internal class Budget
    {
        public int Id { get; set; }
        public int CategoryId { get; set; }
        public double Amount { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }


    }
}

using System;

class Program
{
    // Constants
    const string INCOME_TYPE = "Income";
    const string EXPENSE_TYPE = "Expense";
    const double TAX_RATE = 0.15;
    const double DAILY_BUDGET = 100.00;
    const int DAYS_IN_MONTH = 30;
    const int MAX_TRANSACTIONS = 50;

    // Arrays for storing transactions
    static string[] descriptions = new string[MAX_TRANSACTIONS];
    static double[] amounts = new double[MAX_TRANSACTIONS];
    static string[] types = new string[MAX_TRANSACTIONS];
    static string[] categories = new string[MAX_TRANSACTIONS];
    static string[] dates = new string[MAX_TRANSACTIONS];
    static int transactionCount = 0;

    // Totals
    static double totalIncome = 0;
    static double totalExpenses = 0;

    static void Main(string[] args)
    {
        bool isRunning = true;

        while (isRunning)
        {
            DisplayMenu();
            int choice = GetValidInteger("Enter your choice (1-6): ", 1, 6);

            Console.Clear();

            switch (choice)
            {
                case 1:
                    AddIncome();
                    break;
                case 2:
                    AddExpense();
                    break;
                case 3:
                    DisplayAllTransactions();
                    break;
                case 4:
                    DisplaySummary();
                    break;
                case 5:
                    SearchTransactions();
                    break;
                case 6:
                    DisplayExitMessage();
                    isRunning = false;
                    break;
            }

            if (isRunning)
            {
                Console.WriteLine("\n[Press any key to continue...]");
                Console.ReadKey();
                Console.Clear();
            }
        }
    }

    // ==================== MENU METHODS ====================

    static void DisplayMenu()
    {
        Console.WriteLine("╔════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║         PERSONAL FINANCE TRACKER v7.0                      ║");
        Console.WriteLine("╠════════════════════════════════════════════════════════════╣");
        Console.WriteLine("║  Welcome! Track your finances with ease.                   ║");
        Console.WriteLine("╚════════════════════════════════════════════════════════════╝");
        Console.WriteLine();
        Console.WriteLine("MAIN MENU:");
        Console.WriteLine("  1. Add Income");
        Console.WriteLine("  2. Add Expense");
        Console.WriteLine("  3. View All Transactions");
        Console.WriteLine("  4. View Summary");
        Console.WriteLine("  5. Search Transactions");
        Console.WriteLine("  6. Exit");
        Console.WriteLine();
    }

    // ==================== ADD TRANSACTION METHODS ====================

    static void AddIncome()
    {
        Console.WriteLine("═══════════════════════════════════════");
        Console.WriteLine("           ADD INCOME");
        Console.WriteLine("═══════════════════════════════════════");
        Console.WriteLine();

        if (transactionCount >= MAX_TRANSACTIONS)
        {
            Console.WriteLine("✗ Error: Maximum transaction limit reached!");
            return;
        }

        string description = GetNonEmptyString("Enter description: ");
        double amount = GetValidAmount();
        string category = GetIncomeCategory();
        string date = GetDate();

        // Store transaction
        descriptions[transactionCount] = description;
        amounts[transactionCount] = amount;
        types[transactionCount] = INCOME_TYPE;
        categories[transactionCount] = category;
        dates[transactionCount] = date;
        transactionCount++;

        // Update totals
        totalIncome += amount;

        // Display confirmation
        DisplayTransactionConfirmation(description, amount, INCOME_TYPE, category, date);

        // Display tax information
        DisplayTaxInfo(amount);
    }

    static void AddExpense()
    {
        Console.WriteLine("═══════════════════════════════════════");
        Console.WriteLine("           ADD EXPENSE");
        Console.WriteLine("═══════════════════════════════════════");
        Console.WriteLine();

        if (transactionCount >= MAX_TRANSACTIONS)
        {
            Console.WriteLine("✗ Error: Maximum transaction limit reached!");
            return;
        }

        string description = GetNonEmptyString("Enter description: ");
        double amount = GetValidAmount();

        // Budget alert
        if (!CheckBudgetAlert(amount))
        {
            Console.WriteLine("\nTransaction cancelled.");
            return;
        }

        string category = GetExpenseCategory();
        string date = GetDate();

        // Store transaction
        descriptions[transactionCount] = description;
        amounts[transactionCount] = amount;
        types[transactionCount] = EXPENSE_TYPE;
        categories[transactionCount] = category;
        dates[transactionCount] = date;
        transactionCount++;

        // Update totals
        totalExpenses += amount;

        // Display confirmation
        DisplayTransactionConfirmation(description, amount, EXPENSE_TYPE, category, date);
    }

    // ==================== INPUT METHODS ====================

    static string GetNonEmptyString(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(input))
            {
                return input.Trim();
            }

            Console.WriteLine("✗ Error: Input cannot be empty. Please try again.");
        }
    }

    static double GetValidAmount()
    {
        while (true)
        {
            Console.Write("Enter amount: $");
            string input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("✗ Error: Amount cannot be empty!");
                continue;
            }

            if (!double.TryParse(input, out double amount))
            {
                Console.WriteLine("✗ Error: Amount must be a valid number!");
                continue;
            }

            if (amount <= 0)
            {
                Console.WriteLine("✗ Error: Amount must be positive!");
                continue;
            }

            if (amount > 1000000)
            {
                Console.WriteLine("✗ Error: Amount too large (max $1,000,000)!");
                continue;
            }

            Console.WriteLine($"✓ Valid amount: ${amount:F2}");
            return amount;
        }
    }

    static int GetValidInteger(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();

            if (int.TryParse(input, out int result))
            {
                if (result >= min && result <= max)
                {
                    return result;
                }
                Console.WriteLine($"✗ Please enter a number between {min} and {max}.");
            }
            else
            {
                Console.WriteLine("✗ Invalid input. Please enter a valid number.");
            }
        }
    }

    static string GetIncomeCategory()
    {
        Console.WriteLine("\nSelect Income Category:");
        Console.WriteLine("  1. Salary");
        Console.WriteLine("  2. Freelance");
        Console.WriteLine("  3. Investment");
        Console.WriteLine("  4. Gift");
        Console.WriteLine("  5. Other");

        int choice = GetValidInteger("Choice: ", 1, 5);

        string category = choice switch
        {
            1 => "Salary",
            2 => "Freelance",
            3 => "Investment",
            4 => "Gift",
            5 => "Other",
            _ => "Other"
        };

        Console.WriteLine($"✓ Category: {category}");
        return category;
    }

    static string GetExpenseCategory()
    {
        Console.WriteLine("\nSelect Expense Category:");
        Console.WriteLine("  1. Food");
        Console.WriteLine("  2. Transport");
        Console.WriteLine("  3. Bills");
        Console.WriteLine("  4. Entertainment");
        Console.WriteLine("  5. Shopping");
        Console.WriteLine("  6. Other");

        int choice = GetValidInteger("Choice: ", 1, 6);

        string category = choice switch
        {
            1 => "Food",
            2 => "Transport",
            3 => "Bills",
            4 => "Entertainment",
            5 => "Shopping",
            6 => "Other",
            _ => "Other"
        };

        Console.WriteLine($"✓ Category: {category}");
        return category;
    }

    static string GetDate()
    {
        Console.Write("\nEnter date (YYYY-MM-DD) or press Enter for today: ");
        string input = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(input))
        {
            string today = DateTime.Now.ToString("yyyy-MM-dd");
            Console.WriteLine($"✓ Using today's date: {today}");
            return today;
        }

        if (input.Length == 10 && input[4] == '-' && input[7] == '-')
        {
            Console.WriteLine($"✓ Date set to: {input}");
            return input;
        }

        Console.WriteLine("⚠ Invalid format. Using today's date.");
        return DateTime.Now.ToString("yyyy-MM-dd");
    }

    // ==================== VALIDATION METHODS ====================

    static bool CheckBudgetAlert(double amount)
    {
        if (amount <= DAILY_BUDGET)
        {
            double remaining = DAILY_BUDGET - amount;
            Console.WriteLine($"\n✓ Within budget. ${remaining:F2} remaining for today.");
            return true;
        }

        double excess = amount - DAILY_BUDGET;

        if (excess > 100)
        {
            Console.WriteLine($"\n🔴 ALERT: Expense ${amount:F2} exceeds daily budget by ${excess:F2}!");
            Console.WriteLine("This is a significant overspend.");
            Console.Write("\nAre you sure you want to proceed? (yes/no): ");
            string confirmation = Console.ReadLine().ToLower().Trim();

            return confirmation == "yes" || confirmation == "y";
        }
        else
        {
            Console.WriteLine($"\n🟡 Warning: Expense ${amount:F2} exceeds daily budget by ${excess:F2}");
            return true;
        }
    }

    // ==================== DISPLAY METHODS ====================

    static void DisplayTransactionConfirmation(string description, double amount, 
                                              string type, string category, string date)
    {
        Console.WriteLine();
        Console.WriteLine("════════════════════════════════════════");
        Console.WriteLine("      TRANSACTION RECORDED");
        Console.WriteLine("════════════════════════════════════════");
        
        string icon = type == INCOME_TYPE ? "+" : "-";
        Console.WriteLine($"Description: {description}");
        Console.WriteLine($"Amount:      {icon}${amount:F2}");
        Console.WriteLine($"Type:        {type}");
        Console.WriteLine($"Category:    {category}");
        Console.WriteLine($"Date:        {date}");
        Console.WriteLine("════════════════════════════════════════");
    }

    static void DisplayTaxInfo(double amount)
    {
        double taxAmount = amount * TAX_RATE;
        double netAmount = amount - taxAmount;

        Console.WriteLine();
        Console.WriteLine("════════════════════════════════════════");
        Console.WriteLine("       TAX CALCULATION");
        Console.WriteLine("════════════════════════════════════════");
        Console.WriteLine($"Gross Amount: ${amount:F2}");
        Console.WriteLine($"Tax Rate:     {TAX_RATE * 100:F0}%");
        Console.WriteLine($"Tax Amount:   ${taxAmount:F2}");
        Console.WriteLine($"Net Amount:   ${netAmount:F2}");
        Console.WriteLine("════════════════════════════════════════");
    }

    static void DisplayAllTransactions()
    {
        Console.WriteLine("════════════════════════════════════════════════════════════");
        Console.WriteLine("                    ALL TRANSACTIONS");
        Console.WriteLine("════════════════════════════════════════════════════════════");

        if (transactionCount == 0)
        {
            Console.WriteLine("\nNo transactions recorded yet.");
            Console.WriteLine();
            return;
        }

        Console.WriteLine($"{"No.",-5} {"Date",-12} {"Type",-10} {"Category",-15} {"Amount",12}");
        Console.WriteLine(new string('─', 60));

        for (int i = 0; i < transactionCount; i++)
        {
            string icon = types[i] == INCOME_TYPE ? "+" : "-";
            Console.WriteLine($"{i + 1,-5} {dates[i],-12} {types[i],-10} {categories[i],-15} {icon}${amounts[i],10:F2}");
        }

        Console.WriteLine("════════════════════════════════════════════════════════════");
        Console.WriteLine($"Total Transactions: {transactionCount}");
        Console.WriteLine("════════════════════════════════════════════════════════════");
    }

    static void DisplaySummary()
    {
        Console.WriteLine("════════════════════════════════════════════════════════════");
        Console.WriteLine("                   FINANCIAL SUMMARY");
        Console.WriteLine("════════════════════════════════════════════════════════════");
        Console.WriteLine();

        if (transactionCount == 0)
        {
            Console.WriteLine("No transactions recorded yet.");
            Console.WriteLine();
            return;
        }

        // Transaction Overview
        Console.WriteLine("Transaction Overview:");
        Console.WriteLine($"  Total Transactions:           {transactionCount}");
        if (transactionCount > 0)
        {
            Console.WriteLine($"  Date Range:                   {dates[0]} to {dates[transactionCount - 1]}");
        }
        Console.WriteLine();

        // Financial Position
        double balance = totalIncome - totalExpenses;
        Console.WriteLine("Financial Position:");
        Console.WriteLine($"  Total Income:           {totalIncome,12:C}");
        Console.WriteLine($"  Total Expenses:         {totalExpenses,12:C}");
        Console.WriteLine($"  {new string('─', 38)}");
        Console.WriteLine($"  Balance:                {balance,12:C}");
        Console.WriteLine();

        // Status
        string status = balance >= 0 ? "✓ POSITIVE BALANCE" : "✗ NEGATIVE BALANCE";
        Console.WriteLine($"  Status: {status}");
        Console.WriteLine();

        // Balance Status Message
        DisplayBalanceStatus(balance);
        Console.WriteLine();

        // Breakdown by Type
        Console.WriteLine("Breakdown by Type:");
        if (totalIncome + totalExpenses > 0)
        {
            double incomePercent = (totalIncome / (totalIncome + totalExpenses)) * 100;
            double expensePercent = (totalExpenses / (totalIncome + totalExpenses)) * 100;

            Console.WriteLine($"  Income:      {totalIncome,10:C}  ({incomePercent:F1}%)  {GetBar(incomePercent)}");
            Console.WriteLine($"  Expenses:    {totalExpenses,10:C}  ({expensePercent:F1}%)  {GetBar(expensePercent)}");
        }
        Console.WriteLine();

        // Category Breakdown
        DisplayCategoryBreakdown();

        // Transaction Statistics
        DisplayStatistics();

        // Budget Analysis
        DisplayBudgetAnalysis();

        // Recent Transactions
        DisplayRecentTransactions(3);

        Console.WriteLine("════════════════════════════════════════════════════════════");
    }

    static void DisplayBalanceStatus(double balance)
    {
        if (balance > 1000)
        {
            Console.WriteLine("✓✓ Excellent! Strong financial position.");
        }
        else if (balance > 0)
        {
            Console.WriteLine("✓ Good. Positive balance maintained.");
        }
        else if (balance == 0)
        {
            Console.WriteLine("⚠ Breaking even. Consider saving more.");
        }
        else if (balance > -500)
        {
            Console.WriteLine("⚠ Warning: Negative balance. Review expenses.");
        }
        else
        {
            Console.WriteLine("🔴 Critical: Significant deficit. Immediate action needed!");
        }

        // Expense ratio advice
        if (totalIncome > 0)
        {
            double expenseRatio = totalExpenses / totalIncome;

            if (expenseRatio > 1.0)
            {
                Console.WriteLine("🔴 Alert: Spending exceeds income!");
            }
            else if (expenseRatio > 0.8)
            {
                Console.WriteLine("🟡 Warning: Spending at 80%+ of income.");
            }
            else if (expenseRatio > 0.5)
            {
                Console.WriteLine("🟢 OK: Moderate spending level.");
            }
            else
            {
                Console.WriteLine("✓✓ Excellent: Low spending relative to income.");
            }
        }
    }

    static void DisplayCategoryBreakdown()
    {
        Console.WriteLine("Category Breakdown:");
        Console.WriteLine($"  {"Category",-20} {"Count",8} {"Amount",12} {"Percent",10}");
        Console.WriteLine($"  {new string('─', 52)}");

        // Income categories
        Console.WriteLine("  Income:");
        DisplayCategoryTotals(INCOME_TYPE, totalIncome);

        Console.WriteLine();
        Console.WriteLine("  Expenses:");
        DisplayCategoryTotals(EXPENSE_TYPE, totalExpenses);

        Console.WriteLine();
    }

    static void DisplayCategoryTotals(string transactionType, double typeTotal)
    {
        // Count unique categories for this type
        string[] uniqueCategories = new string[MAX_TRANSACTIONS];
        int uniqueCount = 0;

        for (int i = 0; i < transactionCount; i++)
        {
            if (types[i] == transactionType)
            {
                bool found = false;
                for (int j = 0; j < uniqueCount; j++)
                {
                    if (uniqueCategories[j] == categories[i])
                    {
                        found = true;
                        break;
                    }
                }
                if (!found)
                {
                    uniqueCategories[uniqueCount] = categories[i];
                    uniqueCount++;
                }
            }
        }

        // Display each category
        for (int i = 0; i < uniqueCount; i++)
        {
            string category = uniqueCategories[i];
            int count = 0;
            double total = 0;

            for (int j = 0; j < transactionCount; j++)
            {
                if (types[j] == transactionType && categories[j] == category)
                {
                    count++;
                    total += amounts[j];
                }
            }

            double percent = typeTotal > 0 ? (total / typeTotal) * 100 : 0;
            Console.WriteLine($"    {category,-18} {count,8} {total,12:C} {percent,9:F1}%");
        }
    }

    static void DisplayStatistics()
    {
        Console.WriteLine("Transaction Statistics:");

        double averageTransaction = transactionCount > 0 ? 
            (totalIncome + totalExpenses) / transactionCount : 0;
        Console.WriteLine($"  Average Transaction:      {averageTransaction,12:C}");

        // Find largest and smallest
        if (transactionCount > 0)
        {
            int largestIndex = 0;
            int smallestIndex = 0;

            for (int i = 1; i < transactionCount; i++)
            {
                if (amounts[i] > amounts[largestIndex])
                    largestIndex = i;
                if (amounts[i] < amounts[smallestIndex])
                    smallestIndex = i;
            }

            Console.WriteLine($"  Largest Transaction:      {amounts[largestIndex],12:C} ({categories[largestIndex]}, {dates[largestIndex]})");
            Console.WriteLine($"  Smallest Transaction:     {amounts[smallestIndex],12:C} ({categories[smallestIndex]}, {dates[smallestIndex]})");

            // Count by type
            int incomeCount = 0;
            int expenseCount = 0;

            for (int i = 0; i < transactionCount; i++)
            {
                if (types[i] == INCOME_TYPE)
                    incomeCount++;
                else
                    expenseCount++;
            }

            double avgIncome = incomeCount > 0 ? totalIncome / incomeCount : 0;
            double avgExpense = expenseCount > 0 ? totalExpenses / expenseCount : 0;

            Console.WriteLine($"  Average Income:           {avgIncome,12:C}");
            Console.WriteLine($"  Average Expense:          {avgExpense,12:C}");
        }

        Console.WriteLine();
    }

    static void DisplayBudgetAnalysis()
    {
        Console.WriteLine("Budget Analysis:");
        Console.WriteLine($"  Daily Budget:             {DAILY_BUDGET,12:C}");

        // Calculate today's spending
        string today = DateTime.Now.ToString("yyyy-MM-dd");
        double todaySpending = 0;

        for (int i = 0; i < transactionCount; i++)
        {
            if (dates[i] == today && types[i] == EXPENSE_TYPE)
            {
                todaySpending += amounts[i];
            }
        }

        Console.WriteLine($"  Today's Spending:         {todaySpending,12:C}");

        double monthlyProjection = totalExpenses;
        Console.WriteLine($"  Monthly Projection:       {monthlyProjection,12:C}");
        Console.WriteLine();

        // Status
        string budgetStatus = todaySpending > DAILY_BUDGET ? "🔴 OVER BUDGET" :
                             todaySpending > DAILY_BUDGET * 0.8 ? "🟡 WARNING" :
                             "🟢 OK";
        Console.WriteLine($"  Budget Status:  {budgetStatus}");

        // Progress bar
        double budgetPercent = (todaySpending / DAILY_BUDGET) * 100;
        Console.WriteLine($"  Progress: [{GetBar(budgetPercent, 20)}] {budgetPercent:F1}%");

        Console.WriteLine();
    }

    static void DisplayRecentTransactions(int count)
    {
        Console.WriteLine($"Recent Activity (Last {count}):");

        int start = Math.Max(0, transactionCount - count);

        for (int i = transactionCount - 1; i >= start; i--)
        {
            string icon = types[i] == INCOME_TYPE ? "+" : "-";
            Console.WriteLine($"  #{i + 1}  {dates[i]}  {types[i],-8}  {categories[i],-12}  {icon}${amounts[i]:F2}");
        }

        Console.WriteLine();
    }

    static void SearchTransactions()
    {
        Console.WriteLine("════════════════════════════════════════════════════════════");
        Console.WriteLine("                    SEARCH TRANSACTIONS");
        Console.WriteLine("════════════════════════════════════════════════════════════");
        Console.WriteLine();

        if (transactionCount == 0)
        {
            Console.WriteLine("No transactions to search.");
            return;
        }

        Console.WriteLine("Search Options:");
        Console.WriteLine("  1. By Type (Income/Expense)");
        Console.WriteLine("  2. By Category");
        Console.WriteLine("  3. By Description");
        Console.WriteLine();

        int choice = GetValidInteger("Enter choice (1-3): ", 1, 3);

        switch (choice)
        {
            case 1:
                SearchByType();
                break;
            case 2:
                SearchByCategory();
                break;
            case 3:
                SearchByDescription();
                break;
        }
    }

    static void SearchByType()
    {
        Console.WriteLine();
        Console.Write("Enter type to search (Income/Expense): ");
        string searchType = Console.ReadLine().Trim();

        Console.WriteLine();
        Console.WriteLine("════════════════════════════════════════════════════════════");
        Console.WriteLine($"              SEARCH RESULTS: {searchType.ToUpper()}");
        Console.WriteLine("════════════════════════════════════════════════════════════");
        Console.WriteLine();

        int foundCount = 0;
        double foundTotal = 0;

        Console.WriteLine($"{"No.",-5} {"Date",-12} {"Category",-15} {"Amount",12}");
        Console.WriteLine(new string('─', 45));

        for (int i = 0; i < transactionCount; i++)
        {
            if (types[i].Equals(searchType, StringComparison.OrdinalIgnoreCase))
            {
                foundCount++;
                foundTotal += amounts[i];
                Console.WriteLine($"{i + 1,-5} {dates[i],-12} {categories[i],-15} ${amounts[i],10:F2}");
            }
        }

        Console.WriteLine(new string('─', 45));
        Console.WriteLine($"Total:                              ${foundTotal,10:F2}");
        Console.WriteLine("════════════════════════════════════════════════════════════");
        Console.WriteLine($"\nFound {foundCount} {searchType.ToLower()} transaction(s).");
    }

    static void SearchByCategory()
    {
        Console.WriteLine();
        Console.Write("Enter category to search: ");
        string searchCategory = Console.ReadLine().Trim();

        Console.WriteLine();
        Console.WriteLine("════════════════════════════════════════════════════════════");
        Console.WriteLine($"          SEARCH RESULTS: {searchCategory.ToUpper()}");
        Console.WriteLine("════════════════════════════════════════════════════════════");
        Console.WriteLine();

        int foundCount = 0;
        double foundTotal = 0;

        Console.WriteLine($"{"No.",-5} {"Date",-12} {"Type",-10} {"Amount",12}");
        Console.WriteLine(new string('─', 40));

        for (int i = 0; i < transactionCount; i++)
        {
            if (categories[i].Equals(searchCategory, StringComparison.OrdinalIgnoreCase))
            {
                foundCount++;
                foundTotal += amounts[i];
                Console.WriteLine($"{i + 1,-5} {dates[i],-12} {types[i],-10} ${amounts[i],10:F2}");
            }
        }

        Console.WriteLine(new string('─', 40));
        Console.WriteLine($"Total:                    ${foundTotal,10:F2}");
        Console.WriteLine("════════════════════════════════════════════════════════════");
        Console.WriteLine($"\nFound {foundCount} transaction(s) in category '{searchCategory}'.");
    }

    static void SearchByDescription()
    {
        Console.WriteLine();
        Console.Write("Enter search term: ");
        string searchTerm = Console.ReadLine().Trim();

        Console.WriteLine();
        Console.WriteLine("════════════════════════════════════════════════════════════");
        Console.WriteLine($"          SEARCH RESULTS: \"{searchTerm}\"");
        Console.WriteLine("════════════════════════════════════════════════════════════");
        Console.WriteLine();

        int foundCount = 0;

        Console.WriteLine($"{"No.",-5} {"Date",-12} {"Description",-20} {"Amount",12}");
        Console.WriteLine(new string('─', 50));

        for (int i = 0; i < transactionCount; i++)
        {
            if (descriptions[i].Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
            {
                foundCount++;
                string desc = descriptions[i].Length > 20 ? 
                    descriptions[i].Substring(0, 17) + "..." : descriptions[i];
                Console.WriteLine($"{i + 1,-5} {dates[i],-12} {desc,-20} ${amounts[i],10:F2}");
            }
        }

        Console.WriteLine("════════════════════════════════════════════════════════════");
        Console.WriteLine($"\nFound {foundCount} transaction(s) matching '{searchTerm}'.");
    }

    static void DisplayExitMessage()
    {
        double balance = totalIncome - totalExpenses;
        string status = balance >= 0 ? "✓ Positive" : "✗ Negative";

        Console.WriteLine("════════════════════════════════════════════════════════════");
        Console.WriteLine("                  SESSION SUMMARY");
        Console.WriteLine("════════════════════════════════════════════════════════════");
        Console.WriteLine();
        Console.WriteLine("Thank you for using Personal Finance Tracker!");
        Console.WriteLine();
        Console.WriteLine("Today's Session:");
        Console.WriteLine($"  Transactions Recorded:           {transactionCount}");
        Console.WriteLine($"  Final Balance:              {balance,12:C}");
        Console.WriteLine($"  Status:                     {status}");
        Console.WriteLine();
        Console.WriteLine("Come back soon to track your finances!");
        Console.WriteLine("════════════════════════════════════════════════════════════");
    }

    // ==================== HELPER METHODS ====================

    static string GetBar(double percentage, int width = 20)
    {
        int filled = (int)Math.Min(percentage / 100 * width, width);
        int empty = width - filled;
        return new string('█', filled) + new string('░', empty);
    }
}
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("School Fee Payment Validator");
        Console.WriteLine(new string('-', 30));

        Console.Write("Student name: ");
        var studentName = Console.ReadLine()?.Trim();

        Console.Write("Total fee amount: ");
        if (!decimal.TryParse(Console.ReadLine(), out var totalFee) || totalFee < 0)
        {
            Console.WriteLine("Invalid fee amount. Please enter a positive number.");
            return;
        }

        Console.Write("Amount paid: ");
        if (!decimal.TryParse(Console.ReadLine(), out var paidAmount) || paidAmount < 0)
        {
            Console.WriteLine("Invalid paid amount. Please enter a positive number.");
            return;
        }

        Console.WriteLine();
        Console.WriteLine($"Student: {studentName}");
        Console.WriteLine($"Total fee: {totalFee:C}");
        Console.WriteLine($"Paid amount: {paidAmount:C}");

        if (paidAmount >= totalFee)
        {
            var change = paidAmount - totalFee;
            Console.WriteLine("Payment status: Paid in full");
            if (change > 0)
                Console.WriteLine($"Change due: {change:C}");
        }
        else
        {
            var balance = totalFee - paidAmount;
            Console.WriteLine("Payment status: Outstanding balance");
            Console.WriteLine($"Amount due: {balance:C}");
        }
    }
}

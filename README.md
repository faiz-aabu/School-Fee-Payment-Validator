Project: `School Fees Payment Validator`
Prompt: `create a simple c# program fot checking the validity of school fees payment add comments to every line of code`
EXplanations:`static void Main()
The starting point of the program — this runs first.
Console.WriteLine("School Fee Payment Validator");
Prints a title for the program.
Console.WriteLine(new string('-', 30));
Prints a line of 30 dashes, just to make a nice visual divider.
Console.Write("Student name: ");
Asks the user to type the student's name.
var studentName = Console.ReadLine()?.Trim();
Reads what the user typed. .Trim() removes any extra spaces from the start/end. The ? means "only trim if the input isn't null."
Console.Write("Total fee amount: ");
Asks for the total fee.
if (!decimal.TryParse(Console.ReadLine(), out var totalFee) || totalFee < 0)
Tries converting the input into a decimal (a number with decimals, good for money). This check fails if either the conversion didn't work OR the number is negative.
{ Console.WriteLine("Invalid fee amount..."); return; }
If either problem happened, show an error and stop the program.
Console.Write("Amount paid: ");
Asks how much the student actually paid.
if (!decimal.TryParse(Console.ReadLine(), out var paidAmount) || paidAmount < 0)
Same check as before, but for the paid amount.
{ Console.WriteLine("Invalid paid amount..."); return; }
Same error handling — stop if invalid.
Console.WriteLine();
Prints a blank line, just for spacing.
Console.WriteLine($"Student: {studentName}");
Prints the student's name.
Console.WriteLine($"Total fee: {totalFee:C}");
Prints the total fee, formatted as currency (the :C adds a currency symbol and decimals).
Console.WriteLine($"Paid amount: {paidAmount:C}");
Prints the amount paid, also formatted as currency.
if (paidAmount >= totalFee)
Checks if the student paid enough to cover the full fee.
var change = paidAmount - totalFee;
If so, calculate how much extra they paid (change).
Console.WriteLine("Payment status: Paid in full");
Tells the user the fee is fully paid.
if (change > 0) Console.WriteLine($"Change due: {change:C}");
If there's leftover change, print how much is owed back to the student.
else
If the payment didn't cover the full fee...
var balance = totalFee - paidAmount;
Calculate how much is still owed.
Console.WriteLine("Payment status: Outstanding balance");
Tell the user there's still a balance.
Console.WriteLine($"Amount due: {balance:C}");
Print exactly how much is still owed.
`

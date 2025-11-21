using ih = ConsoleHelpers.InputHelpers;
using oh = ConsoleHelpers.OutputHelpers;
using MortgageCalculatorLogic;
using System.Runtime.Remoting;
using System.Runtime.InteropServices;
namespace MortgageLoanCalculator;

public class Program
{
    public static string divider = new string('-', 50);
    public static void Main(string[] args)
    {
        Console.Clear();
        Console.WriteLine(oh.BoxedMessage("Welcome to the World's Best Mortgage Calculator!", '*', 51));
        bool shouldContinue = true;

        while (shouldContinue)
        {   
            Loan loan = GetLoanInfo();
            loan.DisplayLoanInfo();
            shouldContinue = ih.GetInputAsBool("Would you like to enter another loan information?");
            Console.Clear();
        }
        Console.WriteLine("Thank you for using the World's Best Mortgage Calculator!");
        Environment.Exit(0);
    }

    public static Loan GetLoanInfo()
    {
        string borrowerName = ih.GetInputAsString("Enter the borrower's name:");
        double annualIncome = ih.GetInputAsDouble("Enter the borrower's annual income:", 0);
        double marketValue = ih.GetInputAsDouble("Enter the market value:", 0);
        double purchasePrice = ih.GetInputAsDouble("Enter the purchase price:", 0);
        double downPayment = ih.GetInputAsDouble("Enter the down payment:", 0);
        double annualInterestRate = ih.GetInputAsDouble("Enter the interest rate:", 0);
        int numPaymentsPerYEar = ih.GetInputAsInt("Enter the number of payments per year", 1, 24);
        int term = ih.GetInputAsIntTwoOptions("Enter the loan term in years: (15/30)", 15, 30);
        int annualHoaFee = ih.GetInputAsInt("Enter annual HOA fee:");

        Loan loan = new Loan(borrowerName, annualIncome, marketValue, purchasePrice, downPayment,
                            annualInterestRate, numPaymentsPerYEar, term, annualHoaFee);
        return loan;
    }

    // public static int DisplayMenuOptions()
    // {
    //     List<string> options = new List<string>
    //     {
    //         "Enter new loan information",
    //         "Exit",
    //     };

    //     Console.WriteLine(oh.BoxedNumberedListWithTitle("Welcome to the mortgage calculator!", options, 50));
    //     return options.Count();
    // }
}

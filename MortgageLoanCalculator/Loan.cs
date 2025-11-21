using oh = ConsoleHelpers.OutputHelpers;
namespace MortgageLoanCalculator;

public class Loan
{
    public const double OriginationFeePercentage = 0.01;
    public const double LoanInsurancePercentage = 0.01;
    public int ClosingCosts = 2500;
    public const double AnnualPropertyTaxPercentage = 0.0125;
    public const double AnnualHomeownersInsurancePercentage = 0.0075;
    public string BorrowerName { get; set; }
    public double AnnualIncome { get; set; }
    public double MarketValue { get; set; }
    public double PurchasePrice { get; set; }
    public double DownPayment { get; set; }
    public double AnnualInterestRate { get; set; }
    public int NumPaymentsPerYear { get; set; }
    public int Term { get; set; }
    public int AnnualHoaFee { get; set; }
    public double LoanAmount { get; set; }
    public double OriginationFee { get; set; }
    public double EquityPercentage { get; set; }
    public double MonthlyInterestRate { get; set; }
    public int TotalPayments { get; set; }
    public double LoanInsurancePerMonth { get; set; }
    public double PropertyTaxPerMonth { get; set; }
    public double HomeownersInsurancePerMonth { get; set; }
    public double MonthlyPaymentPI { get; set; }
    public double MonthlyPaymentTotal { get; set; }
    public string Decision { get; set; }

    public Loan(string borrowerName, double annualIncome, double marketValue, double purchasePrice,
                double downPayment, double annualInterestRate, int numPaymentsPerYear, int term, int annualHoaFee)
    {
        BorrowerName = borrowerName;
        AnnualIncome = annualIncome;
        MarketValue = marketValue;
        PurchasePrice = purchasePrice;
        DownPayment = downPayment;
        AnnualInterestRate = annualInterestRate / 100;
        NumPaymentsPerYear = numPaymentsPerYear;
        Term = term;
        AnnualHoaFee = annualHoaFee;
        LoanAmount = CalculateLoanAmount();
        OriginationFee = CalculateOriginationFee();
        EquityPercentage = CalculateEquityPercentage();
        MonthlyInterestRate = CalculateMonthlyInterestRate();
        TotalPayments = CalculateTotalPayments();
        LoanInsurancePerMonth = CalculateLoanInsurancePerMonth();
        PropertyTaxPerMonth = CalculatePropertyTaxPerMonth();
        HomeownersInsurancePerMonth = CalculateHomeownersInsurancePerMonth();
        MonthlyPaymentPI = CalculateMonthlyPaymentPI();
        MonthlyPaymentTotal = CalculateMonthlyPaymentTotal();
        Decision = DetermineElegibility();
    }

    private double CalculateLoanAmount()
    {
        return ((PurchasePrice - DownPayment) * OriginationFeePercentage) + (PurchasePrice - DownPayment) + ClosingCosts;
    }

    public double CalculateOriginationFee()
    {
        return (PurchasePrice - DownPayment) * OriginationFeePercentage;
    }

    private double CalculateEquityPercentage()
    {
        double equityValue = MarketValue - LoanAmount;
        return equityValue / MarketValue * 100;
    }

    private double CalculateMonthlyInterestRate()
    {
        return AnnualInterestRate / NumPaymentsPerYear;
    }
    private int CalculateTotalPayments()
    {
        return NumPaymentsPerYear * Term;
    }

    private double CalculateLoanInsurancePerMonth()
    {
        double loanInsurancePerMonth = 0;
        if (EquityPercentage < 10)
        {
            loanInsurancePerMonth = LoanAmount * LoanInsurancePercentage / NumPaymentsPerYear;
        }
        return loanInsurancePerMonth;
    }

    private double CalculatePropertyTaxPerMonth()
    {
        double propertyTaxPerMonth = MarketValue * AnnualPropertyTaxPercentage / NumPaymentsPerYear;
        
        return propertyTaxPerMonth;
    }

    private double CalculateHomeownersInsurancePerMonth()
    {
        double homeownersInsurancePerMonth = MarketValue * AnnualHomeownersInsurancePercentage / NumPaymentsPerYear;
        
        return homeownersInsurancePerMonth;
    }
    private double CalculateMonthlyPaymentPI()
    {
        double growthFactor = Math.Pow(1 + MonthlyInterestRate, TotalPayments);
        return LoanAmount * (MonthlyInterestRate * growthFactor) / (growthFactor - 1);
    }


    private double CalculateMonthlyPaymentTotal()
    {
        return MonthlyPaymentPI + LoanInsurancePerMonth + (AnnualHoaFee / NumPaymentsPerYear) + PropertyTaxPerMonth + HomeownersInsurancePerMonth;
    }

    public string DetermineElegibility()
    {
        if (MonthlyPaymentTotal >= (AnnualIncome / 12) * 0.25)
        {
            return "DENY";
        }
        else
        {
            return "APPROVE";
        }
    }

    public string GiveRecommendation()
    {
        return "Please consider increasing montly payment, or finding more affordable home.";
    }

    public void CalculateLoan()
    {
        LoanAmount = CalculateLoanAmount();
        OriginationFee = CalculateOriginationFee();
        EquityPercentage = CalculateEquityPercentage();
        MonthlyInterestRate = CalculateMonthlyInterestRate();
        TotalPayments = CalculateTotalPayments();
        LoanInsurancePerMonth = CalculateLoanInsurancePerMonth();
        PropertyTaxPerMonth = CalculatePropertyTaxPerMonth();
        HomeownersInsurancePerMonth = CalculateHomeownersInsurancePerMonth();
        MonthlyPaymentPI = CalculateMonthlyPaymentPI();
        MonthlyPaymentTotal = CalculateMonthlyPaymentTotal();
        Decision = DetermineElegibility();
    }

    public void DisplayLoanInfo()
    {
        List<string> data = new List<string>()
        {
            $"Combined Income | {AnnualIncome:C2}",
            $"PurchasePrice | {PurchasePrice:C2}",
            $"Current Market Value | {MarketValue:C2}",
            $"Downpayment | {DownPayment:C2}",
            $"Annual interest rate | {AnnualInterestRate * 100}%",
            $"Payments Per Year | {NumPaymentsPerYear}",
            $"Loan term | {Term} years",
            $"Annual HOA fee | {AnnualHoaFee:C2}",
            $"Base Loan Amount | {PurchasePrice - DownPayment:C2}",
            $"Origination Fee | {OriginationFee:C2}",
            $"Closing costs | {ClosingCosts:C2}",
            $"Total Loan Amount | {LoanAmount:C2}",
            $"Equity Percentage | {Math.Round(EquityPercentage, 2)}%",
            $"Equity Value | {MarketValue - LoanAmount:C2}",
            $"MontlyPayment | {MonthlyPaymentTotal:C2}",
            $"Decision | {Decision}",
        };

        Console.WriteLine(oh.BoxedListWithTitleTwoComponents("Loan Information", data, 50));
        if (Decision == "DENY")
        {
            Console.WriteLine(oh.BoxedMessage($"{GiveRecommendation()}", '-', GiveRecommendation().Length + 3));
        }
    }
    public override string ToString()
    {
        string loanInfo = $"Name on the loan: {BorrowerName}\nAnnual income: {AnnualIncome}\nMarket value: {MarketValue}\nPurchase Price: {PurchasePrice}\nDown Payment: {DownPayment}\nAnnual interest rate: {AnnualInterestRate * 100}%\nPayments Per Year: {NumPaymentsPerYear}\nLoan term:{Term}\n";
        return loanInfo;

    }
}
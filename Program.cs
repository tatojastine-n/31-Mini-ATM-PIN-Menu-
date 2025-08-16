using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class Account
{
    private const int MaxAttempts = 3;

    private readonly string _correctPin;
    private decimal _balance;
    private bool _isLocked;
    private int _failedAttempts;

    public Account(string pin, decimal initialBalance)
    {
        if (string.IsNullOrWhiteSpace(pin) || pin.Length != 4 || !int.TryParse(pin, out _))
            throw new ArgumentException("PIN must be a 4-digit number");

        if (initialBalance < 0)
            throw new ArgumentException("Initial balance cannot be negative");

        _correctPin = pin;
        _balance = initialBalance;
        _isLocked = false;
        _failedAttempts = 0;
    }

    public bool VerifyPin(string pin)
    {
        if (_isLocked)
        {
            Console.WriteLine("Account locked. Please contact your bank.");
            return false;
        }

        bool correct = pin == _correctPin;
        if (!correct)
        {
            _failedAttempts++;
            Console.WriteLine($"Invalid PIN. Attempts remaining: {MaxAttempts - _failedAttempts}");

            if (_failedAttempts >= MaxAttempts)
            {
                _isLocked = true;
                Console.WriteLine("Account locked after 3 failed attempts. Please contact your bank.");
            }
        }
        else
        {
            _failedAttempts = 0; 
        }

        return correct && !_isLocked;
    }

    public bool Withdraw(decimal amount)
    {
        if (_isLocked)
        {
            Console.WriteLine("Cannot withdraw - account is locked");
            return false;
        }

        if (amount <= 0)
        {
            Console.WriteLine("Withdrawal amount must be positive");
            return false;
        }

        if (amount % 20 != 0) 
        {
            Console.WriteLine("Amount must be in multiples of $20");
            return false;
        }

        if (amount > _balance)
        {
            Console.WriteLine("Insufficient funds");
            return false;
        }

        _balance -= amount;
        Console.WriteLine($"Withdrew {amount:C}. New balance: {_balance:C}");
        return true;
    }

    public void Deposit(decimal amount)
    {
        if (_isLocked)
        {
            Console.WriteLine("Cannot deposit - account is locked");
            return;
        }

        if (amount <= 0)
        {
            Console.WriteLine("Deposit amount must be positive");
            return;
        }

        _balance += amount;
        Console.WriteLine($"Deposited {amount:C}. New balance: {_balance:C}");
    }

    public void CheckBalance()
    {
        if (_isLocked)
        {
            Console.WriteLine("Cannot check balance - account is locked");
            return;
        }

        Console.WriteLine($"Current balance: {_balance:C}");
    }

    public bool IsLocked => _isLocked;
}

public class ATMSimulator
{
    private readonly Account _account;

    public ATMSimulator(Account account)
    {
        _account = account;
    }

    public void Run()
    {
        bool pinVerified = false;
        for (int attempts = 0; attempts < 3 && !pinVerified; attempts++)
        {
            Console.Write("Enter PIN (4 digits): ");
            string pin = Console.ReadLine();
            pinVerified = _account.VerifyPin(pin);

            if (pinVerified)
            {
                ShowMainMenu();
            }
            else if (_account.IsLocked)
            {
                return; 
            }
        }
    }

    private void ShowMainMenu()
    {
        while (true)
        {
            Console.WriteLine("\nMain Menu");
            Console.WriteLine("1. Withdraw");
            Console.WriteLine("2. Deposit");
            Console.WriteLine("3. Check Balance");
            Console.WriteLine("4. Exit");
            Console.Write("Enter choice: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    HandleWithdrawal();
                    break;
                case "2":
                    HandleDeposit();
                    break;
                case "3":
                    _account.CheckBalance();
                    break;
                case "4":
                    Console.WriteLine("Thank you for using our ATM. Goodbye!");
                    return;
                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }
        }
    }

    private void HandleWithdrawal()
    {
        Console.Write("Enter withdrawal amount: ");
        if (decimal.TryParse(Console.ReadLine(), out decimal amount))
        {
            _account.Withdraw(amount);
        }
        else
        {
            Console.WriteLine("Invalid amount");
        }
    }

    private void HandleDeposit()
    {
        Console.Write("Enter deposit amount: ");
        if (decimal.TryParse(Console.ReadLine(), out decimal amount))
        {
            _account.Deposit(amount);
        }
        else
        {
            Console.WriteLine("Invalid amount");
        }
    }
}
namespace Mini_ATM__PIN___Menu_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("ATM Simulation System");
     
            var account = new Account("1234", 1000m); 
            var atm = new ATMSimulator(account);

            atm.Run();
        }
    }
}

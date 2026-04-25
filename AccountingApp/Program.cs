using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace AccountingApp
{
    class Program
    {
        static string accountsFile = Path.Combine("..", "data", "accounts.csv");
        static string transactionsFile = Path.Combine("..", "data", "transactions.csv");

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            InitDataFiles();
            while (true)
            {
                Console.WriteLine("\n--- Бухгалтерия предприятия ---");
                Console.WriteLine("1. Добавить счёт");
                Console.WriteLine("2. Просмотреть план счетов");
                Console.WriteLine("3. Добавить проводку");
                Console.WriteLine("4. Оборотно-сальдовая ведомость");
                Console.WriteLine("5. Выход");
                Console.Write("Выберите действие: ");
                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1": AddAccount(); break;
                    case "2": ShowAccounts(); break;
                    case "3": AddTransaction(); break;
                    case "4": ShowTrialBalance(); break;
                    case "5": return;
                    default: Console.WriteLine("Неверный ввод."); break;
                }
            }
        }

        static void InitDataFiles()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(accountsFile));
            if (!File.Exists(accountsFile))
                File.WriteAllText(accountsFile, "Code,Name,Type\n", Encoding.UTF8);
            if (!File.Exists(transactionsFile))
                File.WriteAllText(transactionsFile, "Date,Description,Debit,Credit,Amount\n", Encoding.UTF8);
        }

        static void AddAccount()
        {
            Console.Write("Код счёта: ");
            string code = Console.ReadLine();
            Console.Write("Наименование: ");
            string name = Console.ReadLine();
            Console.Write("Тип (актив/пассив/капитал): ");
            string type = Console.ReadLine();
            File.AppendAllText(accountsFile, $"{code},{name},{type}\n", Encoding.UTF8);
            Console.WriteLine("Счёт добавлен.");
        }

        static void ShowAccounts()
        {
            string[] lines = File.ReadAllLines(accountsFile, Encoding.UTF8);
            Console.WriteLine("\nПлан счетов:");
            foreach (string line in lines)
                Console.WriteLine(line);
        }

        static void AddTransaction()
        {
            Console.Write("Дата (yyyy-MM-dd): ");
            string date = Console.ReadLine();
            Console.Write("Описание: ");
            string desc = Console.ReadLine();
            Console.Write("Дебет (код счёта): ");
            string debit = Console.ReadLine();
            Console.Write("Кредит (код счёта): ");
            string credit = Console.ReadLine();
            Console.Write("Сумма: ");
            string amount = Console.ReadLine();
            File.AppendAllText(transactionsFile,
                $"{date},{desc},{debit},{credit},{amount}\n", Encoding.UTF8);
            Console.WriteLine("Проводка добавлена.");
        }

        static void ShowTrialBalance()
        {
            var accounts = File.ReadAllLines(accountsFile, Encoding.UTF8)
                .Skip(1)
                .Select(l => l.Split(','))
                .Where(p => p.Length >= 3)
                .Select(p => new { Code = p[0], Name = p[1], Type = p[2] })
                .ToList();

            var transactions = File.ReadAllLines(transactionsFile, Encoding.UTF8)
                .Skip(1)
                .Select(l => l.Split(','))
                .Where(p => p.Length >= 5)
                .Select(p => new { Debit = p[2], Credit = p[3], Amount = decimal.Parse(p[4], CultureInfo.InvariantCulture) })
                .ToList();

            var debits = transactions.GroupBy(t => t.Debit)
                .ToDictionary(g => g.Key, g => g.Sum(t => t.Amount));
            var credits = transactions.GroupBy(t => t.Credit)
                .ToDictionary(g => g.Key, g => g.Sum(t => t.Amount));

            Console.WriteLine("\nОборотно-сальдовая ведомость:");
            Console.WriteLine("Счёт | Наименование | Дебет оборот | Кредит оборот");
            foreach (var acc in accounts)
            {
                decimal debitTurnover = debits.ContainsKey(acc.Code) ? debits[acc.Code] : 0;
                decimal creditTurnover = credits.ContainsKey(acc.Code) ? credits[acc.Code] : 0;
                Console.WriteLine($"{acc.Code} | {acc.Name} | {debitTurnover} | {creditTurnover}");
            }
        }
    }
}
using System;
using System.Threading;

namespace ConsoleApp33
{
    internal class Programы
    {

        private static readonly SemaphoreSlim _semaphore = new SemaphoreSlim(3, 3);

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            while (true)
            {
                Console.Clear();
                Console.WriteLine("========================================================");
                Console.WriteLine("       СИНХРОНІЗАЦІЯ ПОТОКІВ — СИСТЕМНЕ ПРОГРАМУВАННЯ   ");
                Console.WriteLine("========================================================");
                Console.WriteLine("1. Запуск ЗАВДАННЯ 1 (Банківський рахунок + lock)");
                Console.WriteLine("2. Запуск ЗАВДАННЯ 2 (10 потоків + Семафор на 3 місця)");
                Console.WriteLine("3. Вихід із програми");
                Console.WriteLine("========================================================");
                Console.Write("Виберіть номер завдання для запуску (1-3): ");

                string choice = Console.ReadLine();
                Console.Clear();

                if (choice == "1")
                {
                    RunTask1();
                }
                else if (choice == "2")
                {
                    RunTask2();
                }
                else if (choice == "3")
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Некоректний вибір. Натисніть будь-яку клавішу...");
                    Console.ReadKey();
                }
            }
        }

        // ==========================================
        // ЛОГІКА ЗАВДАННЯ 1: БАНКІВСЬКИЙ РАХУНОК
        // ==========================================
        static void RunTask1()
        {
            Console.WriteLine("=== ЗАВДАННЯ 1: СИНХРОНІЗАЦІЯ БАЛАНСУ ЧЕРЕЗ LOCK ===\n");

            BankAccount account = new BankAccount(1000); // Початковий баланс
            Console.WriteLine($"[БАНК] Рахунок створено. Початковий баланс: {account.Balance} грн.\n");

            Thread[] threads = new Thread[5];
            for (int i = 0; i < threads.Length; i++)
            {
                threads[i] = new Thread(BankWorker);
                threads[i].Name = $"Потік-Банк-{i + 1}";
                threads[i].Start(account);
            }

            foreach (var t in threads) t.Join();

            Console.WriteLine($"\n[БАНК] Усі операції завершено. Фінальний баланс: {account.Balance} грн.");
            Console.WriteLine("\nНатисніть будь-яку клавішу, щоб повернутися в меню...");
            Console.ReadKey();
        }

        static void BankWorker(object obj)
        {
            BankAccount account = (BankAccount)obj;
            Random rnd = new Random();

            for (int i = 0; i < 3; i++)
            {
                int amount = rnd.Next(10, 250);
                bool isDeposit = rnd.Next(0, 2) == 0;

                if (isDeposit) account.Deposit(amount);
                else account.Withdraw(amount);

                Thread.Sleep(rnd.Next(150, 300));
            }
        }

        // 2
  
        static void RunTask2()
        {
            Console.WriteLine("=== ЗАВДАННЯ 2: ОБМЕЖЕННЯ ЧЕРГИ ЧЕРЕЗ SEMAPHORE ===\n");
            Console.WriteLine("Запуск 10 потоків. Одночасно працюватимуть лише 3.\n");

            Thread[] threads = new Thread[10];
            for (int i = 0; i < 10; i++)
            {
                threads[i] = new Thread(GeneratorWorker);
                threads[i].Name = $"Потік-Ген-{i + 1}";
                threads[i].Start();
            }

            foreach (var t in threads) t.Join();

            Console.WriteLine("\n[УСПІХ] Усі 10 потоків успішно відпрацювали чергу чергами по 3!");
            Console.WriteLine("\nНатисніть будь-яку клавішу, щоб повернутися в меню...");
            Console.ReadKey();
        }

        static void GeneratorWorker()
        {
            string name = Thread.CurrentThread.Name;
            int id = Thread.CurrentThread.ManagedThreadId;

            Console.WriteLine($"   [ЧЕРГА] {name} (ID: {id}) став у чергу...");

            _semaphore.Wait();

            try
            {
                Console.WriteLine($"\n[>>> СТАРТ] {name} (ID: {id}) зайшов у роботу!");

                Random rnd = new Random();
                string numbers = "";
                for (int i = 0; i < 5; i++)
                {
                    numbers += rnd.Next(1, 100) + " ";
                }

                Thread.Sleep(1500);

                Console.WriteLine($"[ФІНІШ] {name} (ID: {id}) вивів числа: [ {numbers}] та вийшов.");
            }
            finally
            {
                _semaphore.Release();
            }
        }
    }


    class BankAccount
    {
        private readonly object _lockObj = new object();
        public int Balance { get; private set; }

        public BankAccount(int initialBalance) => Balance = initialBalance;

        public void Deposit(int amount)
        {
            lock (_lockObj)
            {
                Balance += amount;
                Console.WriteLine($"[{Thread.CurrentThread.Name}] Поповнення: +{amount} грн. Баланс: {Balance} грн.");
            }
        }

        public void Withdraw(int amount)
        {
            lock (_lockObj)
            {
                if (Balance >= amount)
                {
                    Balance -= amount;
                    Console.WriteLine($"[{Thread.CurrentThread.Name}] Зняття: -{amount} грн. Баланс: {Balance} грн.");
                }
                else
                {
                    Console.WriteLine($"[{Thread.CurrentThread.Name}] Відмова! Спроба зняти {amount} грн. (На балансі: {Balance})");
                }
            }
        }
    }
}
using LibraryCreditCard;

namespace ClientCreditCard
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CreditCard card = new CreditCard(
                "1111 2222 3333 4444",
                "Іван Петренко",
                new DateTime(2028, 5, 1),
                1234,
                5000,
                2000);


            card.MoneyAdded += (msg) =>
            {
                Console.WriteLine($"\n[Поповнення] {msg}");
            };

            card.MoneySpent += (msg) =>
            {
                Console.WriteLine($"\n[Витрата] {msg}");
            };

            card.CreditStarted += (msg) =>
            {
                Console.WriteLine($"\n[Кредит] {msg}");
            };

            card.TargetAmountReached += (msg) =>
            {
                Console.WriteLine($"\n[Ціль досягнута] {msg}");
            };

            card.PinChanged += (msg) =>
            {
                Console.WriteLine($"\n[PIN] {msg}");
            };

            bool exit = false;

            while (!exit)
            {
                try
                {
                    Console.WriteLine("\n===== МЕНЮ =====");
                    Console.WriteLine("1 - Інформація про картку");
                    Console.WriteLine("2 - Поповнити рахунок");
                    Console.WriteLine("3 - Витратити кошти");
                    Console.WriteLine("4 - Змінити PIN");
                    Console.WriteLine("0 - Вихід");

                    Console.Write("\nВаш вибір: ");

                    string choice = Console.ReadLine();

                    switch (choice)
                    {
                        case "1":

                            Console.WriteLine("\n" + card);

                            Console.WriteLine(
                                $"Доступно коштів: {card.AvailableFunds}");

                            break;

                        case "2":

                            card.AddMoney();

                            break;

                        case "3":

                            Console.Write("\nВведіть суму витрат: ");

                            decimal spendAmount =
                                decimal.Parse(Console.ReadLine());

                            card.SpendMoney(spendAmount);

                            break;

                        case "4":

                            Console.Write("\nВведіть новий PIN: ");

                            int newPin =
                                int.Parse(Console.ReadLine());

                            card.ChangePin(newPin);

                            break;

                        case "0":

                            exit = true;

                            Console.WriteLine("\nПрограму завершено.");

                            break;

                        default:

                            Console.WriteLine("\nНевірний пункт меню.");

                            break;
                    }
                }

                catch (FormatException)
                {
                    Console.WriteLine("\nПомилка: введено некоректний формат даних.");
                }

                catch (OverflowException)
                {
                    Console.WriteLine("\nПомилка: число занадто велике.");
                }

                catch (Exception ex)
                {
                    Console.WriteLine($"\nНевідома помилка: {ex.Message}");
                }
            }
        }
    }
}
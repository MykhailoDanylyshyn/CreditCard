namespace LibraryCreditCard
{
    public class CreditCard
    {
        public string Number { get; set; }
        public string Owner { get; set; }
        public DateTime ExpireDate { get; set; }
        public int PinCode { get; set; }
        public decimal CreditLimit { get; set; }
        public decimal Balance { get; set; }

        public CreditCard (string number, string owner, DateTime expireDate, int pin, decimal creditLimit, decimal balance )
        {
            Number = number;
            Owner = owner;
            ExpireDate = expireDate;
            PinCode = pin;
            CreditLimit = creditLimit;
            Balance = balance;
        }

        public override string ToString()
        {
            return string.Format(
                "Номер картки: {0};\nВласник: {1};\nТермін дії: {2:MM.yyyy};\nКредитний ліміт: {3};\nБаланс: {4}.",
                Number, Owner, ExpireDate, CreditLimit, Balance);
        }

        public delegate void CardHandler(string message);

        public event CardHandler MoneyAdded;
        public event CardHandler MoneySpent;
        public event CardHandler CreditStarted;
        public event CardHandler TargetAmountReached;
        public event CardHandler PinChanged;

        public decimal AvailableFunds
        {
            get
            {
                return Balance + CreditLimit;
            }
        }
        public void AddMoney()
        {
            Console.WriteLine(
                "1 - Поповнити на довільну суму\n" +
                "2 - Поповнити до певного балансу");

            string choice = Console.ReadLine();

            if (choice == "1")
            {
                Console.Write("Введіть суму поповнення: ");

                decimal amount =
                    decimal.Parse(Console.ReadLine());

                Balance += amount;

                MoneyAdded?.Invoke(
                    $"Рахунок поповнено на {amount}. Баланс: {Balance}");

                Console.WriteLine(
                    $"Доступно коштів: {AvailableFunds}");
            }

            else if (choice == "2")
            {
                Console.WriteLine($"Поточний баланс:{Balance}");
                Console.Write("Введіть бажаний баланс: ");

                decimal targetBalance =
                    decimal.Parse(Console.ReadLine());

                while (Balance < targetBalance)
                {
                    Console.WriteLine(
                        $"Поточний баланс: {Balance}");

                    Console.WriteLine(
                        $"Доступно коштів: {AvailableFunds}");

                    decimal need =
                        targetBalance - Balance;

                    Console.WriteLine(
                        $"Для досягнення цілі потрібно ще: {need}");

                    Console.Write("Введіть суму поповнення: ");

                    decimal add =
                        decimal.Parse(Console.ReadLine());

                    Balance += add;

                    MoneyAdded?.Invoke(
                        $"Рахунок поповнено на {add}. Баланс: {Balance}");
                }

                TargetAmountReached?.Invoke(
                    $"Досягнуто бажаного балансу: {Balance}");
            }
        }
        public void SpendMoney(decimal amount)
        {
            if (amount > AvailableFunds)
            {
                Console.WriteLine(
                    "Недостатньо коштів або перевищено кредитний ліміт.");

                return;
            }

            Balance -= amount;

            MoneySpent?.Invoke(
                $"Витрачено {amount}. Баланс: {Balance}");

            if (Balance < 0)
            {
                CreditStarted?.Invoke(
                    $"Почато використання кредитних коштів!");
            }

            Console.WriteLine(
                $"Доступно кредитних коштів: {AvailableFunds}");
        }

        public void ChangePin(int newPin)
        {
            PinCode = newPin;

            PinChanged?.Invoke(
                $"PIN-код успішно змінено.");
        }
    }
}

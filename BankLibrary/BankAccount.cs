using System.Collections;

namespace BankLibrary
{
    public class BankAccount
    {
        private int _numberBankAccount;
        private decimal _balance;
        private BankAccountType _bankAccountType;
        private Queue _transaction = new Queue();

        public int NumberBankAccount { get { return _numberBankAccount; } }
        public decimal Balance { get { return _balance; } }
        public BankAccountType BankAccountType { get { return _bankAccountType; } }

        //Статические поле и метод для генерации номера банковского счета в порядке очереди
        private static int _nextNumberBankAccount = 0;
        private static int GeneratedNumberBankAccount()
        {
            return ++_nextNumberBankAccount;
        }

        //Пустой конструктор
        internal BankAccount()
        {
            _numberBankAccount = GeneratedNumberBankAccount();
        }

        internal BankAccount(BankAccountType bankAccountType)
        {
            _numberBankAccount = GeneratedNumberBankAccount();
            _bankAccountType = bankAccountType;
        }

        internal BankAccount(decimal balance)
        {
            _numberBankAccount = GeneratedNumberBankAccount();
            _balance = balance;
        }
        //Конструктор со всеми полями
        internal BankAccount(decimal balance, BankAccountType typeforBankAccount)
        {
            _numberBankAccount = GeneratedNumberBankAccount();
            _balance = balance;
            _bankAccountType = typeforBankAccount;
        }

        //Печать информации об аккаунте
        public void PrintInfo()
        {
            Console.WriteLine($"Номер счета - {_numberBankAccount}\nТип счета - {_bankAccountType}\nБаланс - {_balance}");
        }

        //Операция внесения депозита
        public void BankAccountTopUp(decimal amount)
        {
            if (amount > 0)
            {
                _balance += amount;
                Console.WriteLine($"Сумма успешно внесена! Новый баланс : {_balance}");
            }
            else
            {
                Console.WriteLine("Операция не прошла: сумма должна быть положительнойю");
            }
        }

        //Операция снятия со счета
        public bool Withdrawal(decimal amount)
        {
            if (amount < 0)
            {
                Console.WriteLine("Сумма снятия должна быть положительной.");
                return false;
            }

            if (_balance >= amount)
            {
                _balance -= amount;
                Console.WriteLine($"Снятие прошло успешно. Текущий баланс: {_balance}");
                return true;
            }
            else
            {
                Console.WriteLine("Операция не выполнена, недостаточно средств.");
                return false;
            }

        }

        /// <summary>
        /// Производит операцию перевода на текущий счет с указанного в методе
        /// </summary>
        /// <param name="bankaccount">Счет, с которого переводят</param>
        /// <param name="amount">Сумма, которую пытаются перевести</param>
        /// <returns>успешная операция или нет</returns>
        public bool TranslationForOneSelf(BankAccount bankaccount, decimal amount)
        {
            if (bankaccount._balance >= amount)
            {
                bankaccount._balance -= amount;
                _balance += amount;
                Console.WriteLine("Операция прошла успешно");
                BankTransaction bankTransaction1 = new BankTransaction(amount, TransactionType.Входящий);
                BankTransaction bankTransaction2 = new BankTransaction(amount, TransactionType.Исходящий);
                _transaction.Enqueue(bankTransaction1);
                bankaccount._transaction.Enqueue(bankTransaction2);
                return true;
            }
            else
            {
                Console.WriteLine("На счете недостаточно средств");
                return false;
            }
        }

        public bool TranslationForSomeOne(BankAccount bankaccount, decimal amount)
        {
            if (_balance >= amount)
            {
                _balance -= amount;
                bankaccount._balance += amount;
                Console.WriteLine("Операция прошла успешно");
                BankTransaction bankTransaction1 = new BankTransaction(amount, TransactionType.Входящий);
                BankTransaction bankTransaction2 = new BankTransaction(amount, TransactionType.Исходящий);
                _transaction.Enqueue(bankTransaction2);
                bankaccount._transaction.Enqueue(bankTransaction1);
                return true;
            }
            else
            {
                Console.WriteLine("На счете недостаточно средств");
                return false;
            }
        }

        public void Dispose()
        {
            string filepath = "transactions.txt";

            using (StreamWriter sw = new StreamWriter(filepath, append: true))
            {
                sw.WriteLine($"Выписка из банка на {DateTime.Now}:");

                while (_transaction.Count > 0)
                {
                    BankTransaction bankTransaction = (BankTransaction)_transaction.Dequeue();
                    sw.WriteLine($"Тип операции: {bankTransaction.TransactionType}, Сумма перевода: {bankTransaction.Amount}");
                }
                sw.WriteLine($"Баланс на текущий момент: {_balance}\n");
            }
            GC.SuppressFinalize(this);
        }

        public static bool operator == (BankAccount bankAccount1,  BankAccount bankAccount2)
        {
            if (ReferenceEquals(bankAccount1, bankAccount2)) return true;

            if (bankAccount1 is null || bankAccount2 is null) return false;

            return bankAccount1.Balance == bankAccount2.Balance && bankAccount1.BankAccountType == bankAccount2.BankAccountType
                && bankAccount1.NumberBankAccount == bankAccount2.NumberBankAccount;
        }

        public static bool operator != (BankAccount bankAccount1, BankAccount bankAccount2)
        {
            return !(bankAccount1 == bankAccount2);
        }

        public override bool Equals(object? obj)
        {
            return obj is BankAccount && obj == this;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(BankAccountType, Balance, NumberBankAccount);
        }

        public override string ToString()
        {
            return $"Счет №{NumberBankAccount}, тип - {BankAccountType}, баланс - {Balance}";
        }
    }
}

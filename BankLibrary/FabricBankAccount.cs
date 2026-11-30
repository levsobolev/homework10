namespace BankLibrary
{
    public class FabricBankAccount
    {
        public Dictionary<int, BankAccount> ArrayBankAccount { get; }

        public FabricBankAccount()
        {
            ArrayBankAccount = new Dictionary<int, BankAccount>();
        }

        public int CreateAccount()
        {
            BankAccount bankAccount = new BankAccount();
            ArrayBankAccount.Add(bankAccount.NumberBankAccount, bankAccount);

            Console.WriteLine($"Создан новый банковский аккаунт с номером {bankAccount.NumberBankAccount}");

            return bankAccount.NumberBankAccount;
        }

        public int CreateAccount(BankAccountType bankAccountType)
        {
            BankAccount bankAccount = new BankAccount(bankAccountType);
            ArrayBankAccount.Add(bankAccount.NumberBankAccount, bankAccount);

            Console.WriteLine($"Создан новый банковский аккаунт с номером {bankAccount.NumberBankAccount}");

            return bankAccount.NumberBankAccount;
        }

        public int CreateAccount(decimal balance)
        {
            BankAccount bankAccount = new BankAccount(balance);
            ArrayBankAccount.Add(bankAccount.NumberBankAccount, bankAccount);

            Console.WriteLine($"Создан новый банковский аккаунт с номером {bankAccount.NumberBankAccount}");

            return bankAccount.NumberBankAccount;
        }

        public int CreateAccount(decimal balance, BankAccountType bankAccountType)
        {
            BankAccount bankAccount = new BankAccount(balance, bankAccountType);
            ArrayBankAccount.Add(bankAccount.NumberBankAccount, bankAccount);

            Console.WriteLine($"Создан новый банковский аккаунт с номером {bankAccount.NumberBankAccount}");

            return bankAccount.NumberBankAccount;
        }

        public bool RemoveAccount(int numberBankAccount)
        {
            if (!ArrayBankAccount.ContainsKey(numberBankAccount))
            {
                Console.WriteLine("Нету аккаунта с данным номером");
                return false;
            }
            ArrayBankAccount.Remove(numberBankAccount);
            Console.WriteLine($"Аккаунт с номером {numberBankAccount} удален");
            return true;
        }
    }
}


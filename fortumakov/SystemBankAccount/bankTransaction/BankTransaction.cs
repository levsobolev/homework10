using System;
using fortumakov.SystemBankAccount.transactionType;

namespace fortumakov.SystemBankAccount.bankTransaction
{
    public class BankTransaction
    {
        public readonly DateTime DateTransaction;
        public readonly decimal Amount;
        public readonly TransactionType TransactionType;

        internal BankTransaction(decimal amount, TransactionType transactionType)
        {
            DateTransaction = DateTime.Now;
            Amount = amount;
            TransactionType = transactionType;
        }
    }
}
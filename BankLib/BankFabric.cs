using System;
using System.Collections.Generic;
namespace BankLib
{
    public class BankFabric
    {
        private static Dictionary<Guid, BankAccount> bankAccounts = new Dictionary<Guid, BankAccount>();
        public static void Remove(Guid guid)
        {
            bankAccounts.Remove(guid);
        }
        public static void CreateAccount()
        {
            BankAccount bankAccount = new BankAccount();
            bankAccounts.Add(bankAccount.Id, bankAccount);
        }
        public static void CreateAccount(decimal balace)
        {
            BankAccount bankAccount = new BankAccount(balace);
            bankAccounts.Add(bankAccount.Id, bankAccount);
        }
        public static void CreateAccount(BankAccountType type)
        {
            BankAccount bankAccount = new BankAccount(type);
            bankAccounts.Add(bankAccount.Id, bankAccount);
        }
        public static void CreateAccount(decimal balace, BankAccountType type)
        {
            BankAccount bankAccount = new BankAccount(balace, type);
            bankAccounts.Add(bankAccount.Id, bankAccount);
        }
        public static void Write()
        {
            foreach (var keyValue in bankAccounts)
            {
                keyValue.Value.Info();
            }
        }
    }
}
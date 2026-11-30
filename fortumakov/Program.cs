using BankLibrary;
using BuildLibrary;
using fortumakov.book;
using fortumakov.complexNumbers;
using fortumakov.rationalNumbers;

namespace fortumakov
{
    public class Program
    {

        public static void Task111and112()
        {
            FabricBankAccount fabricBankAccount = new FabricBankAccount();

            int numberBankAccount1 = fabricBankAccount.CreateAccount();
            int numberBankAccount2 = fabricBankAccount.CreateAccount(BankAccountType.Current);
            int numberBankAccount3 = fabricBankAccount.CreateAccount(10000);
            int numberBankAccount4 = fabricBankAccount.CreateAccount(10000, BankAccountType.Current);

            fabricBankAccount.RemoveAccount(numberBankAccount1);
            fabricBankAccount.RemoveAccount(5);
        }

        public static void TaskHome111and112()
        {
            int numberBuild1 = Creator.CreateBuild();
            int numberBuild2 = Creator.CreateBuild(30, 10, 60, 3);
            int numberBuild3 = Creator.CreateBuild();
            int numberBuild4 = Creator.CreateBuild(60, 20, 120, 6);

            Creator.RemoveBuild(numberBuild1);
            Creator.RemoveBuild(5);
        }

        public static void Task121()
        {
            FabricBankAccount fabricBankAccount1 = new FabricBankAccount();
            int numberBankAccount1 = fabricBankAccount1.CreateAccount(5000, BankAccountType.Current);
            int numberBankAccount2 = fabricBankAccount1.CreateAccount(5000, BankAccountType.Current);
            int numberBankAccount3 = fabricBankAccount1.CreateAccount(12000, BankAccountType.Savings);

            Console.WriteLine(fabricBankAccount1.ArrayBankAccount[numberBankAccount1]); 
            Console.WriteLine(fabricBankAccount1.ArrayBankAccount[numberBankAccount3]);

            Console.WriteLine($"{fabricBankAccount1.ArrayBankAccount[numberBankAccount1] == fabricBankAccount1.ArrayBankAccount[numberBankAccount2]}");        
            Console.WriteLine($"{fabricBankAccount1.ArrayBankAccount[numberBankAccount1].Equals(fabricBankAccount1.ArrayBankAccount[numberBankAccount2])}"); 
            Console.WriteLine($"{fabricBankAccount1.ArrayBankAccount[numberBankAccount1] != fabricBankAccount1.ArrayBankAccount[numberBankAccount3]}");         

            Console.WriteLine($"{fabricBankAccount1.ArrayBankAccount[numberBankAccount1].GetHashCode()}");
            Console.WriteLine($"{fabricBankAccount1.ArrayBankAccount[numberBankAccount2].GetHashCode()}"); 
        }

        public static void Task122()
        {
            RationalNumbers number1 = new RationalNumbers(1,12);
            RationalNumbers number2 = new RationalNumbers(1,4);
            RationalNumbers number3 = new RationalNumbers(1,3);
            RationalNumbers number4 = new RationalNumbers(1,2);

            Console.WriteLine(number1 + number2);
            Console.WriteLine(number2 - number3);
            Console.WriteLine(number1 * number4);
            Console.WriteLine(number4 / number2);
            Console.WriteLine((float)number4);
            Console.WriteLine(number1 == number2);
            Console.WriteLine(number4 % number1);
        }

        public static void TaskHome121()
        {
            ComplexNumbers number1 = new ComplexNumbers(1,5);
            ComplexNumbers number2 = new ComplexNumbers(3,6);
            ComplexNumbers number3 = new ComplexNumbers(4,7);
            ComplexNumbers number4 = new ComplexNumbers(1, 5);

            Console.WriteLine(number1 + number2);
            Console.WriteLine(number3 - number1);
            Console.WriteLine(number2 * number3);
            Console.WriteLine(number1 == number3);
            Console.WriteLine(number1.Equals(number4));
        }

        public static void TaskHome122()
        {
            Book[] initialBooks =
            {
                new Book("Преступление и наказание", "Ф. М. Достоевский", "Эксмо"),
                new Book("Мастер и Маргарита", "М. А. Булгаков", "АСТ"),
                new Book("Война и мир", "Л. Н. Толстой", "Азбука")
            };

            BookCollection library = new BookCollection(initialBooks);

            Console.WriteLine("Исходный список:");
            library.PrintAll();

            Console.WriteLine("Сортировка по названию:");
            library.Sort(BookCollection.CompareByTitle);
            library.PrintAll();

            Console.WriteLine("Сортировка по автору:");
            library.Sort(BookCollection.CompareByAuthor);
            library.PrintAll();

            Console.WriteLine("Сортировка по издательству:");
            library.Sort(BookCollection.CompareByPublisherHouse);
            library.PrintAll();
        }

        public static void Main(string[] args)
        {
            Task111and112();

            TaskHome111and112();

            Task121();

            Task122();

            TaskHome121();

            TaskHome122();
        }
    }
}

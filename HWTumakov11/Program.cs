using BankLib;
using BuildingLib;
using HWTumakov.BookShelf;
using HWTumakov.ComplexNums;
using HWTumakov.RationalNums;
using HWTumakov11.BankFabric;
namespace HomeWork
{
    internal class Program
    {
        public static void Main()
        {
            //Упражнение 11.1
            HWTumakov11.BankFabric.BankFabric.CreateAccount(123123);
            HWTumakov11.BankFabric.BankFabric.CreateAccount(HWTumakov11.BankFabric.BankAccountType.investment);
            HWTumakov11.BankFabric.BankFabric.CreateAccount(1111, HWTumakov11.BankFabric.BankAccountType.credit);
            HWTumakov11.BankFabric.BankFabric.Write();
            Guid id = Guid.Empty;
            Console.WriteLine("\nвведите гуид аккаунта, который хотите удалить из списка");
            if (Guid.TryParse(Console.ReadLine(), out id))
            {
                HWTumakov11.BankFabric.BankFabric.Remove(id);
            }
            HWTumakov11.BankFabric.BankFabric.Write();
            // упражнение 11.2
            Console.WriteLine("\nзадаие 11.2 из библиотеки");
            BankLib.BankFabric.CreateAccount(123123);
            BankLib.BankFabric.CreateAccount(BankLib.BankAccountType.investment);
            BankLib.BankFabric.CreateAccount(1111, BankLib.BankAccountType.credit);
            BankLib.BankFabric.Write();
            id = Guid.Empty;
            Console.WriteLine("\nвведите гуид аккаунта, который хотите удалить из списка");
            if (Guid.TryParse(Console.ReadLine(), out id))
            {
                BankLib.BankFabric.Remove(id);
            }
            BankLib.BankFabric.Write();
            //домашнее задание 11.1
            Console.WriteLine("\nздания");
            HWTumakov11.Building.BuildingFabric.CreateBuilding((float)123.123);
            HWTumakov11.Building.BuildingFabric.CreateBuilding(312, 123, 213, 11);
            HWTumakov11.Building.BuildingFabric.CreateBuilding(115);
            HWTumakov11.Building.BuildingFabric.CreateBuilding(12, 11);
            HWTumakov11.Building.BuildingFabric.Write();

            HWTumakov11.Building.BuildingFabric.Remove(2);
            Console.WriteLine("\nудалили здание 2");
            HWTumakov11.Building.BuildingFabric.Write();
            //домашнее задание 11.2
            Console.WriteLine("\nздания из библиотеки");
            BuildingLib.BuildingFabric.CreateBuilding((float)123.123);
            BuildingLib.BuildingFabric.CreateBuilding(312, 123, 213, 11);
            BuildingLib.BuildingFabric.CreateBuilding(115);
            BuildingLib.BuildingFabric.CreateBuilding(12, 11);
            BuildingLib.BuildingFabric.Write();

            BuildingLib.BuildingFabric.Remove(2);
            Console.WriteLine("\nудалили здание 2");
            BuildingLib.BuildingFabric.Write();
            // упражнение 12.1
            Console.WriteLine("\nзадания про банки");
            HWTumakov11.BankFabric.BankAccount bank1 = new HWTumakov11.BankFabric.BankAccount(123123, HWTumakov11.BankFabric.BankAccountType.credit);
            HWTumakov11.BankFabric.BankAccount bank2 = new HWTumakov11.BankFabric.BankAccount(312123, HWTumakov11.BankFabric.BankAccountType.savings);
            Console.WriteLine($"равенство: {bank1 == bank2}");
            Console.WriteLine($"неравентсво: {bank1 != bank2}");
            Console.WriteLine($"Equals: {HWTumakov11.BankFabric.BankAccount.Equals(bank1, bank1)}");
            Console.WriteLine($"GetHashCode: {bank2.GetHashCode()}");
            Console.WriteLine($"ToString(): {bank1.ToString()}");
            // упражнение 12.2
            Console.WriteLine("\nпространстворациональных чисел");
            RationalNums rnum1 = new RationalNums(1, 2);
            RationalNums rnum2 = new RationalNums(3, 4);
            Console.WriteLine($"rnum1 == rnum2: {rnum1 == rnum2}");
            Console.WriteLine($"Equals: {RationalNums.Equals(rnum1, rnum2)}");
            Console.WriteLine($"rnum1 < rnum2: {rnum1 < rnum2}");
            RationalNums sum = rnum1 + rnum2;
            Console.WriteLine($"cумма: {sum.ToString()}");
            rnum1++;
            Console.WriteLine($"r1num++: {rnum1.ToString()}");
            Console.WriteLine($"дробь: {rnum2.ToString()}");
            RationalNums mult = rnum1 * rnum2;
            Console.WriteLine($"умножение: {mult.ToString()}");
            RationalNums mod = rnum1 % rnum2;
            Console.WriteLine($"остаток: {mod.ToString()}");
            Console.WriteLine($"в int: {(int)rnum2}");
            Console.WriteLine($"в float: {(float)rnum2}");
            RationalNums fromInt = 5;
            RationalNums fromFloat = 2.5f;
            Console.WriteLine($"из int: {fromInt.ToString()}");
            Console.WriteLine($"из float: {fromFloat.ToString()}");
            // дз 12.1
            Console.WriteLine("\nпространство комплексных чисел");
            ComplexNums a = new ComplexNums(3, 2);
            ComplexNums b = new ComplexNums(1, -4);
            Console.WriteLine($"сложение: {(a + b).ToString()}");
            Console.WriteLine($"вычитание: {(a - b).ToString()}");
            Console.WriteLine($"умножение: {(a * b).ToString()}");
            ComplexNums c = new ComplexNums(3, 2);
            Console.WriteLine($"равенство: {a == c}");
            Console.WriteLine($"неравенство: {a != b}");
            Console.WriteLine($"метод ToString(): {a.ToString()}");
            // дз 12.2
            Console.WriteLine("\nзадание про книги");
            BookShelf books = new BookShelf();
            books.Add(new Book("a", "b", "c"));
            books.Add(new Book("c", "b", "a"));
            books.Add(new Book("b", "a", "c"));
            books.Sort(BookShelf.ByName);
            Console.WriteLine("\nсортировка по названия");
            books.Write();
            books.Sort(BookShelf.ByAuthor);
            Console.WriteLine("\nсортировка по автору");
            books.Write();
            books.Sort(BookShelf.ByPublisher);
            Console.WriteLine("\nсортировка по публикатору");
            books.Write();
        }
    }
}
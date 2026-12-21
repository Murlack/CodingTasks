using MyLib;
namespace Task_23
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Создай бибилиотеку MyLib, создай там class Calculator,
            //создай там методы которые работают с 2 числами,
            //методы должны выполнять классические математические действия (+,-,*,/)

            Console.WriteLine(Calculator.addition(12,23));
            Console.WriteLine(Calculator.division(12,23));
            Console.WriteLine(Calculator.multiplication(12,23));
            Console.WriteLine(Calculator.subtraction(12,23));
        }
    }
}

namespace Operator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            Console.WriteLine(5 + 5);
            Console.WriteLine(5 - 3);
            Console.WriteLine(5 / 20); //Integer Division
            Console.WriteLine(5 % 20); //Remainder
            Console.WriteLine(5d / 20d); //Floating point Divison
            Console.WriteLine(5.0 / 20.0); //Floating point div can be either or both

            //Equality
            Console.WriteLine(5 > 2); //output True
            Console.WriteLine(5 < 2); //output False
            Console.WriteLine(5 == 2); //output False
            Console.WriteLine(5 != 2); //output True
            Console.WriteLine(5 >= 2); //output True
            Console.WriteLine(5 <= 2); //output False

            //pause
            Console.Read();
        }
    }
}

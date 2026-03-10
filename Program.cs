namespace Exercose_Ch9_3_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Test joe;
            joe = new Test();

            //joe.Mid = 80;
            //joe.Final = 90;
            
            joe.SetGrade(79, 99);

            Console.WriteLine(joe.GetAvg());
        }
    }
}

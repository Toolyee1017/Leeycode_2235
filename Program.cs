    namespace ConsoleApp1
    {
        internal class Program
        {
            static void Main(string[] args)
            {
                Console.WriteLine("輸入第一個數字:");
                int a = int.Parse(Console.ReadLine());
                Console.WriteLine("輸入第二個數字:");
                int b = int.Parse(Console.ReadLine());

                Console.WriteLine("總合為:");
                
                Console.WriteLine(Sum(a,b));
                
                int Sum(int a, int b)
                {
                int twosum;
                twosum = a + b;

                int result;
                result = twosum;
                return (twosum);
                }   
        }
        }
    }

using System.Threading.Tasks;
namespace Dz_threads_CSharp_Lock
{
    internal class Program
    {
        static int num = 0;
        //static object locker;
        public static void IncreaseOne()
        {
            for(int i = 0; i <= 1000; i++)
            {
                //lock (locker)
                //{
                    num++;
                    Console.WriteLine($"Thread1: {num}");
                //}
            }
        }
        public static void IncreaseTwo()
        {
            for(int i = 0; i <= 1000; i++)
            {
                //lock (locker)
                //{
                    num++;
                    Console.WriteLine($"Thread2: {num}");
                //}
            }
        }
        static void Main(string[] args)
        {
            int num = 0;
            Task task1 = Task.Run(IncreaseOne);
            Task task2 = Task.Run(IncreaseTwo);
        }
    }
}

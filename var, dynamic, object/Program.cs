namespace var__dynamic__object
{
    class Program
    {
        static void Main(string[] args)
        {
            object a = 2;
            a += 4;

            Console.WriteLine("a=" + a);

            Console.ReadKey(true);
        }
    }
}

namespace Exercise_Ch11_5_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Shape s;
            Circle c = new Circle();
            Rectangle r = new Rectangle();
            int i = 0;
            for (i = 1; i <= 2; i++)
            {
                if (i == 1)
                {
                    Console.Write("長方形");
                    s = r;
                }
                else
                {
                    Console.Write("圓形");
                    s = c;
                }   // 多型 
                Console.WriteLine("面積: " + s.Area());
            }
            Console.Read();

        }
    }
}

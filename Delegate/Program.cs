namespace Delegate
{
    internal class Program
    {
        public delegate void MessageHandler(string text);
        public delegate void NumberHandler(int number);
        static void Main(string[] args)
        {
            //MessageHandler handler = ShowMessage;
            //handler("hello");
            //NumberHandler handler2 = Double;
            //handler2(4);
            //handler2 += Square;
            //handler2(6);

            //Player player = new();
            //player.OnDeath += EnemyWin;
            //player.OnDeath += ShowGameOver;
            //player.TakeDamage(100);

        }

        

        static void ShowMessage( string message)
        {
            Console.WriteLine(message);
        }
        static void Double(int number) => Console.WriteLine($"Число удвоено: {number * 2}");
        static void Square(int number) => Console.WriteLine($"Квадрат: {number * number}");

        static void ShowGameOver() => Console.WriteLine("Game Over");
        static void EnemyWin() => Console.WriteLine("Враги празднуют победу!");
        }
}
}

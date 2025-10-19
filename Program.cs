namespace Khanov_ISP_231_Lab10_2_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //string name = null;
            //string result = name ?? "Default";
            //Console.WriteLine(result);

            //int? number = null;
            //Console.WriteLine(number);
            //number = 23;
            //Console.WriteLine(number);


            //Шаг 7.
            string? GetUserName(int id)
            {
                return id == 1 ? "Alice" : null;
            }

            var user = GetUserName(2);
            Console.WriteLine(user?.ToUpper());

            string? input = Console.ReadLine();
            if (input != null) Console.WriteLine($"Вы ввели: {input}");
            else Console.WriteLine("Вы ничего не ввели!");

            List<string?> names = new() { "Anna", null, "Bob" };
            foreach (var name in names)
            {
                Console.WriteLine(name?.Length ?? 0);
            }

            int? number1 = 5;
            Nullable<int> number2 = 5;

            PrintNullable(5);
            PrintNullable(null);

            void PrintNullable(int? number)
            {
                if (number.HasValue)
                {
                    Console.WriteLine(number.Value);
                    Console.WriteLine(number);
                }
                else
                {
                    Console.WriteLine("параметр равен null");
                }
            }

            int? number = null;
            Console.WriteLine(number);

            int? number5 = null;
            Console.WriteLine(number5.GetValueOrDefault());
            Console.WriteLine(number5.GetValueOrDefault(10));

            number5 = 15;
            Console.WriteLine(number5.GetValueOrDefault());
            Console.WriteLine(number5.GetValueOrDefault(10));

            // Датчики умного дома
            var tempSensor = new TemperatureSensor();
            var motionSensor = new MotionSensor();
            var smartLight = new SmartLight();

            // Подписываем методы на события
            tempSensor.OnOverheat += Notifier.SendTemperatureAlert;
            motionSensor.OnMotionDetected += Notifier.LogMotionEvent;
            motionSensor.OnMotionDetected += smartLight.TurnOn;

            // Симуляция работы датчиков
            Console.WriteLine("=== Симуляция умного дома ===");

            motionSensor.DetectMotion(true);
            Thread.Sleep(3000);
            smartLight.TurnOff();
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TraineeTask2
{
    class Program
    {
        static void Main(string[] args)
        {
            var orders = new List<Order>
            {
            new Order(100000, "Иванов", "Услуга"),
            new Order(50000, "Иванов", "Товар"),
            new Order(200000, "Петров", "Подписка"),
            new Order(75000, "Иванов", "Услуга"),
            new Order(30000, "Сидоров", "Товар")
            };


            var ivanovBonus = new ResultBonus("Иванов", orders);
            Console.WriteLine($"Бонус Иванова: {ivanovBonus.GetFinalBonus()}");

            var petrovBonus = new ResultBonus("Петров", orders);
            Console.WriteLine($"Бонус Петрова: {petrovBonus.GetFinalBonus()}");

            Console.ReadLine();
        }
    }
}

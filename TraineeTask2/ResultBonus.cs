using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TraineeTask2
{
    public class ResultBonus
    {
        public List<Order> Orders = new List<Order> { };
        private decimal _finalBonus = 0;
        public string SelectedManager { get; set; }

        public ResultBonus(string selectedManager, List<Order> orders)
        {
            SelectedManager = selectedManager;
            Orders = orders;
        }

        private void CalculateBonuses()
        {
            _finalBonus = 0;

            var managerOrders = Orders.Where(o => o.Manager == SelectedManager).ToList();

            foreach (Order order in managerOrders)
            {
                if (order.Category == "Услуга")
                {
                    _finalBonus += order.Summary * 0.015m;
                }
                else if (order.Category == "Товар")
                {
                    _finalBonus += order.Summary * 0.01m;
                }
                else if (order.Category == "Подписка")
                {
                    _finalBonus += order.Summary * 0.02m;
                }
            }

            if (managerOrders.Count > 20)
            {
                _finalBonus += 5000;
            }
        }

        public decimal GetFinalBonus()
        {
            CalculateBonuses();
            return _finalBonus;
        }
    }
}

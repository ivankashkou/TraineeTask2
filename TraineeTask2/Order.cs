using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TraineeTask2
{
    public class Order
    {
        public decimal Summary { get; set; } = 0;
        public string Manager { get; set; }
        public string Category { get; set; }
        
        public Order(decimal Summary, string Manager, string Category)
        {
            this.Summary = Summary;
            this.Manager = Manager;
            this.Category = Category;
        }
    }
}

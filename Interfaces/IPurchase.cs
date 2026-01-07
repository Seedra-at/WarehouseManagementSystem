using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WarehouseManagementSystem.Models;

namespace WarehouseManagementSystem.Interfaces
{
    public interface IPurchase
    {
        void AddItem(Product product, int quantity);
        decimal CalculateTotal();
        Order CompleteOrder(string customerName, IPayment payment);
    }
}

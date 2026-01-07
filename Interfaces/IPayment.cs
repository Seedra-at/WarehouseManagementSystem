using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WarehouseManagementSystem.Interfaces
{
    public interface IPayment
    {
        string GetPaymentMethod();
        bool ProcessPayment(decimal amount);
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Enums
{
    public enum PaymentMethod
    {
        Unknown = 0,
        CashOnDelivery = 1,
        OnlinePayment = 2,
        BankTransfer = 3,
        Wallet = 4
    }
}

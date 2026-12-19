using Domain.Entities.BaseEntities;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Xml;

namespace Domain.Entities
{
    public class Order : AuditableEntity
    {
        #region properties
        public int CustomerId { get; private set; }
        public DateTime OrderDate { get; private set; }
        public string OrderNumber { get; private set; }
        public StatusEnum Status { get; private set; }
        public decimal TotalAmount { get; private set; }
        public string ShippingAddress { get; private set; }
        public PaymentMethod PaymentMethod { get; private set; }
        //public Customer Customer { get; private set; }
        //public List<OrderItem> OrderItems { get; private set; } = new();
        //Hide List
        private readonly List<OrderItem> _orderItems = new();
        public IReadOnlyCollection<OrderItem> OrderItems => _orderItems;
        #endregion

        protected Order()
        {
        }

        private static void Validate(int customerId, string orderNumber, string shippingAddress)
        {
            if (customerId <= 0)
                throw new InvalidOperationException("Customer is required.");

            if (string.IsNullOrWhiteSpace(orderNumber))
                throw new InvalidOperationException("Order number is required.");

            if (string.IsNullOrWhiteSpace(shippingAddress))
                throw new InvalidOperationException("Shipping address is required.");
        }

        public Order(int customerId, string orderNumber, string shippingAddress)
        {
            Validate(customerId, orderNumber, shippingAddress);
            CustomerId = customerId;
            OrderDate = DateTime.UtcNow;
            Status = StatusEnum.Pending;
            OrderNumber = orderNumber.Trim();
            ShippingAddress = shippingAddress.Trim();
            PaymentMethod = PaymentMethod.Unknown;
            CreatedAt= DateTime.UtcNow;
        }

        private void ReCalculateTotalAmount()
        {
            TotalAmount = _orderItems.Sum(i => i.SubTotal);
        }

        public void ChangeOrderStatus(StatusEnum status)
        {
            //TODO: in business we can not update the status to pendding again.
            //We'll solve this when we define the order workflow.
            Status = status;
        }

        public void AddOrderItem(int productId, string productName, int quantity, decimal unitPrice)
        {
            var orderItem = new OrderItem(productId, productName, quantity, unitPrice);
            _orderItems.Add(orderItem);
            ReCalculateTotalAmount();
        }

        public void ChangeOrderItemQuantity(int orderItemId, int quantity)
        {
            var orderItem = _orderItems.FirstOrDefault(o => o.Id == orderItemId);
            if (orderItem != null)
            {
                throw new InvalidOperationException("ddkdkd");
            }
            orderItem.ChangeQuantity(quantity);
        }

        public void Pay()
        {
            ChangeOrderStatus(StatusEnum.Paid);
        }

        public void Cancel()
        {
            ChangeOrderStatus(StatusEnum.Cancelled);
        }

        public void Ship()
        {
            ChangeOrderStatus(StatusEnum.Shipped);
        }

        public void MarkAsDelivered()
        {
            ChangeOrderStatus(StatusEnum.Delivered);
        }
    }
}

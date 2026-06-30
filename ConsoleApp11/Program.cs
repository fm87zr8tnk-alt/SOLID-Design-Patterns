using System;
using System.Collections.Generic;

namespace ConsoleApp8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Order myOrder = new Order();

            IOrderValidator validator = new OrderValidator();
            IOrderRepository repository = new OrderRepository();
            IOrderNotifier notifier = new OrderNotifier();

            OrderManager manager = new OrderManager(validator, repository, notifier);
            manager.Process(myOrder);

            Console.ReadLine();
        }
    }

    public class Order
    {
        public string Customer;
        public List<string> Items = new();
    }

    public interface IOrderValidator { void Validate(Order order); }
    public interface IOrderRepository { void Save(Order order); }
    public interface IOrderNotifier { void NotifyCustomer(Order order); }


    class OrderValidator : IOrderValidator
    {
        public virtual void Validate(Order order)
        {
            Console.WriteLine("Validation check done.");
        }
    }

    class OrderRepository : IOrderRepository
    {
        public virtual void Save(Order order)
        {
            Console.WriteLine("Save to database done.");
        }
    }

     class OrderNotifier : IOrderNotifier
    {
        public virtual void NotifyCustomer(Order order)
        {
            Console.WriteLine("Notification sent.");
        }
    }

    class OrderManager
    {
        private readonly IOrderValidator _validator;
        private readonly IOrderRepository _repository;
        private readonly IOrderNotifier _notifier;

        public OrderManager(IOrderValidator validator, IOrderRepository repository, IOrderNotifier notifier)
        {
            _validator = validator;
            _repository = repository;
            _notifier = notifier;
        }

        public void Process(Order order)
        {
            _validator.Validate(order);
            _repository.Save(order);
            _notifier.NotifyCustomer(order);
        }
    }
}
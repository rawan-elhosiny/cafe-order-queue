using System;
using System.Collections.Generic;
using System.Text;

namespace Task_cis
{
    internal class Order
    {
        string customerName;
        string _order;
        
       
        public Order(string cuName,string order)
        {
            customerName = cuName;
            _order = order;
        }
        public static void AddOrder(string cusName, string order,List<Order>orders)
        {
            if (string.IsNullOrWhiteSpace(order) || string.IsNullOrWhiteSpace(cusName) )
            {
                Console.WriteLine("Order rejected: customer name or order are blank");
            }
            else
            {
                orders.Add(new Order(cusName,order));
                Console.WriteLine("Order added successfully");
            }
             
        }
        public static void ServeOrder(List<Order> orders)
        {
            if (orders.Count == 0)
            {
                Console.WriteLine("No orders waiting");
            }
            else
            {
                Console.WriteLine($"customer name:{orders[0].customerName }\n order: {orders[0]._order}");
                orders.Remove(orders[0]);
            }
        }
        public static void waitingList(List<Order> orders)
        {
            foreach(var order in orders)
            {
                Console.WriteLine($"customer name:{order.customerName}\n order: {order._order}");
            }
            Console.WriteLine($" Number of waiting orders: {orders.Count}");
        }
        
        


    }
}

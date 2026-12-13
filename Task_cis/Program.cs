namespace Task_cis
{
    internal class Program
    {
        static void Main(string[] args)
        {

            List<Order> orders = new List<Order>();
            while (true)
            {
                Console.WriteLine("1-Add Order\n2-Serve Order\n3-Waiting List");
                Console.Write("Select an option: ");
                int option = int.Parse(Console.ReadLine());
                switch (option)
                {
                    case 1:
                        Console.Write("Customer Name: ");
                        string Name = Console.ReadLine();
                        Console.Write("Enter the Order: ");
                        string order = (Console.ReadLine());
                        Order.AddOrder(Name, order, orders);
                        break;
                    case 2:
                        Order.ServeOrder(orders);
                        break;
                    case 3:
                        Order.waitingList(orders);
                        break;
                    default:
                        Console.WriteLine("Invalid Options");
                        break;

                }
            }
        }
    }
}

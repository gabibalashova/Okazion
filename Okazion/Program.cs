namespace Okazion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter how many users there are: ");
            int userCount = int.Parse(Console.ReadLine());

            List<User> users = new List<User>();
            List<Item> items = new List<Item>();

            for (int i = 0; i < userCount; i++)
            {
                Console.WriteLine($"User {i + 1}:");
                Console.Write("Enter id: ");
                int id = int.Parse(Console.ReadLine());
                Console.Write("Enter username: ");
                string name = Console.ReadLine();
                Console.Write("Enter password: ");
                int password = int.Parse(Console.ReadLine());
                Console.Write("Enter budget: ");
                int budget = int.Parse(Console.ReadLine());
                User temp = new User(name, id, password, budget);
                users.Add(temp);
                Console.WriteLine();
            }
            Console.Write("Enter amount of products: ");
            int itemCount = int.Parse(Console.ReadLine());

            for (int i = 0; i < itemCount; i++)
            {
                Console.Write("Enter item name: ");
                string name = Console.ReadLine();
                Console.Write("Enter item id: ");
                int itemId = int.Parse(Console.ReadLine());
                Console.Write("Enter price: ");
                int price = int.Parse(Console.ReadLine());
                Item temp = new Item(name, itemId, price);
                items.Add(temp);
                Console.WriteLine();
            }
            Console.Clear();

            Console.WriteLine("Added successfully!");
            List<string> partici = new List<string>();
            int choice = 1; int userIndex = 0;

            Console.WriteLine("Enter for participation:");
            Console.WriteLine("(Enter x in username to stop)");

            do
            {
                Console.WriteLine("Do you want do add(1) or remove(2) a participant or buy(3)?");
                choice = int.Parse(Console.ReadLine());
                if (choice > 3 || choice < 1)
                {
                    Console.WriteLine("Invalid choice!!");
                    Console.WriteLine("Please enter again");
                    continue;
                }
                if (choice == 1)
                {
                    Console.Write("Enter username: ");
                    string username = Console.ReadLine();
                    bool userFound = false;
                    for (int i = 0; i < users.Count; i++)
                    {
                        if (users[i].Name == username)
                        {
                            userIndex = i;
                            userFound = true;
                            break;
                        }
                    }
                    if (!userFound)
                    {
                        Console.WriteLine("User not found!!");
                        Console.WriteLine("Please enter again");
                        continue;
                    }
                    Console.Write("Enter password: ");
                    int password = int.Parse(Console.ReadLine());

                    if (users[userIndex].Password != password)
                    {
                        Console.WriteLine("Wrong user or password!!");
                        Console.WriteLine("Please enter again");
                        continue;
                    }
                    partici.Add(username);
                    Console.WriteLine("Logged in!");

                }
                if (choice == 2)
                {
                    Console.Write("Enter username to remove:");
                    string remove = Console.ReadLine();
                    if (!partici.Contains(remove))
                    {
                        Console.WriteLine("User not found in participants!!");
                        Console.WriteLine("Please enter again");
                        continue;
                    }
                    partici.Remove(remove);
                }
                Console.Clear();

            } while (choice != 3);
            Console.WriteLine("Items we have:");

            for (int i = 0; i < items.Count; i++)
            {
                Console.WriteLine($"Item {i}: {items[i].NameProduct} Price: {items[i].Price}");
            }
            Console.Write("Enter the name of the item you want to bid on: ");
            string itemBiding = Console.ReadLine();

            while (!items.Any(item => item.NameProduct.Equals(itemBiding, StringComparison.OrdinalIgnoreCase)))
            {
                Console.WriteLine("Item not found!!");
                Console.WriteLine("Please enter again");
                itemBiding = Console.ReadLine();
            }
            List<int> bids = new List<int>();

            for (int i = 0; i < partici.Count; i++)
            {
                Console.WriteLine($"Enter {partici[i]}'s bid: ");
                int bid = int.Parse(Console.ReadLine());
                if (bid > users.Find(x => x.Name == partici[i]).Budget)
                {
                    Console.WriteLine($"You don't have enouth money to bid that, so we'll just use all the budget you have which is: {users.Find(x => x.Name == partici[i]).Budget}");
                    bids.Add(users.Find(x => x.Name == partici[i]).Budget);
                }
                else
                {
                    bids.Add(bid);
                }
            }
            int biggestBid = 0; int winnerIndex = 0;

            for (int i = 0; i < bids.Count; i++)
            {
                if (biggestBid > bids[i])
                {
                    biggestBid = bids[i];
                    winnerIndex = i;
                }
            }

            Console.Clear();
            Console.WriteLine($"The winner is: {partici[winnerIndex]} with a bid of: {biggestBid}");
        }
    }
}

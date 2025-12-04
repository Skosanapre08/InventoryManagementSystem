using System;
namespace InventoryManagementSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            InventoryManager manager = new InventoryManager();
            manager.LoadData();
            bool running = true;

            while (running)
            {
                Console.Clear();
                Console.WriteLine("=== INVENTORY MANAGEMENT SYSTEM ===");
                Console.WriteLine("1. Add Item");
                Console.WriteLine("2. View Items");
                Console.WriteLine("3. Update Item");
                Console.WriteLine("4. Delete Item");
                Console.WriteLine("5. Search Item");
                Console.WriteLine("6. Exit");
                Console.Write("Select an option: ");

                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1": manager.AddItem(); break;
                    case "2": manager.ViewItems(); break;
                    case "3": manager.UpdateItem(); break;
                    case "4": manager.DeleteItem(); break;
                    case "5": manager.SearchItem(); break;
                    case "6": running = false; manager.SaveData(); break;
                    default: Console.WriteLine("Invalid choice. Press Enter."); Console.ReadLine(); break;
                }
            }
        }
    }
}
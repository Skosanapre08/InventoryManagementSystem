using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

namespace InventoryManagementSystem
{
    public class InventoryManager
    {
        private List<InventoryItem> items = new List<InventoryItem>();
        private string filePath = "inventory.dat";

        public void AddItem()
        {
            InventoryItem item = new InventoryItem();
            Console.Write("Enter Item ID: ");
            item.ID = Console.ReadLine();
            Console.Write("Enter Item Name: ");
            item.Name = Console.ReadLine();
            Console.Write("Enter Quantity: ");
            item.Quantity = int.Parse(Console.ReadLine());
            Console.Write("Enter Price: ");
            item.Price = decimal.Parse(Console.ReadLine());
            items.Add(item);
        }

        public void ViewItems()
        {
            Console.WriteLine("ID\tName\tQuantity\tPrice");
            foreach (var item in items)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("Press Enter to continue...");
            Console.ReadLine();
        }

        public void UpdateItem()
        {
            Console.Write("Enter Item ID to update: ");
            string id = Console.ReadLine();
            InventoryItem item = items.Find(x => x.ID == id);
            if (item != null)
            {
                Console.Write("Enter New Name: ");
                item.Name = Console.ReadLine();
                Console.Write("Enter New Quantity: ");
                item.Quantity = int.Parse(Console.ReadLine());
                Console.Write("Enter New Price: ");
                item.Price = decimal.Parse(Console.ReadLine());
            }
            else Console.WriteLine("Item not found.");
        }

        public void DeleteItem()
        {
            Console.Write("Enter Item ID to delete: ");
            string id = Console.ReadLine();
            InventoryItem item = items.Find(x => x.ID == id);
            if (item != null) items.Remove(item);
            else Console.WriteLine("Item not found.");
        }

        public void SearchItem()
        {
            Console.Write("Enter Item Name to search: ");
            string name = Console.ReadLine();
            var foundItems = items.FindAll(x => x.Name.ToLower().Contains(name.ToLower()));
            foreach (var item in foundItems)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("Press Enter to continue...");
            Console.ReadLine();
        }

        public void SaveData()
        {
            using (FileStream fs = new FileStream(filePath, FileMode.Create))
            {
                BinaryFormatter formatter = new BinaryFormatter();
                formatter.Serialize(fs, items);
            }
        }

        public void LoadData()
        {
            if (File.Exists(filePath))
            {
                using (FileStream fs = new FileStream(filePath, FileMode.Open))
                {
                    BinaryFormatter formatter = new BinaryFormatter();
                    items = (List<InventoryItem>)formatter.Deserialize(fs);
                }
            }
        }
    }
}
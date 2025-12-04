namespace InventoryManagementSystem
{
    [Serializable]
    public class InventoryItem
    {
        public string ID { get; set; }
        public string Name { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }

        public override string ToString()
        {
            return $"{ID}\t{Name}\t{Quantity}\t{Price:C}";
        }
    }
}
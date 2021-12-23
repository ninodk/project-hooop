using System;
using System.Collections.Generic;
using System.Linq;

namespace Hooop.Client.Ordering
{
    public class Cart
    {
        private List<Item> items = new();
        public IReadOnlyList<Item> Items => items.AsReadOnly();
        public event Action OnCartChanged;
        public void NotifyCartChanged() => OnCartChanged?.Invoke();
        public double Total => items.Sum(x => x.Total);
        public void AddItem(int productId, string name, double price)
        {
            var existingItem = items.SingleOrDefault(x => x.ProductId == productId);

            if (existingItem == null)
            {
                Item item = new Item(productId, name, price);
                items.Add(item);
            }
            NotifyCartChanged();
        }

        public List<Item> GetItem()
        {
            return items;
        }

        public void RemoveItem(Item item)
        {
            items.Remove(item);
            NotifyCartChanged();
        }

        public class Item
        {
            public int ProductId { get; init; }
            public string Name { get; init; }
            public double Price { get; init; }
            public double Total => Price;

            public Item(int productId, string name, double price)
            {
                ProductId = productId;
                Name = name;
                Price = price;            }
        }
    }
}

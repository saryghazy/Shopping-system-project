using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shopping_system_project.Core
{
  
    public class Cart
    {
        private List<CartItem> items = new List<CartItem>();

        public IReadOnlyList<CartItem> Items => items;

        public void Add(Product product, int quantity)
        {
            var existing = items.FirstOrDefault(i => i.Product.Name == product.Name);

            if (existing != null)
            {
                existing.Quantity += quantity;
            }
            else
            {
                items.Add(new CartItem(product, quantity));
            }
        }

        public void Remove(string productName)
        {
            var item = items.FirstOrDefault(i => i.Product.Name == productName);
            if (item != null)
                items.Remove(item);
        }

        public void Clear()
        {
            items.Clear();
        }

        public decimal GetTotal()
        {
            return items.Sum(i => i.Product.Price * i.Quantity);
        }
    }
}

using Shopping_system_project.Core;
using System.Linq;

namespace Shopping_system_project.Logic
{
    public class RemoveItemAction : IAction
    {
        private readonly Cart cart;
        private readonly Product product;
        private readonly int quantity;

        public RemoveItemAction(Cart cart, Product product, int quantity)
        {
            this.cart = cart;
            this.product = product;
            this.quantity = quantity;
        }

        public void Execute()
        {
            cart.Remove(product.Name);
        }

        public void Undo()
        {
            cart.Add(product, quantity);
        }
    }
}
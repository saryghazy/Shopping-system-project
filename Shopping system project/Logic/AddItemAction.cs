using Shopping_system_project.Core;

namespace Shopping_system_project.Logic
{
    public class AddItemAction : IAction
    {
        private readonly Cart cart;
        private readonly Product product;
        private readonly int quantity;

        public AddItemAction(Cart cart, Product product, int quantity)
        {
            this.cart = cart;
            this.product = product;
            this.quantity = quantity;
        }

        public void Execute()
        {
            cart.Add(product, quantity);
        }

        public void Undo()
        {
            cart.Remove(product.Name);
        }
    }
}
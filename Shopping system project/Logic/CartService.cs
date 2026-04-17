using Shopping_system_project.Core;
using System;
using System.Linq;

namespace Shopping_system_project.Logic
{
    public class CartService
    {
        private readonly Cart cart;
        private readonly UndoService undoService;

        public CartService(Cart cart, UndoService undoService)
        {
            this.cart = cart;
            this.undoService = undoService;
        }

        public void Add(Product product, int qty)
        {
            var action = new AddItemAction(cart, product, qty);

            action.Execute();
            undoService.Save(action);
        }

        public void Remove(string name)
        {
            var item = cart.Items.FirstOrDefault(i => i.Product.Name == name);

            if (item == null)
                return;

            var action = new RemoveItemAction(cart, item.Product, item.Quantity);

            action.Execute();
            undoService.Save(action);
        }

        public void Undo()
        {
            undoService.Undo();
        }
        public void Redo()
        {
            undoService.Redo();
        }
        public decimal Checkout()
        {
            var total = cart.GetTotal();
            cart.Clear();
            return total;
        }

        public void View()
        {
            if (!cart.Items.Any())
            {
                Console.WriteLine("Cart is empty.");
                return;
            }

            foreach (var item in cart.Items)
            {
                Console.WriteLine($"{item.Product.Name} x{item.Quantity} = {item.Product.Price * item.Quantity}");
            }
        }
    }
}
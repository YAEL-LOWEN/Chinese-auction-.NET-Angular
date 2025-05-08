using Server.Models;

namespace Server.Repository
{
    public interface IShoppingCartRepository
    {
        Task< List<ShoppingCart>> GetAllShoppingCart();
        Task CreateShoppingCart(ShoppingCart gift);
        Task UpdateShoppingCart(ShoppingCart gift);
        Task DeleteShoppingCart(ShoppingCart gift);
        Task<List<GiftPurchase>> GetShoppingCartByUser(int UserId);
    }
}

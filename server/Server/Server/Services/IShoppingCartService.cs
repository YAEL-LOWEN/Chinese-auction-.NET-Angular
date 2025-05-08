using Server.Models;

namespace Server.Services
{
    public interface IShoppingCartService
    {
        Task<bool> CreateShoppingCart(int userId, int giftId);
         Task<bool> DeleteShoppingCart(int id);
        Task<List<ShoppingCart>> GetAllShoppingCart();
         Task<bool> UpdateShoppingCart(ShoppingCart gift, int? amount);
        Task Purchese(int userId);

        Task< List<GiftPurchase>> GetShoppingCartByUser(int UserId);
 
    }
}

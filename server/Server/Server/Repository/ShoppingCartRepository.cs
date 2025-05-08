using Microsoft.EntityFrameworkCore;
using Server.Models;

namespace Server.Repository
{
    public class ShoppingCartRepository: IShoppingCartRepository
    {
        private readonly DBContext _DbContext;
        private readonly ILogger<ShoppingCartRepository> _logger;
        public ShoppingCartRepository(DBContext DbContext, ILogger<ShoppingCartRepository> logger)
        {
            _DbContext = DbContext;
            _logger = logger;
        }

       
        public async Task<List<ShoppingCart>> GetAllShoppingCart()
        {
            try
            {
                return await _DbContext.ShoppingCart.ToListAsync();
            }
            catch (Exception ex)
            {
                // לוג של השגיאה
                _logger.LogError(ex, "Error occurred while getting all shopping carts.");
                throw new Exception("An error occurred while retrieving all shopping carts. Details: " + ex.Message);
            }
        }

       
        public async Task CreateShoppingCart(ShoppingCart gift)
        {
            try
            {
                if (_DbContext == null)
                {
                    throw new InvalidOperationException("DbContext is disposed or unavailable.");
                }

                _DbContext.ShoppingCart.Add(gift);
                await _DbContext.SaveChangesAsync(); 
            }
            catch (Exception ex)
            {
                
                _logger.LogError(ex, "Error occurred while creating shopping cart.");
                throw new Exception("An error occurred while creating the shopping cart. Details: " + ex.Message);
            }
        }

      
        public async Task DeleteShoppingCart(ShoppingCart gift)
        {
            try
            {
                _DbContext.ShoppingCart.Remove(gift);
                await _DbContext.SaveChangesAsync(); 
            }
            catch (Exception ex)
            {
                // לוג של השגיאה
                _logger.LogError(ex, "Error occurred while deleting shopping cart.");
                throw new Exception("An error occurred while deleting the shopping cart. Details: " + ex.Message);
            }
        }

       
        public async Task UpdateShoppingCart(ShoppingCart gift)
        {
            try
            {
                _DbContext.ShoppingCart.Update(gift);
                await _DbContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                // לוג של השגיאה
                _logger.LogError(ex, "Error occurred while updating shopping cart.");
                throw new Exception("An error occurred while updating the shopping cart. Details: " + ex.Message);
            }
        }
        public async Task<List<GiftPurchase>> GetShoppingCartByUser(int UserId)
        {
            try
            {
                var UserShoppingCart = await GetAllShoppingCart();
                var UserItems = UserShoppingCart.Where(x => x.UserId == UserId).ToList();
                List<GiftPurchase> GiftPurchases = new List<GiftPurchase>();

                foreach (var item in UserItems)
                {
                    var gift = await _DbContext.Gifts.FirstOrDefaultAsync(x => x.Id == item.GiftId);
                    if (gift != null)
                    {
                        GiftPurchase Gift = new GiftPurchase
                        {
                            IdPurchase = item.Id,
                            GiftId = item.GiftId,
                            Name = gift.Name,
                            Price = gift.Price,
                            Image = gift.Image,
                            Amount = item.Amount
                        };
                        GiftPurchases.Add(Gift);
                    }
                }

                return GiftPurchases;
            }
            catch (Exception ex)
            {
                // לוג של השגיאה
                _logger.LogError(ex, "Error occurred while getting shopping cart details for user with ID: " + UserId);
                throw new Exception("An error occurred while retrieving shopping cart details. Details: " + ex.Message);
            }
        }
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Server.Models;
using Server.Repository;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

namespace Server.Services
{
    public class ShoppingCartService: IShoppingCartService
    {


        private readonly IShoppingCartRepository _ShoppingCartRepository;
        private readonly IGiftRepository _giftRepository;
        private readonly IPurchasRepository _purchasRepository;
        private readonly IPurchasService _purchasService;
        private readonly ILogger<ShoppingCartService> _logger;

        public ShoppingCartService(IShoppingCartRepository shoppingCartRepository, IGiftRepository giftRepository, IPurchasRepository purchasRepository, IPurchasService purchasService, ILogger<ShoppingCartService> logger)
        {
            _ShoppingCartRepository = shoppingCartRepository;
            _giftRepository = giftRepository;
            _purchasRepository = purchasRepository;
            _purchasService = purchasService;
            _logger = logger;
        }
      
        public async Task<bool> CreateShoppingCart(int userId, int giftId)
        {
            try
            {
                var LshoppingCarts =await _ShoppingCartRepository.GetAllShoppingCart();
                var currentGift = LshoppingCarts.Find(x => x.GiftId == giftId && x.UserId == userId);
                if (currentGift == null)
                {
                    var allGift = await _giftRepository.GetAllGift();
                    var gift = allGift.FirstOrDefault(x => x.Id == giftId);
                    if (gift == null)
                        return false;

                    ShoppingCart shoppingCart = new ShoppingCart
                    {
                        GiftId = giftId,
                        UserId = userId,
                        Amount = 1
                    };
                    await _ShoppingCartRepository.CreateShoppingCart(shoppingCart);
                    return true;
                }
                else
                {
                   await UpdateShoppingCart(currentGift, currentGift.Amount + 1);
                    return true;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while creating shopping cart for userId: " + userId + " and giftId: " + giftId);
                throw new Exception("An error occurred while creating shopping cart. Details: " + ex.Message);
            }
        }
   
        public async Task<List<ShoppingCart>> GetAllShoppingCart()
        {
            try
            {
                return await _ShoppingCartRepository.GetAllShoppingCart();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting all shopping carts.");
                throw new Exception("An error occurred while getting all shopping carts. Details: " + ex.Message);
            }
        }

        public async Task<List<GiftPurchase>> GetShoppingCartByUser(int UserId)
        {
            try
            {
                return await _ShoppingCartRepository.GetShoppingCartByUser(UserId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting shopping cart for userId: " + UserId);
                throw new Exception("An error occurred while getting shopping cart for user. Details: " + ex.Message);
            }
        }

        public async Task<bool> DeleteShoppingCart(int id)
        {
            try
            {
                var allShoppingCart = await _ShoppingCartRepository.GetAllShoppingCart();
                var currGift = allShoppingCart.FirstOrDefault (x => x.Id == id);
                if (currGift != null)
                {
                    await _ShoppingCartRepository.DeleteShoppingCart(currGift);
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while deleting shopping cart with id: " + id);
                throw new Exception("An error occurred while deleting shopping cart. Details: " + ex.Message);
            }
        }

        public async Task<bool> UpdateShoppingCart(ShoppingCart gift, int? amount)
        {
            try
            {
                gift.Amount = amount ?? gift.Amount;
               await _ShoppingCartRepository.UpdateShoppingCart(gift);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating shopping cart.");
                throw new Exception("An error occurred while updating shopping cart. Details: " + ex.Message);
            }
        }

        public async Task Purchese(int userId)
        {
            try
            {
                var AllShoppingCart= await _ShoppingCartRepository.GetAllShoppingCart();
                var ShoppingCartOfUser = AllShoppingCart.FindAll(x => x.UserId == userId).ToList();
                if (ShoppingCartOfUser == null || !ShoppingCartOfUser.Any())
                    throw new Exception("No products in the shopping cart.");
                else
                {
                    foreach (var shoppingCart in ShoppingCartOfUser)
                    {
                        await _purchasService.CreatePurchas(shoppingCart.UserId, shoppingCart.GiftId, shoppingCart.Amount);
                        _ShoppingCartRepository.DeleteShoppingCart(shoppingCart);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while processing purchase for userId: " + userId);
                throw new Exception("An error occurred while processing purchase. Details: " + ex.Message);
            }
        }





    }

    
}

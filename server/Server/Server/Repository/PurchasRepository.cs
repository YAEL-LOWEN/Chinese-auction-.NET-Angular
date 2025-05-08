using Microsoft.EntityFrameworkCore;
using Server.Models;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace Server.Repository
{
    public class PurchasRepository: IPurchasRepository
    {
        private readonly DBContext _DbContext;
        private readonly ILogger<PurchasRepository> _logger;

        public PurchasRepository(DBContext DbContext, ILogger<PurchasRepository> logger)
        {
            _DbContext = DbContext;
            _logger = logger;
        }

        public async Task<List<Purchas>> GetAllPurchas()
        {
            try
            {
                return await _DbContext.Purchases.ToListAsync();
            }
            catch (Exception ex)
            {
               
                _logger.LogError(ex, "Error occurred while getting all purchases");
                throw new Exception("An error occurred while retrieving all purchases. Details: " + ex.Message);
            }
        }

       
        public async Task CreatePurchas(Purchas purchas)
        {
            try
            {
                _DbContext.Purchases.Add(purchas);
                await _DbContext.SaveChangesAsync(); 
            }
            catch (Exception ex)
            {
                
                _logger.LogError(ex, "Error occurred while creating a purchase");
                throw new Exception("An error occurred while creating the purchase. Details: " + ex.Message);
            }
        }

        public async Task<List<Purchase_Buyer>> GetNumBuyers()
        {
            try
            {
                var purchasesWithNumBuyers = await _DbContext.Purchases
                    .GroupBy(p => p.GiftId)
                    .Select(g => new
                    {
                        Purchase = g.First(), // מביאים את ה-Purchase הראשון מתוך הקבוצה
                        NumBuyers = g.Select(p => p.Amount).Sum() // ספירת UserId ייחודיים
                    })
                    .ToListAsync();

                // המרת התוצאה לרשימה של Dictionary
                var result = purchasesWithNumBuyers.Select(g =>
                    new Purchase_Buyer
                    {
                        numBuyer = (int)g.NumBuyers,
                        gift = (from Gift in _DbContext.Gifts
                                where Gift.Id == g.Purchase.GiftId
                                join donor in _DbContext.Donors
                                on Gift.DonorId equals donor.Id
                                join Category in _DbContext.Categories
                                on Gift.CategoryId equals Category.Id
                                select new FullGift
                                {
                                    Id = Gift.Id,
                                    Name = Gift.Name,
                                    CategoryName = Category.Name,
                                    DonorName = donor.FullName,
                                    Price = Gift.Price,
                                    Image = Gift.Image,
                                }).FirstOrDefault()
                    }).ToList();

                return result;
            }
            catch (Exception ex)
            {
               
                _logger.LogError(ex, "Error occurred while getting number of buyers for gifts");
                throw new Exception("An error occurred while getting the number of buyers. Details: " + ex.Message);
            }
        }

        public async Task UpdatePurchas(Purchas purchase)
        {
            try
            {
                _DbContext.Purchases.Update(purchase);
                await _DbContext.SaveChangesAsync(); // שמירה אסינכרונית
            }
            catch (Exception ex)
            {
                // לוג של השגיאה
                _logger.LogError(ex, "Error occurred while updating a purchase");
                throw new Exception("An error occurred while updating the purchase. Details: " + ex.Message);
            }
        }

        
        public async Task<List<User>> PurchaseDetails(int GiftId)
        {
            try
            {
                var Purchas = await GetAllPurchas();
                var purchasesForGift = Purchas.Where(x => x.GiftId == GiftId).ToList();

                if (purchasesForGift.Count == 0)
                    return null;

                List<User> Users = new List<User>();
                foreach (var item in purchasesForGift)
                {
                    User user = await _DbContext.Users.FirstOrDefaultAsync(x => x.Id == item.UserId);
                    Users.Add(user);
                }

                return Users;
            }
            catch (Exception ex)
            {
                // לוג של השגיאה
                _logger.LogError(ex, "Error occurred while getting purchase details for gift ID: " + GiftId);
                throw new Exception("An error occurred while retrieving purchase details. Details: " + ex.Message);
            }
        }

        public async Task<List<WinnerDetalis>> GetWinnerDetalis()
        {
            try
            {
                var gift = await _DbContext.Gifts.ToListAsync();
                List<WinnerDetalis> WinnersDetalis = new List<WinnerDetalis>();

                foreach (var item in gift)
                {
                    WinnerDetalis winnerDetalis = new WinnerDetalis();
                    User user = await _DbContext.Users.FirstOrDefaultAsync(x => x.Id == item.WinnerId);
                    winnerDetalis.giftImage = item.Image;
                    winnerDetalis.giftName = item.Name;
                    winnerDetalis.user = user;
                    WinnersDetalis.Add(winnerDetalis);
                }

                return WinnersDetalis;
            }
            catch (Exception ex)
            {
                // לוג של השגיאה
                _logger.LogError(ex, "Error occurred while getting winner details");
                throw new Exception("An error occurred while retrieving winner details. Details: " + ex.Message);
            }
        }

    }
}

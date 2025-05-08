using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Console;
using Org.BouncyCastle.Cms;
using Server.Models;
using static System.Net.Mime.MediaTypeNames;

namespace Server.Repository
{
    public class GiftRepository: IGiftRepository
    {
        private readonly DBContext _DbContext;
        private readonly ILogger<GiftRepository> _logger;
        public GiftRepository(DBContext DbContext, ILogger<GiftRepository> logger)
        {
            _DbContext = DbContext;
            _logger = logger;
        }

        public async Task<List<Gift>> GetAllGift()
        {
            try
            {
                
                return await _DbContext.Gifts.ToListAsync();
            }
            catch (Exception e)
            {
               
                _logger.LogError(e, "Error occurred while getting all gifts");

               
                throw new Exception("An error occurred while retrieving the gifts. Details: " + e.Message);
            }
        }

        public async Task<List<Category>> GetAllCategory()
        {
            try
            {
                return await _DbContext.Categories.ToListAsync();
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Error occurred while getting all categories");
                throw new Exception("Logging from category, the exception: " + e.Message);
            }
        }
        public async Task<List<FullGift>> GetAllGiftWithName()

        {
            try
            {
                var fullGift = from gift in _DbContext.Gifts
                               join donor in _DbContext.Donors
                               on gift.DonorId equals donor.Id into donorGroup
                               from donor in donorGroup.DefaultIfEmpty()
                               join Category in _DbContext.Categories
                               on gift.CategoryId equals Category.Id into categoryGroup
                               from Category in categoryGroup.DefaultIfEmpty()
                               join Users in _DbContext.Users
                               on gift.WinnerId equals Users.Id into userGroup
                               from Users in userGroup.DefaultIfEmpty()
                               select new FullGift
                               {
                                   Id = gift.Id,
                                   Name = gift.Name,
                                   CategoryName = Category.Name != null ? Category.Name : null,
                                   DonorName = donor.FullName != null ? donor.FullName : null,
                                   Price = gift.Price,
                                   Image = gift.Image,
                                   WinnerName = Users.Name != null ? Users.Name : null,
                               };


                return await fullGift.ToListAsync();
            }

            catch (Exception e)
            {
                _logger.LogError(e, "Error occurred while getting all gifts with name");
                throw new Exception("Logging from gift, the exception: " + e.Message);
            }
        }
        public async Task DeleteGift(Gift gift)
        {
            try
            {
                _DbContext.Gifts.Remove(gift);
                await _DbContext.SaveChangesAsync();
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Error occurred while deleting the gift");
                throw new Exception("Logging from gift, the exception: " + e.Message);
            }
        }
        
        public async Task<string> CreateGift(FullGift gift)

        {
            try {
            var donorId = _DbContext.Donors.FirstOrDefault(x => x.FullName == gift.DonorName);
            if (donorId == null && gift.DonorName!="")
                return ("The details are wrong");
            var CategoryId = _DbContext.Categories.FirstOrDefault(x => x.Name == gift.CategoryName);
            if (CategoryId == null &&gift.CategoryName!="")
                return ("The details are wrong");


            Gift SimpleGift = new Gift
            {
                Id = gift.Id,
                Name = gift.Name,
                Price = gift.Price,
                Image = gift.Image,
                WinnerId = null
            };
            if ( gift.CategoryName != "")
            {
                SimpleGift.CategoryId = CategoryId.Id;
            }
            if(gift.DonorName != "")
            {
                SimpleGift.DonorId = donorId.Id;
            }
                _DbContext.Gifts.Add(SimpleGift);
           await  _DbContext.SaveChangesAsync();
            return ("successes"); }
            catch (Exception e)
            {
                _logger.LogError(e, "Error occurred while creating the gift");
                throw new Exception("Logging from gift, the exception: " + e.Message);
            }
        }
        public async Task UpdateGiftWithWinner(int giftId,int winnerId)
        {
            try { 
            var gift = await _DbContext.Gifts.FirstOrDefaultAsync(x => x.Id == giftId);

              
                if (gift != null)
                {
                    gift.WinnerId = winnerId; 
                    await _DbContext.SaveChangesAsync();
                }
                else
                {
                    _logger.LogWarning($"Gift with ID {giftId} not found.");
                }
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Error occurred while updating the gift with winner");
                throw new Exception("Logging from gift, the exception: " + e.Message);
            }

        }

        public async Task<string> UpdateGift(FullGift gift)

        {
            try
            {
            var donorId =await _DbContext.Donors.FirstOrDefaultAsync(x => x.FullName == gift.DonorName);
            if (donorId == null && gift.DonorName != "")
                return ("The details are wrong");
            var CategoryId = await _DbContext.Categories.FirstOrDefaultAsync(x => x.Name == gift.CategoryName);
            if (CategoryId == null && gift.CategoryName != null)
                return ("The details are wrong");

            Gift SimpleGift = new Gift
            {
                Id = gift.Id,
                Name = gift.Name,
                
                Price = gift.Price,
                Image = gift.Image

            };
            if (gift.CategoryName != null)
            {
                SimpleGift.CategoryId = CategoryId.Id;
            }
            else
                SimpleGift.CategoryId = null;
            if (gift.DonorName != null)
            {
                SimpleGift.DonorId = donorId.Id;
            }
            else
                SimpleGift.DonorId = null;
             
            _DbContext.Gifts.Update(SimpleGift);
                await _DbContext.SaveChangesAsync();
                return ("successes");
            }
            catch(Exception e)
            {
                _logger.LogError(e, "Error occurred while updating the gift");
                throw new Exception("Logging from gift, the exception: " + e.Message); }
               
           
        
        }
        public async Task<List<FullGift>> SortGift(string typeSort)
        {
            try
            {

                var GiftWithName = await GetAllGiftWithName();
                if (typeSort != "Price" && typeSort != "CategoryName")
                    return GiftWithName;
                if (typeSort == "Price")
                {
                    var fullGift = from gift in GiftWithName
                                   orderby gift.Price
                                   select new FullGift
                                   {
                                       Id = gift.Id,
                                       Name = gift.Name,
                                       CategoryName = gift.CategoryName,
                                       DonorName = gift.DonorName,
                                       Price = gift.Price,
                                       Image = gift.Image,
                                   };
                    return fullGift.ToList();
                }
                else
                {
                    var fullGift = from gift in GiftWithName
                                   orderby gift.CategoryName
                                   select new FullGift
                                   {
                                       Id = gift.Id,
                                       Name = gift.Name,
                                       CategoryName = gift.CategoryName,
                                       DonorName = gift.DonorName,
                                       Price = gift.Price,
                                       Image = gift.Image,
                                   };
                    return fullGift.ToList();
                }
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Error occurred while sorting gifts");
                throw new Exception("Logging from gift, the exception: " + e.Message);
            }
        }

    }
}

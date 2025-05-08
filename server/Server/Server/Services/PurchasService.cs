using Microsoft.EntityFrameworkCore;
using Server.Models;
using Server.Repository;

namespace Server.Services
{
    public class PurchasService: IPurchasService
    {

        private readonly IPurchasRepository _purchasRepository;
        private readonly IGiftRepository _giftRepository;
        private readonly IUserRepository _userRepository;
        private readonly FileLoggerService _FileLoggerService;
        private readonly ILogger<PurchasService> _logger;

        public PurchasService(IPurchasRepository purchasRepository, IGiftRepository giftRepository, IUserRepository userRepository, FileLoggerService fileLoggerService, ILogger<PurchasService> logger)
        {
            _purchasRepository = purchasRepository;
            _giftRepository = giftRepository;
            _userRepository = userRepository;
            _FileLoggerService = fileLoggerService;
            _logger = logger;
        }

        public async Task< List<Purchase_Buyer>> GetNumBuyers()
        {
            try
            {
                return await _purchasRepository.GetNumBuyers();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting the number of buyers.");
                throw new Exception("An error occurred while getting the number of buyers. Details: " + ex.Message);
            }
        }

        public async Task<List<Purchas>> GetAllPurchase()
        {
            try
            {
                return  await _purchasRepository.GetAllPurchas();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting all purchases.");
                throw new Exception("An error occurred while getting all purchases. Details: " + ex.Message);
            }
        }

        public async Task<List<Purchas>> GetPurchaseByUser(int UserId)
        {
            try
            {
                var ShoppingCart = await _purchasRepository.GetAllPurchas();
                var UserShoppingCart= ShoppingCart.Where(x => x.UserId == UserId).ToList();
                return UserShoppingCart;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting purchases for user ID: " + UserId);
                throw new Exception("An error occurred while getting purchases for user. Details: " + ex.Message);
            }
        }

        public async Task<bool> CreatePurchas(int userId, int giftId, int? amount)
        {
            try
            {
                var AllGift = await _purchasRepository.GetAllPurchas();
                var currentGift = AllGift.Find(x => x.GiftId == giftId && x.UserId == userId);
                if (currentGift == null)
                {
                    var allGift = await _giftRepository.GetAllGift();
                    var gift = allGift.FirstOrDefault(x => x.Id == giftId);
                    if (gift == null)
                    { 
                        return false;
}
                    Purchas purchas = new Purchas
                    {
                        GiftId = giftId,
                        UserId = userId,
                        Amount = amount
                    };
                   await _purchasRepository.CreatePurchas(purchas);
                    return true;
                }
                else
                {
                    Updatepurchase(currentGift, amount);
                    return true;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while creating purchase for user ID: " + userId + " and gift ID: " + giftId);
                throw new Exception("An error occurred while creating purchase. Details: " + ex.Message);
            }
        }

        public async Task Updatepurchase(Purchas purchase, int? amount)
        {
            try
            {
                purchase.Amount = amount + purchase.Amount;
               await _purchasRepository.UpdatePurchas(purchase);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating purchase.");
                throw new Exception("An error occurred while updating purchase. Details: " + ex.Message);
            }
        }

        public   int Random(int lengthOfList)
        {
            try
            {
                Random r = new Random();
                int winner = r.Next(0, lengthOfList);
                return winner;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while generating random winner.");
                throw new Exception("An error occurred while generating random winner. Details: " + ex.Message);
            }
        }
        public async Task Report(int UserId, int GiftId)
        {
            try
            {
                var user = await _userRepository.GetAllUser();
                var curuser = user.FirstOrDefault(x => x.Id == UserId);
                var gifts = await _giftRepository.GetAllGiftWithName();
                var gift = gifts.FirstOrDefault(x => x.Id == GiftId);

                Log($"Gift: {gift.Name}, Name of the winner: {curuser.Name}, Email: {curuser.Email}", "winner.txt");
               await _giftRepository.UpdateGiftWithWinner(GiftId, UserId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while reporting winner.");
                throw new Exception("An error occurred while reporting winner. Details: " + ex.Message);
            }
        }

     
        public async Task Raffle()
        {
            try
            {
                // שליפת כל הרכישות - כל הרכישות עבור כל המתנות
                var allPurchases = await _purchasRepository.GetAllPurchas();

                // קיבוץ הרכישות לפי GiftId - כך שנוכל להגריל על כל מתנה בנפרד
                var purchaseGroupsByGift = allPurchases
                    .GroupBy(p => p.GiftId)
                    .ToList();

               
                foreach (var giftGroup in purchaseGroupsByGift)
                {
                    var giftId = giftGroup.Key;
                    var giftPurchases = giftGroup.ToList();

                    
                    var purchaseList = new List<Purchas>();

                    
                    foreach (var purchase in giftPurchases)
                    {
                        // הכנס את הרוכש לרשימה בהתאם למספר הכרטיסים שהוא רכש
                        purchaseList.AddRange(Enumerable.Repeat(purchase,(int) purchase.Amount));
                    }
    
                   
                    if (purchaseList.Any())
                    {
                        
                        var winnerIndex = Random(purchaseList.Count);
                        var winnerPurchase = purchaseList[winnerIndex];

                       
                        await Report(winnerPurchase.UserId, winnerPurchase.GiftId);

                        
                    }
                    else
                    {
                        _logger.LogWarning($"לא היו רכישות עבור המתנה {giftId}. לא ניתן להגריל מנצח.");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while running the raffle.");
                       throw new Exception("An error occurred while running the raffle. Details: " + ex.Message);
            }
        }
        public async Task SumTotal()
        {
            try
            {
                Dictionary<string, int> sum = new Dictionary<string, int>();

                var NumBuyers =await _purchasRepository.GetNumBuyers();
                foreach (var gift in NumBuyers)
                {
                    sum.Add(gift.gift.Name, gift.numBuyer * (gift.gift.Price));
                }
                Log(sum, "sumTotal.txt");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while calculating the total sum.");
                throw new Exception("An error occurred while calculating the total sum. Details: " + ex.Message);
            }
        }

        public async Task<List<Purchase_Buyer>> SortByPrice()
        {
            try
            {
                var NumBuyers =await _purchasRepository.GetNumBuyers();
                var sortedList = NumBuyers.OrderByDescending(x => x.gift.Price).ToList();
                return sortedList;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while sorting buyers by price.");
                throw new Exception("An error occurred while sorting buyers by price. Details: " + ex.Message);
            }
        }

        public async Task<List<Purchase_Buyer>> SortByNumBuyer()
        {
            try
            {
                var NumBuyers =await _purchasRepository.GetNumBuyers();
                var sortedList = NumBuyers.OrderByDescending(x => x.numBuyer).ToList();
                return sortedList;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while sorting buyers by number.");
                throw new Exception("An error occurred while sorting buyers by number. Details: " + ex.Message);
            }
        }

        public void Log(string message, string _filePath)
        {
            try
            {
                using (StreamWriter writer = new StreamWriter(_filePath, append: true))
                {
                    writer.WriteLine($"{DateTime.Now}: {message}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to log message to file.");
                throw new Exception("An error occurred while logging the message. Details: " + ex.Message);
            }
        }

        public void Log(Dictionary<string, int> message, string _filePath)
        {
            foreach (var item in message)
            {
                try
                {
                    using (StreamWriter writer = new StreamWriter(_filePath, append: true))
                    {
                        writer.WriteLine($"{DateTime.Now}: {item.Key}: {item.Value}");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to log dictionary to file.");
                    throw new Exception("An error occurred while logging the dictionary. Details: " + ex.Message);
                }
            }
        }

        public async Task< List<User>> PurchaseDetails(int GiftId)
        {
            try
            {
                var user = await _purchasRepository.PurchaseDetails(GiftId);
                return user;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting purchase details.");
                throw new Exception("An error occurred while getting purchase details. Details: " + ex.Message);
            }
        }

        public async Task<List<WinnerDetalis>> GetWinnerDetalis()
        {
            try
            {
                return await _purchasRepository.GetWinnerDetalis();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting winner details.");
                throw new Exception("An error occurred while getting winner details. Details: " + ex.Message);
            }
        }




    }
}

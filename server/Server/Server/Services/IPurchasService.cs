using Microsoft.AspNetCore.Mvc;
using Server.Models;

namespace Server.Services
{
    public interface IPurchasService
    {

        Task<List<Purchase_Buyer>> GetNumBuyers();

       
       Task<bool> CreatePurchas(int userId, int giftId, int? amount);
        Task Raffle();
        int Random(int lengthOfList);
        Task Report(int UserId, int GiftId);

        Task<List<Purchase_Buyer>> SortByPrice();
          Task<List<Purchase_Buyer>> SortByNumBuyer();
        Task Updatepurchase(Purchas purchase, int? amount);
        void Log(Dictionary<string, int> message, string _filePath);
        void Log(string message, string _filePath);
        Task SumTotal();
         Task<List<Purchas>> GetPurchaseByUser(int UserId);
         Task<List<Purchas>> GetAllPurchase();

         Task<List<User>> PurchaseDetails(int GiftId);

        Task<List<WinnerDetalis>> GetWinnerDetalis();
    }
}

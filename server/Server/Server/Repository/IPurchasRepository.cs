using Server.Models;

namespace Server.Repository
{
    public interface IPurchasRepository
    {

        
         Task<List<Purchas>> GetAllPurchas();
        Task CreatePurchas(Purchas purchas);
        Task<List<Purchase_Buyer>> GetNumBuyers();
        Task UpdatePurchas(Purchas purchase);
         Task<List<User>> PurchaseDetails(int GiftId);
          Task<List<WinnerDetalis>> GetWinnerDetalis();
    }
}

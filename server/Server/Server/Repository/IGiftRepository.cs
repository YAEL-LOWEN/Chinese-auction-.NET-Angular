using Server.Models;

namespace Server.Repository
{
    public interface IGiftRepository
    {
         Task<List<Category>> GetAllCategory();
        Task DeleteGift(Gift gift);

        Task<string> UpdateGift(FullGift gift);
        Task<List<Gift>> GetAllGift();
        Task<List<FullGift>> GetAllGiftWithName();
        Task<List<FullGift> >SortGift(string typeSort);
        Task<string> CreateGift(FullGift gift);
        Task UpdateGiftWithWinner(int giftId, int winnerId);
    }
       
}

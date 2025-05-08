using Server.Models;

namespace Server.Services
{
    public interface IGiftService
    {
        Task<List<Gift>> GetAllGift();
        Task<bool> DeleteGift(int id);



        Task<string> UpdateGift(FullGift gift);


        Task<List<FullGift>> GetAllGiftWithName();
        Task<List<FullGift>> GetByName(string Name);
        Task<FullGift> GetById(int Id);
        Task<string> CreateGift(FullGift gift);
        Task<List<FullGift>> GetByDonorName(string DonorName);
        Task<List<FullGift>> SortGift(string typeSort);

        Task<List<Category>> GetAllCategory();
        Task<List<FullGift>> GetByNumBuyer(int NumBuyer);
    }

}

using Server.Models;

namespace Server.Services
{
    public interface IDonorService
    {
        Task<List<Donor>> GetAllDonor();
        Task<bool> DeleteDonor(int id);

        Task<string> CreateDonor(Donor donor);
        Task<string> UpdateDonor(Donor donor);
        Task<List<Gift>> GetGiftDonor(int id);

        Task< List<Donor>> GetDonorByName(string Name);
        Task<Donor> GetDonorByEmail(string Email);

        Task<Donor> GetDonorByGift(string giftName);
         Task<List<Gift>> GetMyGift(int id);
        Task<Donor> GetById(int Id);


        }
}

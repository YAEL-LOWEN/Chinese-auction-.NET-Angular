using Microsoft.EntityFrameworkCore;
using Server.Models;

namespace Server.Repository
{
    public interface IDonorRepository
    {


        Task<List<Donor>> GetAllDonor();

        Task DeleteDonor(Donor donor);
       Task CreateDonor(Donor donor);

         Task UpdateDonor(Donor donor);
        Task<List<Gift>> GetMyGift(int id);
    
    }
}

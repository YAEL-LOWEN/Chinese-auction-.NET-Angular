using Microsoft.EntityFrameworkCore;
using Server.Models;
using System.Text.Json.Serialization;
using System.Text.Json;

namespace Server.Repository
{
    public class DonorRepository:IDonorRepository
    {
        private readonly DBContext _DbContext;
        private readonly ILogger<DonorRepository> _logger;

        public DonorRepository(DBContext DbContext, ILogger<DonorRepository> logger)
        {
            _DbContext = DbContext;
            _logger = logger;
        }
        public async Task<List<Donor>> GetAllDonor()
        {
            try
            {
                
                return await _DbContext.Donors.ToListAsync();
            }
            catch (Exception ex)
            {
                
                _logger.LogError(ex, "Error occurred while getting all donors");

                
                throw new Exception("An error occurred while retrieving the donors. Details: " + ex.Message);
            }
        }

        public async Task DeleteDonor(Donor donor)
        {
            try
            {
                _DbContext.Donors.Remove(donor);
                await _DbContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
               
                _logger.LogError(ex, "Error occurred while deleting a donor");

                throw new Exception("An error occurred while deleting the donor. Details: " + ex.Message);
            }
        }

        public async Task CreateDonor(Donor donor)
        {
            try
            {
                _DbContext.Donors.Add(donor);
                await _DbContext.SaveChangesAsync(); 
            }
            catch (Exception ex)
            {
                // לוג של השגיאה
                _logger.LogError(ex, "Error occurred while creating a donor");

                throw new Exception("An error occurred while creating the donor. Details: " + ex.Message);
            }
        }



        public async Task UpdateDonor(Donor donor)
        {
            try
            {
                _DbContext.Donors.Update(donor);
                await _DbContext.SaveChangesAsync(); 
            }
            catch (Exception ex)
            {
               
                _logger.LogError(ex, "Error occurred while updating a donor");

                throw new Exception("An error occurred while updating the donor. Details: " + ex.Message);
            }
        }

        public async Task<List<Gift>> GetMyGift(int donorId)
        {
            try
            {
                var donor = await _DbContext.Donors
                    .Include(d => d.MyGift) // טוען את המתנות של התורם
                    .FirstOrDefaultAsync(d => d.Id == donorId); // מחפש את התורם לפי מזהה

                // מחזיר את המתנות או רשימה ריקה אם התורם לא נמצא
                return donor?.MyGift.ToList() ?? new List<Gift>();
            }
            catch (Exception ex)
            {
                
                _logger.LogError(ex, "Error occurred while getting gifts for donor with ID: " + donorId);

                throw new Exception("An error occurred while retrieving gifts for the donor. Details: " + ex.Message);
            }
        }


    }
}

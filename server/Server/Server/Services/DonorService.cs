using Server.Models;
using Server.Repository;
using System.Collections.Generic;

namespace Server.Services
{
    public class DonorService : IDonorService
    {

        
            private readonly IDonorRepository _donorRepository;
            private readonly IGiftRepository _giftRepository;
            private readonly ILogger<DonorService> _logger;

            public DonorService(IDonorRepository donorRepository, IGiftRepository giftRepository, ILogger<DonorService> logger)
            {
                _giftRepository = giftRepository;
                _donorRepository = donorRepository;
                _logger = logger;
            }

            public async Task<List<Donor>> GetAllDonor()
            {
                try
                {
                    return await _donorRepository.GetAllDonor();
                }
                catch (Exception ex)
                {
                    
                    _logger.LogError(ex, "Error occurred while retrieving all donors.");
                    throw new Exception("An error occurred while retrieving all donors. Details: " + ex.Message);
                }
            }

            public async Task<Donor> GetById(int Id)
            {
                try
                {
                    var ListDonors = await _donorRepository.GetAllDonor();
                    Donor donor = ListDonors.FirstOrDefault(x => x.Id == Id);
                    return donor;
                }
                catch (Exception ex)
                {
                   
                    _logger.LogError(ex, "Error occurred while getting donor by ID: " + Id);
                    throw new Exception("An error occurred while getting donor by ID. Details: " + ex.Message);
                }
            }

            public async Task<bool> DeleteDonor(int id)
            {
                try
                {
                    var allDonor = await GetAllDonor();
                    var currDonor = allDonor.FirstOrDefault(x => x.Id == id);
                    if (currDonor != null)
                    {
                        await _donorRepository.DeleteDonor(currDonor);
                        return true;
                    }
                    return false;
                }
                catch (Exception ex)
                {
                    
                    _logger.LogError(ex, "Error occurred while deleting donor with ID: " + id);
                    throw new Exception("An error occurred while deleting the donor. Details: " + ex.Message);
                }
            }

            public async Task<string> CreateDonor(Donor donor)
            {
                try
                {
                    await _donorRepository.CreateDonor(donor);
                    return "The donor created successfully.";
                }
                catch (Exception ex)
                {
                   
                    _logger.LogError(ex, "Error occurred while creating donor.");
                    throw new Exception("An error occurred while creating the donor. Details: " + ex.Message);
                }
            }

            public async Task<string> UpdateDonor(Donor donor)
            {
                try
                {
                    await _donorRepository.UpdateDonor(donor);
                    return "The donor updated successfully.";
                }
                catch (Exception ex)
                {
                    
                    _logger.LogError(ex, "Error occurred while updating donor.");
                    throw new Exception("An error occurred while updating the donor. Details: " + ex.Message);
                }
            }

            public async Task<List<Gift>> GetGiftDonor(int id)
            {
                try
                {
                    var allGift = await _giftRepository.GetAllGift();
                    List<Gift> donorGift = allGift.Where(x => x.DonorId == id).ToList();
                    return donorGift;
                }
                catch (Exception ex)
                {
                    
                    _logger.LogError(ex, "Error occurred while retrieving gifts for donor ID: " + id);
                    throw new Exception("An error occurred while retrieving gifts for donor. Details: " + ex.Message);
                }
            }

            public async Task<List<Donor>> GetDonorByName(string Name)
            {
                try
                {
                    List<Donor> ListDonors = await _donorRepository.GetAllDonor();
                    List<Donor> Donors = ListDonors.FindAll(x => x.FullName == Name);
                    return Donors;
                }
                catch (Exception ex)
                {
                   
                    _logger.LogError(ex, "Error occurred while retrieving donors by name: " + Name);
                    throw new Exception("An error occurred while retrieving donors by name. Details: " + ex.Message);
                }
            }

            public async Task<Donor> GetDonorByEmail(string Email)
            {
                try
                {
                    List<Donor> ListDonors = await _donorRepository.GetAllDonor();
                    Donor Donor = ListDonors.Find(x => x.Email == Email);
                    return Donor;
                }
                catch (Exception ex)
                {
                   
                    _logger.LogError(ex, "Error occurred while retrieving donor by email: " + Email);
                    throw new Exception("An error occurred while retrieving donor by email. Details: " + ex.Message);
                }
            }

            public async Task<Donor> GetDonorByGift(string giftName)
            {
                try
                {
                    List<Gift> ListGifts = await _giftRepository.GetAllGift();
                    Gift Gift = ListGifts.Find(x => x.Name == giftName);
                    if (Gift == null)
                        return null;
                    List<Donor> ListDonors = await _donorRepository.GetAllDonor();
                    Donor Donor = ListDonors.Find(x => x.Id == Gift.DonorId);
                    return Donor;
                }
                catch (Exception ex)
                {
                    
                    _logger.LogError(ex, "Error occurred while retrieving donor by gift name: " + giftName);
                    throw new Exception("An error occurred while retrieving donor by gift. Details: " + ex.Message);
                }
            }

            public async Task<List<Gift>> GetMyGift(int id)
            {
                try
                {
                    return await _donorRepository.GetMyGift(id);
                }
                catch (Exception ex)
                {
                    
                    _logger.LogError(ex, "Error occurred while retrieving gifts for donor with ID: " + id);
                    throw new Exception("An error occurred while retrieving gifts for the donor. Details: " + ex.Message);
                }
            }
        }





    }


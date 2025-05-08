using Server.Models;
using Server.Repository;

namespace Server.Services
{
    public class GiftService : IGiftService
    {

        private readonly IGiftRepository _giftRepository;
        private readonly IPurchasService _purchasService;
        private readonly ILogger<GiftService> _logger;
        public GiftService(IGiftRepository giftRepository, IPurchasService purchasService, ILogger<GiftService> logger)
        {

            _giftRepository = giftRepository;
            _purchasService = purchasService;
            _logger = logger;
        }
        public async Task<List<Gift>> GetAllGift()
        {
            try
            {
                return await _giftRepository.GetAllGift();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while retrieving all gifts.");
                throw new Exception("Error while retrieving all gifts.", ex);
            }
        }

        public async Task<List<FullGift>> GetAllGiftWithName()
        {
            try
            {
                return await _giftRepository.GetAllGiftWithName();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while retrieving all gifts with names.");
                throw new Exception("Error while retrieving all gifts with name.", ex);
            }
        }
        public async Task<bool> DeleteGift(int id)
        {
            try
            {
                var allGift = await GetAllGift();
                var currGift = allGift.FirstOrDefault(x => x.Id == id);
                if (currGift != null)
                {
                    await _giftRepository.DeleteGift(currGift);
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error occurred while deleting gift with ID: {id}.");
                throw new Exception($"Error while deleting gift with id {id}.", ex);
            }
        }
        public async Task<string> CreateGift(FullGift gift)
        {

            try
            {
                var status = await _giftRepository.CreateGift(gift);
                return status;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while creating gift.");
                throw new Exception("Error while creating gift.", ex);
            }

        }
       public async Task<FullGift> GetById(int Id)
        {
            try
            {
                var ListGifts = await _giftRepository.GetAllGiftWithName();
                FullGift gift = ListGifts.FirstOrDefault(x => x.Id == Id);
                if (gift == null)
                {
                    _logger.LogWarning($"Gift with ID: {Id} not found.");
                }
                return gift;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error occurred while retrieving gift with ID: {Id}.");
                throw new Exception($"Error while retrieving gift with id {Id}.", ex);
            }
        }
        public async Task<List<FullGift>> GetByName(string Name)
        {
            try
            {
                var ListGifts = await _giftRepository.GetAllGiftWithName();
                var gifts = ListGifts.FindAll(x => x.Name == Name);
                if (gifts.Count == 0)
                {
                    _logger.LogWarning($"No gifts found with the name: {Name}");
                }
                return gifts;
            }
            catch (Exception ex)
            {

                _logger.LogError(ex, $"Error occurred while retrieving gifts by name: {Name}");
                throw new Exception($"Error while retrieving gifts by name {Name}.", ex);
            }
        }
        public async Task<List<FullGift>> GetByDonorName(string DonorName)
        {
            try
            {
                var ListGifts = await _giftRepository.GetAllGiftWithName();
                var gifts = ListGifts.FindAll(x => x.DonorName == DonorName);
                return gifts;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error occurred while retrieving gifts by donor name: {DonorName}");
                throw new Exception($"Error while retrieving gifts by donor name {DonorName}.", ex);
            }
        }
        public async Task<List<FullGift>> GetByNumBuyer(int NumBuyer)
        {
            try
            {
                var listNumBuyers =await  _purchasService.GetNumBuyers(); 
                var currentGift = listNumBuyers.Where(x => x.numBuyer == NumBuyer).ToList();
                List<FullGift> listGift = new List<FullGift>();
                foreach (var item in currentGift)
                {
                    listGift.Add(item.gift);
                }
                return listGift;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error occurred while retrieving gifts by number of buyers: {NumBuyer}");
                throw new Exception($"Error while retrieving gifts by number of buyers {NumBuyer}.", ex);
            }
        }

        public async Task<string> UpdateGift(FullGift gift)
        {
            try
            {
                var status = await _giftRepository.UpdateGift(gift);
                return status;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating gift.");
                throw new Exception("Error while updating gift.", ex);
            }
        }

        public async Task<List<FullGift>> SortGift(string typeSort)
        {
            try
            {
                return await _giftRepository.SortGift(typeSort);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error occurred while sorting gifts by: {typeSort}");
                throw new Exception($"Error while sorting gifts by {typeSort}.", ex);

            }
        }

        public async Task<List<Category>> GetAllCategory()
        {
            try
            {
                return await _giftRepository.GetAllCategory();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while retrieving all categories.");
                throw new Exception("Error while retrieving all categories.", ex);
            }
        }
    }
}

    
using EcomExpress.Data;
using EcomExpress.Model.Stores;
using EcomExpress.Services;

namespace EcomExpress.Repository
{
    public class StoreService : IStore
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<StoreService> _logger;

        public StoreService(ApplicationDbContext context, ILogger<StoreService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public IEnumerable<Store> GetStores()
        {
            try
            {
                var stores = _context.Stores.ToList();
                if (!stores.Any())
                {
                    _logger.LogWarning("No stores found.");
                }
                return stores;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Database Error in GetStores: {ex.Message}");
                return new List<Store>();
            }
        }

        public Store GetStoreById(int id)
        {
            return _context.Stores.Find(id);
        }

        //public bool AddStore(Store store)
        //{
        //    try
        //    {
        //        store.CreatedAt = DateTime.Now;
        //        _context.Stores.Add(store);
        //        _context.SaveChanges();
        //        return true;
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError($"Database Error in AddStore: {ex.Message}");
        //        return false;
        //    }
        //}
        public bool AddStore(Store store)
        {
            try
            {
                if (store.StoreId == 0) // Create new store
                {
                    store.CreatedAt = DateTime.Now;
                    _context.Stores.Add(store);
                }
                else // Update existing store
                {
                    var existingStore = _context.Stores.Find(store.StoreId);
                    if (existingStore == null)
                    {
                        _logger.LogError($"Store with ID {store.StoreId} not found for update.");
                        return false;
                    }

                    // Update properties of existing store
                    _context.Entry(existingStore).CurrentValues.SetValues(store);
                    existingStore.UpdatedAt = DateTime.Now; // Assuming you have this field
                }

                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Database Error in AddStore: {ex.Message}");
                return false;
            }
        }
        public bool UpdateStore(Store store)
        {
            try
            {
                var existingStore = _context.Stores.Find(store.StoreId);
                if (existingStore == null)
                    return false;

                store.UpdatedAt = DateTime.Now;
                _context.Entry(existingStore).CurrentValues.SetValues(store);
                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Database Error in UpdateStore: {ex.Message}");
                return false;
            }
        }

        public bool DeleteStore(int storeId)
        {
            try
            {
                var store = _context.Stores.Find(storeId);
                if (store == null)
                    return false;

                _context.Stores.Remove(store);
                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Database Error in DeleteStore: {ex.Message}");
                return false;
            }
        }
    }
}

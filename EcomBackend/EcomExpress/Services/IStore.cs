using EcomExpress.Model.Stores;

namespace EcomExpress.Services
{
    public interface IStore
    {
        IEnumerable<Store> GetStores();
        Store GetStoreById(int id);
        bool AddStore(Store store);
        bool UpdateStore(Store store);
        bool DeleteStore(int id);
    }
}

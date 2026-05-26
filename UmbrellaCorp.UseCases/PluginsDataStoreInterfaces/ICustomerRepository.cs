using UmbrellaCorp.Core.Business.Models;

namespace UmbrellaCorp.UseCases.PluginsDataStoreInterfaces
{
    public interface ICustomerRepository
    {
        IEnumerable<Customer> GetCustomers();
    }
}

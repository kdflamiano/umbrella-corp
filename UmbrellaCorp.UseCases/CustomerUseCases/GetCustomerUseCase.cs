using UmbrellaCorp.Core.Business.Models;
using UmbrellaCorp.UseCases.PluginsDataStoreInterfaces;
using UmbrellaCorp.UseCases.UseCaseInterfaces;

namespace UmbrellaCorp.UseCases.CustomerUseCases
{
    public class GetCustomerUseCase : IGetCustomerUseCase
    {
        public readonly ICustomerRepository getCustomerRepository;

        public GetCustomerUseCase(ICustomerRepository getCustomerRepository)
        {
            this.getCustomerRepository = getCustomerRepository;
        }

        public IEnumerable<Customer> GetCustomers()
        {
            return this.getCustomerRepository.GetCustomers();
        }
    }
}

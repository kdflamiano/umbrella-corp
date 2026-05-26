using UmbrellaCorp.Core.Business.Models;

namespace UmbrellaCorp.UseCases.UseCaseInterfaces
{
    public interface IGetCustomerUseCase
    {
        IEnumerable<Customer> GetCustomers();
    }
}

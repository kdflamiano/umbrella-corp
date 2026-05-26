using Dapper;
using UmbrellaCorp.Core.Business.Models;
using UmbrellaCorp.UseCases.PluginsDataStoreInterfaces;

namespace UmbrellaCorp.Plugins.DataStore.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly SqlConnectionRepository sqlConnectionRepository;
        public CustomerRepository(SqlConnectionRepository sqlConnectionRepository)
        {
            this.sqlConnectionRepository = sqlConnectionRepository;
        }

        public IEnumerable<Customer> GetCustomers()
        {
            using var connection = sqlConnectionRepository.Create();

            var result = connection.Query<Customer>("usp_GetAllCustomers");

            return result;
        }
        public void CreateCustomer(Customer customer)
        {
            using var connection = sqlConnectionRepository.Create();

            connection.ExecuteAsync("usp_InsertCustomer", new
            {
                FirstName = customer.FirstName,
                MiddleName = customer.MiddleName,
                LastName = customer.LastName,
                Email = customer.Email,
                DateOfBirth = customer.DateOfBirth
            },
            commandType: System.Data.CommandType.StoredProcedure);
        }
    }
}

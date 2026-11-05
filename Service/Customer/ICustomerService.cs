using System;
using System.Collections.Generic;
using System.Text;

namespace Service.Customer
{
    public interface ICustomerService
    {
        public CustomerDTO CreateCustomer(CustomerDTO customer);
        public CustomerDTO UpdateCustomer(CustomerDTO customer);
        public bool DeleteCustomer(int id);
        public List<CustomerDTO> GetAll();
        public CustomerDTO GetCustomerById(int id);
    }
}

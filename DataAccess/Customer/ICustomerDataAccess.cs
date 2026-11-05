using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccess.Customer
{
    public interface ICustomerDataAccess
    {
        public CustomerEntity InsertInto(CustomerEntity entity);
        public List<CustomerEntity> Select();
        public CustomerEntity Select(int id);
        public void Modify(CustomerEntity entity);
        public bool Delete(int id);
    }
}

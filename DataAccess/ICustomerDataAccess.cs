using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccess
{
    public interface ICustomerDataAccess
    {
        public CustomerEntity InsertInto(CustomerEntity entity);
        public List<CustomerEntity> Select();
        public CustomerEntity Select(int id);
        public bool Delete(int id);
        public void Modify(CustomerEntity entity);
    }
}

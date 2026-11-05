using DataAccess.Customer;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccess
{
    public class InMemoryCustomerDataAccess : ICustomerDataAccess
    {
        private static int id = 1;
     
        private List<CustomerEntity> entities;

        public InMemoryCustomerDataAccess()
        {
            entities = new List<CustomerEntity>();
        }

        public CustomerEntity InsertInto(CustomerEntity entity)
        {
            entity.Id = id++;
            this.entities.Add(entity);
            return entity;
        }

        public List<CustomerEntity> Select()
        {
            return this.entities;
        }

        public CustomerEntity Select(int id)
        {
            return this.entities.Where(entity => entity.Id == id).First();
        }

        public bool Delete(int id) 
        {
            CustomerEntity entity = this.Select(id);
            if (entity != null)
            {
                this.entities.Remove(entity);
                return true;
            }
            return false;
        }

        public void Modify(CustomerEntity entity)
        {
            CustomerEntity entityToModify = this.Select(entity.Id);
            if (entityToModify != null)
            {
                entityToModify.LastName = entity.LastName;
                entityToModify.FirstName = entity.FirstName;
                entityToModify.Email = entity.Email;
                entityToModify.birthday = entity.birthday;
            }
        }
    }
}

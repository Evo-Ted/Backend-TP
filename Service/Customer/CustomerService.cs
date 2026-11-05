using System;
using System.Collections.Generic;
using System.Text;
using DataAccess.Customer;

namespace Service.Customer
{
    public class CustomerService : ICustomerService
    {
        ICustomerDataAccess dataAccess;

        public CustomerService(ICustomerDataAccess dataAccess)
        {
            this.dataAccess = dataAccess;
        }

        private CustomerEntity ToEntity(CustomerDTO customerDTO)
        {
            return new CustomerEntity()
            {
                Id = customerDTO.Id,
                LastName = customerDTO.LastName,
                FirstName = customerDTO.FirstName,
                Email = customerDTO.Email,
                birthday = customerDTO.birthday
            };
        }

        private CustomerDTO ToDTO(CustomerEntity customerEntity)
        {
            return new CustomerDTO()
            {
                Id = customerEntity.Id,
                LastName = customerEntity.LastName,
                FirstName = customerEntity.FirstName,
                Email = customerEntity.Email,
                birthday = customerEntity.birthday
            };
        }

        List<CustomerDTO> ICustomerService.GetAll()
        {
            List<CustomerEntity> entities = this.dataAccess.Select();

            List<CustomerDTO> customersList = entities.Select(entity => new CustomerDTO()
            {
                Id = entity.Id,
                LastName = entity.LastName,
                FirstName = entity.FirstName,
                Email = entity.Email,
                birthday = entity.birthday
            }
            ).ToList();
            return customersList;
        }

        CustomerDTO ICustomerService.GetCustomerById(int id)
        {
            CustomerEntity entity = this.dataAccess.Select(id);
            CustomerDTO dto = this.ToDTO(entity);
            return dto;
        }

        CustomerDTO ICustomerService.CreateCustomer(CustomerDTO customer)
        {
            CustomerEntity entity = this.ToEntity(customer);
            entity = this.dataAccess.InsertInto(entity);
            CustomerDTO dto = this.ToDTO(entity);

            return dto;
        }

        CustomerDTO ICustomerService.UpdateCustomer(CustomerDTO customer)
        {
            CustomerEntity entity = this.ToEntity(customer);
            this.dataAccess.Modify(entity);
            return this.ToDTO(entity);
        }

        bool ICustomerService.DeleteCustomer(int id)
        {
            return this.dataAccess.Delete(id);
        }

    }
}

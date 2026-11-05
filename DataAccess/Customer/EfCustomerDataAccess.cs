using Microsoft.EntityFrameworkCore;

namespace DataAccess.Customer;

public class EfCustomerDataAccess : ICustomerDataAccess
{
    private readonly AppDbContext _context;

    public EfCustomerDataAccess(AppDbContext context)
    {
        _context = context;
    }

    public CustomerEntity InsertInto(CustomerEntity entity)
    {
        _context.Customers.Add(entity);
        _context.SaveChanges();

        return entity;
    }

    public List<CustomerEntity> Select()
    {
        return _context.Customers.ToList();
    }

    public CustomerEntity Select(int id)
    {
        return _context.Customers
            .FirstOrDefault(customer => customer.Id == id)!;
    }

    public void Modify(CustomerEntity entity)
    {
        var customer = _context.Customers
            .FirstOrDefault(customer => customer.Id == entity.Id);

        if (customer is null)
        {
            return;
        }

        customer.LastName = entity.LastName;
        customer.FirstName = entity.FirstName;
        customer.Email = entity.Email;
        customer.birthday = entity.birthday;

        _context.SaveChanges();
    }

    public bool Delete(int id)
    {
        var customer = _context.Customers
            .FirstOrDefault(customer => customer.Id == id);

        if (customer is null)
        {
            return false;
        }

        _context.Customers.Remove(customer);
        _context.SaveChanges();

        return true;
    }
}
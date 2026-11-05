using System;
using System.Collections.Generic;
using System.Text;

namespace Service.Customer
{
    public class CustomerDTO
    {
        public int Id { get; set; }
        public required string LastName { get; set; }
        public required string FirstName { get; set; }
        public required string Email { get; set; }
        public required DateOnly birthday { get; set; }
    }
}

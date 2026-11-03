using Microsoft.AspNetCore.Mvc;
using Service;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Bank.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private ICustomerService _customerService;

        public CustomerController(ICustomerService customerService)
        {
            this._customerService = customerService;
        }

        // GET: api/<CustomerController>
        [HttpGet]
        public ActionResult<IEnumerable<CustomerDTO>> Get()
        {
            var customer = this._customerService.GetAll();

            return Ok(new { message = "Success" });
        }

        // GET api/<CustomerController>/5
        [HttpGet("{id}")]
        public ActionResult<CustomerDTO> Get(int id)
        {
            var customer = this._customerService.GetCustomerById(id);

            if (customer == null)
            {
                return NotFound();
            }

            return Ok(new { message = "Success"});
        }

        // POST api/<CustomerController>
        [HttpPost]
        public ActionResult<CustomerDTO> Post([FromBody] CustomerDTO customer)
        {
            var createdCustomer = this._customerService.CreateCustomer(customer);

            if (createdCustomer == null)
            {
                return BadRequest();
            }
            return Created("api/customers/" + createdCustomer.Id, createdCustomer);
        }

        // PUT api/<CustomerController>/5
        [HttpPut("{id}")]
        public ActionResult<CustomerDTO> Put(int id, [FromBody] CustomerDTO customer)
        {
            var updatedCustomer = this._customerService.UpdateCustomer(customer);

            if (updatedCustomer == null)
            {
                return NotFound();
            }

            return Ok(updatedCustomer);
        }

        // DELETE api/<CustomerController>/5
        [HttpDelete("{id}")]
        public ActionResult<bool> Delete(int id)
        {
            var deletedCustomer = this._customerService.DeleteCustomer(id);

            if (deletedCustomer != true)
            {
                return NotFound();
            }

            return Ok(deletedCustomer);
        }
    }
}

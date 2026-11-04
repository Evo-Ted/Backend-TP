using Microsoft.AspNetCore.Mvc;
using Service;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Bank.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private IAccountService _accountService;

        public AccountController(IAccountService accountService)
        {
            this._accountService = accountService;
        }

        // GET: api/<AccountController>
        [HttpGet]
        public ActionResult<IEnumerable<AccountDTO>> Get()
        {
            var accounts = this._accountService.GetAll();

            return Ok(accounts);
        }

        // GET api/<AccountController>/5
        [HttpGet("{id}")]
        public ActionResult<AccountDTO> Get(int id)
        {
            var account = this._accountService.GetById(id);
            if (account is null)
            {
                return NotFound();
            }

            return Ok(account);
        }

        // GET api/<AccountController>/customer/5
        [HttpGet("customer/{customerId}")]
        public ActionResult<IEnumerable<AccountDTO>> GetByCustomerId(int customerId)
        {
            var accounts = this._accountService.GetByCustomerId(customerId);
            return Ok(accounts);
        }

        // POST api/<AccountController>
        [HttpPost]
        public ActionResult<AccountDTO> Post([FromBody] AccountDTO account)
        {
            var createdAccount = this._accountService.CreateAccount(account);
            
            if (createdAccount is null)
            {
                return BadRequest();
            }

            return Created("api/accounts/" + createdAccount.Id, createdAccount);
        }

        // PUT api/<AccountController>/5
        [HttpPut("{id}")]
        public ActionResult<AccountDTO> Put(int id, [FromBody] AccountDTO account)
        {
            var updatedAccount = this._accountService.UpdateAccount(account);

            if (updatedAccount is null)
            {
                return NotFound();
            }

            return Ok(updatedAccount);
        }

        // DELETE api/<AccountController>/5
        [HttpDelete("{id}")]
        public ActionResult<bool> Delete(int id)
        {
            var deletedAccount = this._accountService.DeleteAccount(id);

            if (deletedAccount != true)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}

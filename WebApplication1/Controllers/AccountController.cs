using Microsoft.AspNetCore.Mvc;
using Service.Account;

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
        public ActionResult<bool> Delete([FromBody] AccountDTO account)
        {
            var deletedAccount = this._accountService.DeleteAccount(account);

            if (deletedAccount != true)
            {
                return NotFound();
            }

            return NoContent();
        }

        // PUT api/<AccountController>/5/deposit
        [HttpPut("{id}/deposit")]
        public ActionResult<AccountDTO> Depot(int id, [FromBody] decimal amount)
        {
            var depotArgent = this._accountService.Depot(id, amount);

            if (depotArgent is null)
            {
                return NotFound();
            }

            return Ok(depotArgent);
        }

        // PUT api/<AccountController>/5/withdraw
        [HttpPut("{id}/withdraw")]
        public ActionResult<AccountDTO> Withdraw(int id, [FromBody] decimal amount)
        {
            var withdrawArgent = this._accountService.Withdraw(id, amount);

            if (withdrawArgent is null)
            {
                return NotFound();
            }

            return Ok(withdrawArgent);
        }

        [HttpPut("{id}/transfer")]
        public ActionResult<IEnumerable<AccountDTO>> Transfer(int id, [FromBody] TransferRequest request)
        {
            var transferArgent = this._accountService.Transfer(id, request);

            if (transferArgent is null)
            {
                return NotFound();
            }

            return Ok(transferArgent);
        }
    }
}

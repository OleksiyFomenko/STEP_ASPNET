using ClientManagementAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClientManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class TestController : ControllerBase

    {
        private readonly ITransientService _transient1;
        private readonly ITransientService _transient2;

        private readonly IScopedService _scoped1;
        private readonly IScopedService _scoped2;

        private readonly ISingletonService _singleton1;
        private readonly ISingletonService _singleton2;

        public TestController(
            ITransientService transient1,
            ITransientService transient2,
            IScopedService scoped1,
            IScopedService scoped2,
            ISingletonService singleton1,
            ISingletonService singleton2)
        {
            _transient1 = transient1;
            _transient2 = transient2;

            _scoped1 = scoped1;
            _scoped2 = scoped2;

            _singleton1 = singleton1;
            _singleton2 = singleton2;
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new
            {
                Transient = new
                {
                    First = _transient1.GetId(),
                    Second = _transient2.GetId()
                },

                Scoped = new
                {
                    First = _scoped1.GetId(),
                    Second = _scoped2.GetId()
                },

                Singleton = new
                {
                    First = _singleton1.GetId(),
                    Second = _singleton2.GetId()
                }
            });
        }


        [Authorize]
        [HttpGet("profile")]
        public IActionResult GetProfile()
        {
            return Ok("Ви успішно авторизовані");
        }

    }
}


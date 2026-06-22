using Microsoft.AspNetCore.Mvc;
using System;

namespace PharmacyApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SalesController : ControllerBase
    {
        [HttpGet]
        public ActionResult Get()
        {
            throw new NotImplementedException();
        }

        [HttpPost]
        public ActionResult Post()
        {
            throw new NotImplementedException();
        }
    }
}
using Microsoft.AspNetCore.Mvc;
using TEC_WMSAPI.Services;
using static TEC_WMSAPI.Model.GatePassResponse;

namespace TEC_WMSAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GatePassControllers : ControllerBase
    {
        private readonly IGatePassService _gatePassService;

        public GatePassControllers(IGatePassService gatePassService)
        {
            _gatePassService = gatePassService;
        }

        [HttpGet]
        [Route("GetGatePassDetails")]
        public async Task<ActionResult<GateDetail>> GetGatePassDetails()
        {
            var response = await _gatePassService.GetGatePassDetails();
            return Ok(response);
        }

        [HttpGet]
        [Route("GetPODetails")]
        public async Task<ActionResult<GATEHEADER>> GetPODetails(string gatePassNo)
        {
            var response = await _gatePassService.GetPODetails(gatePassNo);
            return Ok(response);
        }
        //[HttpGet]
        //[Route("GetAction")]
        //public async Task<ActionResult<List<GSTR2ADropDown>>> GetAction(string type)
        //{
        //    var response = await _gatePassService.GetAction(type);
        //    return Ok(response);
        //}
    }
}

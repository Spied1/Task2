using Microsoft.AspNetCore.Mvc;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CombinationController : ControllerBase
    {
        private static CombinationService _combinationService;

        public CombinationController(CombinationService combinationService)
        {
            _combinationService = combinationService;
        }

        public class CombinationRequest
        {
            public List<int> Items { get; set; } = new List<int>();
            public int Length { get; set; }
        }

        [HttpPost("generate")]
        public List<List<string>> Post([FromBody] CombinationRequest request)
        {
            return _combinationService.GetCombinations(request.Items, request.Length);
        }
    }
}


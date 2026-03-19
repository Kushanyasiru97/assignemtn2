using backend.Services;
using Microsoft.AspNetCore.Mvc;
using static backend.Models.Model;
using static backend.Services.LocationService;

namespace backend.Controllers
{
        [ApiController]
        [Route("api/[controller]")]
        public class PurchaseBillController : ControllerBase
        {
            private readonly IPurchaseBillService _billService;

            public PurchaseBillController(IPurchaseBillService billService)
            {
                _billService = billService;
            }

            /// <summary>
            /// Add a new item to the purchase bill.
            /// </summary>
            [HttpPost("add-item")]
            [ProducesResponseType(typeof(PurchaseBillItem), StatusCodes.Status201Created)]
            [ProducesResponseType(StatusCodes.Status400BadRequest)]
            public async Task<IActionResult> AddItem([FromBody] PurchaseBillItemRequest request)
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var item = await _billService.AddItemAsync(request);
                return CreatedAtAction(nameof(GetItems), new { id = item.Id }, item);
            }

          
            [HttpGet("items")]
            public async Task<IActionResult> GetItems()
            {
                var items = await _billService.GetAllItemsAsync();
                return Ok(items);
            }

            
            [HttpGet("summary")]
            public async Task<IActionResult> GetSummary()
            {
                var summary = await _billService.GetSummaryAsync();
                return Ok(summary);
            }

            /// <summary>
            /// Preview calculated values without saving (for live form calculations).
            /// </summary>
            [HttpPost("calculate")]
            public IActionResult Calculate([FromBody] PurchaseBillItemRequest request)
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var totalCost = _billService.CalculateTotalCost(request.StandardCost, request.Qty, request.Discount);
                var totalSelling = _billService.CalculateTotalSelling(request.StandardPrice, request.Qty);
                var margin = request.StandardCost > 0
                    ? ((request.StandardPrice - request.StandardCost) / request.StandardCost) * 100m
                    : 0m;

                return Ok(new
                {
                    TotalCost = Math.Round(totalCost, 2),
                    TotalSelling = Math.Round(totalSelling, 2),
                    Margin = Math.Round(margin, 2)
                });
            }
        }
    }

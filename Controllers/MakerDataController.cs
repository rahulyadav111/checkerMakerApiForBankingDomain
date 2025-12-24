using CheckerAndMakerApp_23_12_2025.Data;
using CheckerAndMakerApp_23_12_2025.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Http.Metadata;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CheckerAndMakerApp_23_12_2025.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MakerDataController : ControllerBase
    {
        private readonly AppDbContext _dbcontext;
        public MakerDataController(AppDbContext dbcontext)
        {
            _dbcontext = dbcontext;
        }
        [HttpPost("MakerData")]
        public async Task<IActionResult> Create(MakerDataModel makersData)
        {
            makersData.PayDate = DateTime.Now;
            makersData.PaymentStatus = "Pending";
            await _dbcontext.MakerDataModel.AddAsync(makersData);
            _dbcontext.SaveChanges();
            return Ok();
        }
        [HttpGet("GetAllMakerData")]
        public async Task<IActionResult> GetAllMakerData()
        {
            var data = await _dbcontext.MakerDataModel.ToListAsync();
            return Ok(data);
        }




    }
}

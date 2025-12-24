using CheckerAndMakerApp_23_12_2025.Data;
using CheckerAndMakerApp_23_12_2025.Migrations;
using CheckerAndMakerApp_23_12_2025.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace CheckerAndMakerApp_23_12_2025.Models
{
    [Route("api/[controller]")]
    [ApiController]
    public class CheckerDataController : ControllerBase
    {
                private readonly AppDbContext _dbcontext;
        public CheckerDataController(AppDbContext dbcontext)
        {
            _dbcontext = dbcontext;
        }

        [HttpPost("Approver")]
        public async Task<IActionResult> ApproverData(int id,CheckerDataModel checkerData)
        {
            var data = await _dbcontext.MakerDataModel.FindAsync(id);
            if (data == null)
            {
                return NotFound("Data not found");
            }
            data.PaymentStatus = "Approved";


            checkerData.paymentId = data.paymentId;
            checkerData.PayAmount = data.PayAmount;
            checkerData.PayType = data.PayType;
            checkerData.PayName = data.PayName;
            checkerData.AccountNumber = data.AccountNumber;
            checkerData.AccountType = data.AccountType;
            checkerData.PaymentBy = data.PaymentBy;
            checkerData.PaymentStatus = "Approved";
            
            checkerData.ApproverDate = DateTime.Now;



           await  _dbcontext.CheckerDataModels.AddAsync(checkerData);
            _dbcontext.SaveChanges();
            return Ok("Saved data");
        }



        [HttpPost("Cancelled")]
        public async Task<IActionResult> Cancelled(int id, CheckerDataModel checkerData)
        {
            var data = await _dbcontext.MakerDataModel.FindAsync(id);
            if (data == null)
            {
                return NotFound("Data not found");
            }
            data.PaymentStatus = "Cancelled";


            checkerData.paymentId = data.paymentId;
            checkerData.PayAmount = data.PayAmount;
            checkerData.PayType = data.PayType;
            checkerData.PayName = data.PayName;
            checkerData.AccountNumber = data.AccountNumber;
            checkerData.AccountType = data.AccountType;
            checkerData.PaymentBy = data.PaymentBy;
            checkerData.PaymentStatus = "Cancelled";
            checkerData.ApproverStatus = "Cancelled";

            checkerData.ApproverDate = DateTime.Now;



            await _dbcontext.CheckerDataModels.AddAsync(checkerData);
            _dbcontext.SaveChanges();
            return Ok("Data cancelled successfully..");
        }
        [HttpGet("GetAllCheckerData")]
        public async Task<IActionResult> GetAllData()
        {
            var data = await _dbcontext.CheckerDataModels.ToListAsync();
            return Ok(data);

        }

        [HttpGet("GetAllCheckerData/{id}")]
        public async Task<IActionResult> GetAllData(int id)
        {
            var data = await _dbcontext.CheckerDataModels.FindAsync(id);
            return Ok(data);

        }

    }
}

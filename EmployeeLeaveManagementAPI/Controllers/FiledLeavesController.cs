using EmpLeaveManagementAppService;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeLeaveManagementAPI.Controllers
{
    [Route("api/filedleaves")]
    [ApiController]
    public class FiledLeavesController : ControllerBase
    {
        private readonly AppService _appservice;

        public FiledLeavesController()
        {
            _appservice = new AppService();
        }

        [HttpGet]
        public ActionResult<IEnumerable<EmpLeaveManagementAppModel.FiledLeave>> GetAllFiledLeaves()
        {
            var leaves = _appservice.GetLeaves();
            return Ok(leaves);
        }

        [HttpPost]
        public IActionResult FileLeave([FromBody] Models.FiledLeaveViewModel filedleave)
        {
            if (filedleave == null)
            {
                return BadRequest("Leave data is required.");
            }

            var employee = _appservice.GetEmployee(filedleave.EmployeeID);

            if (employee == null)
            {
                return NotFound("Employee not found.");
            }

            if (!_appservice.isLeaveAvailable(filedleave.EmployeeID))
            {
                return BadRequest("Employee has no available leave credits.");
            }

            var leaveData = _appservice.GetEmployeeLeaveData(filedleave.EmployeeID);

            int availableDays = _appservice.checkDaysOfLeaveAvailable(
                filedleave.TypeOfLeave,
                leaveData
            );

            if (filedleave.DaysOfLeave > availableDays)
            {
                return BadRequest(
                    $"Insufficient leave credits. Available: {availableDays}"
                );
            }


            _appservice.RecordLeave(
                employee,
                filedleave.TypeOfLeave,
                filedleave.DaysOfLeave,
                filedleave.DateOfLeave
            );

            _appservice.CalculateAvailableLeaveDays(
                filedleave.EmployeeID,
                filedleave.TypeOfLeave,
                filedleave.DaysOfLeave
            );

            return Ok("Leave filed successfully.");
        }


    }
}

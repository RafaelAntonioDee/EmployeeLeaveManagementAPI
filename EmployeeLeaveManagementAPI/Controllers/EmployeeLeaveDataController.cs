using EmpLeaveManagementAppService;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeLeaveManagementAPI.Controllers
{
    [Route("api/employeeleavedata")]
    [ApiController]
    public class EmployeeLeaveData : ControllerBase
    {
        private readonly AppService _appservice;

        public EmployeeLeaveData()
        {
            _appservice = new AppService();
        }

        [HttpGet("{id:int}")]
        public ActionResult<EmpLeaveManagementAppModel.EmployeeLeaveData> GetEmployeeLeaveData(int id)
        {
            var employeeLeaveData = _appservice.GetEmployeeLeaveData(id);

            if (employeeLeaveData == null)
            {
                return NotFound();
            }
            return Ok(employeeLeaveData);
        }

    }
}

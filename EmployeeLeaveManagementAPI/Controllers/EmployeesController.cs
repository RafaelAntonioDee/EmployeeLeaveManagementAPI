using EmpLeaveManagementAppService;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeLeaveManagementAPI.Controllers
{
    [Route("api/employees")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly AppService _appservice;

        public EmployeesController()
        {
            _appservice = new AppService();
        }

        [HttpGet]
        public ActionResult<IEnumerable<EmpLeaveManagementAppModel.Employee>> GetAllEmployees()
        {
            var employees = _appservice.GetEmployees();
            return Ok(employees);
        }


        [HttpGet("{id:int}")]
        public ActionResult<EmpLeaveManagementAppModel.Employee> GetEmployeeByID(int id)
        {
            var employee = _appservice.GetEmployee(id);
            
            if (employee == null)
            {
                return NotFound();
            }
            return Ok(employee);
        }


        [HttpPost]
        public IActionResult CreateEmployee([FromBody] Models.EmployeeViewModel employee)
        {
            if (employee == null)
            {
                return BadRequest("Employee data is required.");
            }

            var id = _appservice.AddEmployee(employee.FirstName, employee.LastName, employee.Password, employee.Position);
            var newEmployee = _appservice.GetEmployee(id);

            if (newEmployee == null)
            {
                return Conflict("Employee could not be created.");
            }

            return CreatedAtAction(
                nameof(GetEmployeeByID),
                new { id = newEmployee.EmployeeID },
                newEmployee);
        }


        [HttpPatch("{id:int}")]
        public IActionResult UpdateEmployee(int id, [FromBody] Models.EmployeeEditModel employee)
        {
            if (employee == null)
            {
                return BadRequest("Employee data is required.");
            }

            var existingEmployee = _appservice.GetEmployee(id);

            if (existingEmployee == null)
            {
                return NotFound();
            }


            _appservice.UpdateEmployee(existingEmployee, employee.Password, employee.Position);

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public IActionResult DeleteEmployee(int id)
        {
            var employee = _appservice.GetEmployee(id);

            if (employee == null)
            {
                return NotFound();
            }

            _appservice.RemoveEmployee(id);

            return NoContent();
        }

    }
}

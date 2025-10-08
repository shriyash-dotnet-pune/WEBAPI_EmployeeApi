using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WEBAPI_EmployeeApi.Models;

namespace WEBAPI_EmployeeApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private static readonly List<Employee> Employees = new List<Employee>
        {
            new Employee { Id = 1, Name = "John Doe", Department = "HR", MobileNo = "9876543210", Email = "john@company.com" },
            new Employee { Id = 2, Name = "Jane Smith", Department = "IT", MobileNo = "9123456780", Email = "jane@company.com" }
        };

        [HttpGet]
        public ActionResult<IEnumerable<Employee>> GetAllEmployees()
        {
            return Ok(Employees);
        }

        // GET api/Employees/{id}
        [HttpGet("{id}")]
        public ActionResult<Employee> GetEmployeeById([FromRoute] int id)
        {
            var emp = Employees.FirstOrDefault(e => e.Id == id);
            if (emp == null) return NotFound();
            return Ok(emp);
        }

        // GET api/Employees/by-dept?department=IT
        [HttpGet("by-dept")]
        public ActionResult<IEnumerable<Employee>> GetEmployeesByDept([FromQuery] string department)
        {
            if (department == null) return NotFound();

            var list = Employees.Where(e => e.Department == department).ToList();

            return Ok(list);
        }

        // POST api/Employees
        [HttpPost]
        public ActionResult<Employee> AddEmployee([FromBody] Employee employee)
        {
            if (employee == null) return BadRequest();

            if (!ModelState.IsValid) return BadRequest(ModelState);
            if (Employees.Any(e => e.Id == employee.Id))
            {
                return Conflict($"Employee with id {employee.Id} already exists.");
            }

            Employees.Add(employee);
            return CreatedAtAction(nameof(GetEmployeeById), new { id = employee.Id }, employee);
        }

        // PUT api/Employees/{id}
        [HttpPut("{id}")]
        public ActionResult<Employee> UpdateEmployee([FromRoute] int id, [FromBody] Employee employee)
        {
            if (employee == null) return BadRequest();
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var existingEmp = Employees.FirstOrDefault(e => e.Id == id);
            if (existingEmp == null) return NotFound();

            existingEmp.Name = employee.Name;
            existingEmp.Department = employee.Department;
            existingEmp.MobileNo = employee.MobileNo;
            existingEmp.Email = employee.Email;

            return Ok(existingEmp);
        }

        // PATCH api/Employees/{id}/email
        [HttpPatch("{id}/email")]
        public ActionResult<Employee> UpdateEmployeeEmail([FromRoute] int id, [FromBody] string email) 
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var existingEmp = Employees.FirstOrDefault(e=>e.Id == id);
            if (existingEmp == null) return NotFound();

            existingEmp.Email = email;

            return Ok(existingEmp);
        }

        // DELETE api/Employees/{id}
        [HttpDelete("{id}")]
        public ActionResult DeleteEmployee([FromRoute] int id)
        {
            var existing = Employees.FirstOrDefault(e => e.Id == id);
            if (existing == null) return NotFound();

            Employees.Remove(existing);
            return NoContent();
        }
    }
}

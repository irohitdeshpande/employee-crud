using EmployeeAdminREST.Data;
using EmployeeAdminREST.Models;
using EmployeeAdminREST.Models.Enitites;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Data.Common;

namespace EmployeeAdminREST.Controllers
{
    // localhost:7003/api/employees
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;

        public EmployeesController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        [HttpGet]
        public IActionResult GetAllEmployees()
        {
            try
            {
                var allEmployees = dbContext.Employees.ToList();
                return Ok(allEmployees);
            } catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route("{id:int}")]
        public IActionResult GetEmployeeById(int id)
        {
            try
            {
                var employee = dbContext.Employees.Find(id);
                if (employee == null)
                {
                    return NotFound($"Employee with ID {id} not found.");
                }
                return Ok(employee);
            } catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost]
        public IActionResult AddEmployee([FromBody] AddEmployeeDto addEmployeeDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); 
            }

            try
            {
                var employeeEntity = new Employee
                {
                    EmpID = addEmployeeDto.EmpID,
                    FName = addEmployeeDto.FName,
                    MName = addEmployeeDto.MName,
                    LName = addEmployeeDto.LName,
                    Gender = addEmployeeDto.Gender,
                    Email = addEmployeeDto.Email,
                    DeptID = addEmployeeDto.DeptID,
                    City = addEmployeeDto.City,
                    CreatedAt = DateTime.Now,
                    CreatedBy = "Admin",
                    UpdatedAt = DateTime.Now,
                    UpdatedBy = "Admin",
                    IsActive = addEmployeeDto.IsActive
                };

                dbContext.Employees.Add(employeeEntity);
                dbContext.SaveChanges();

                return CreatedAtAction(nameof(GetAllEmployees), new { id = employeeEntity.EmpID }, employeeEntity);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Something went wrong.", Error = ex.Message });
            }
        }


        [HttpPut]
        [Route("{id:int}")]
        public IActionResult UpdateEmployee(int id, UpdateEmployeeDto updateEmployeeDto)
        {
            try
            {
                var employeeEntity = dbContext.Employees.Find(id);

                if (employeeEntity == null)
                {
                    return NotFound($"Employee with ID {id} not found.");
                }

                bool isChanged =
                    employeeEntity.FName != updateEmployeeDto.FName ||
                    employeeEntity.MName != updateEmployeeDto.MName ||
                    employeeEntity.LName != updateEmployeeDto.LName ||
                    employeeEntity.Gender != updateEmployeeDto.Gender ||
                    employeeEntity.Email != updateEmployeeDto.Email ||
                    employeeEntity.DeptID != updateEmployeeDto.DeptID ||
                    employeeEntity.City != updateEmployeeDto.City ||
                    employeeEntity.IsActive != updateEmployeeDto.IsActive;

                if (!isChanged)
                {
                    return Ok(new
                    {
                        Message = $"No changes detected for employee ID {id}.",
                        Updated = false
                    });
                }

                employeeEntity.FName = updateEmployeeDto.FName;
                employeeEntity.MName = updateEmployeeDto.MName;
                employeeEntity.LName = updateEmployeeDto.LName;
                employeeEntity.Gender = updateEmployeeDto.Gender;
                employeeEntity.Email = updateEmployeeDto.Email;
                employeeEntity.DeptID = updateEmployeeDto.DeptID;
                employeeEntity.City = updateEmployeeDto.City;
                employeeEntity.UpdatedAt = DateTime.Now;
                employeeEntity.UpdatedBy = "Admin";
                employeeEntity.IsActive = updateEmployeeDto.IsActive;

                dbContext.SaveChanges();

                return Ok(new
                {
                    Message = $"Employee ID {id} updated successfully.",
                    Updated = true,
                    Data = employeeEntity
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Failed to update employee ID {id}: {ex.Message}");

                return StatusCode(500, new
                {
                    Message = "An unexpected error occurred while updating the employee.",
                    Error = ex.Message
                });
            }
        }


        [HttpDelete]
        [Route("{id:int}")]
        public IActionResult DeleteEmployee(int id)
        {
            try
            {
                var employeeEntity = dbContext.Employees.Find(id);
                if (employeeEntity == null)
                {
                    return NotFound($"Employee with ID {id} not found.");
                }

                dbContext.Employees.Remove(employeeEntity);
                dbContext.SaveChanges();
                return Ok($"Employee Deleted Successfully!");
            }
            catch (DbException dbEx)
            {
                return StatusCode(500, $"Database error: {dbEx.Message}");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
        }
    }
}

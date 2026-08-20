using Domain.Entities;
using Repository.Repositories;
using Repository.Repositories.Interfaces;
using Service.DTOs.Employee;
using Service.Helpers.ExtentionMethods;
using Service.Services.Interfaces;
using SQLMiniProject.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SQLMiniProject.Controllers
{
    public class EmployeeController
    {
        private readonly IEmployeeService _service;
        private readonly IDepartmentService _departamentService;
        public EmployeeController(IEmployeeService service, IDepartmentService departamentService)
        {
            _service = service;
            _departamentService = departamentService;
        }

        public async Task Create()
        {
            try
            {
                ConsoleUI.PrintSectionHeader("Add New Employee");

                string name = ConsoleUI.GetAlphabeticalInput("First Name:");
                string surname = ConsoleUI.GetAlphabeticalInput("Last Name:");

                string strAge = ConsoleUI.GetNumericInput("Age:", "Age must be a number!");
                int age = int.Parse(strAge);
                if (age < 18)
                {
                    ConsoleUI.ShowError("Age cannot be less than 18 years!");
                    ConsoleUI.PressKeyToContinue();
                    return;
                }

                string address = ConsoleUI.GetTextInput("Address:");

                var departaments = await _departamentService.GetAllAsync();
                ConsoleUI.ShowDepartmentsTable(departaments);

                string strId = ConsoleUI.GetNumericInput("Department ID:", "ID must be a number!");
                int id = int.Parse(strId);

                if (!departaments.Any(d => d.Id == id))
                {
                    ConsoleUI.ShowError("Selected department does not exist!");
                    ConsoleUI.PressKeyToContinue();
                    return;
                }

                EmployeeCreateDto employee = new();
                employee.Name = name;
                employee.Age = age;
                employee.Adress = address;
                employee.Surname = surname;
                employee.DepartmentId = id;

                await _service.CreateAsync(employee);
                ConsoleUI.ShowSuccess("Employee successfully created!");
            }
            catch (Exception ex)
            {
                ConsoleUI.ShowError(ex.Message);
            }
            ConsoleUI.PressKeyToContinue();
        }

        public async Task Delete()
        {
            try
            {
                ConsoleUI.PrintSectionHeader("Delete Employee");
                var employees = await _service.GetAllAsync();
                ConsoleUI.ShowEmployeesTable(employees);

                string strId = ConsoleUI.GetNumericInput("Employee ID to delete:", "ID must be a number!");
                int id = int.Parse(strId);

                if (!employees.Any(d => d.Id == id))
                {
                    ConsoleUI.ShowError("Employee not found!");
                    ConsoleUI.PressKeyToContinue();
                    return;
                }

                if (!ConsoleUI.GetConfirmation("Are you sure you want to delete this employee?"))
                {
                    ConsoleUI.ShowWarning("Deletion cancelled");
                    ConsoleUI.PressKeyToContinue();
                    return;
                }

                await _service.DeleteAsync(id);
                ConsoleUI.ShowSuccess("Employee successfully deleted!");
            }
            catch (Exception ex)
            {
                ConsoleUI.ShowError(ex.Message);
            }
            ConsoleUI.PressKeyToContinue();
        }

        public async Task Update()
        {
            try
            {
                ConsoleUI.PrintSectionHeader("Update Employee");
                var employees = await _service.GetAllAsync();
                ConsoleUI.ShowEmployeesTable(employees);

                string strId = ConsoleUI.GetNumericInput("Employee ID to update:", "ID must be a number!");
                int id = int.Parse(strId);

                if (!employees.Any(d => d.Id == id))
                {
                    ConsoleUI.ShowError("Employee not found!");
                    ConsoleUI.PressKeyToContinue();
                    return;
                }

                // Get current employee data for fallback values
                var currentEmployee = await _service.GetByIdForUpdate(id);

                ConsoleUI.PrintSectionHeader("Enter new employee data");

                // IMPORTANT: Empty input preserves old value - same as Department
                string name = ConsoleUI.GetTextInputRaw($"New First Name (current: {currentEmployee.Name}, press Enter to keep):");
                if (string.IsNullOrWhiteSpace(name))
                {
                    name = currentEmployee.Name;
                }
                else if (!name.All(char.IsLetter))
                {
                    ConsoleUI.ShowError("Name can contain only letters!");
                    ConsoleUI.PressKeyToContinue();
                    return;
                }

                string surname = ConsoleUI.GetTextInputRaw($"New Last Name (current: {currentEmployee.Surname}, press Enter to keep):");
                if (string.IsNullOrWhiteSpace(surname))
                {
                    surname = currentEmployee.Surname;
                }
                else if (!surname.All(char.IsLetter))
                {
                    ConsoleUI.ShowError("Surname can contain only letters!");
                    ConsoleUI.PressKeyToContinue();
                    return;
                }

                string strAge = ConsoleUI.GetTextInputRaw($"New Age (current: {currentEmployee.Age}, press Enter to keep):");
                int age;
                if (string.IsNullOrWhiteSpace(strAge))
                {
                    age = currentEmployee.Age;
                }
                else if (!strAge.All(char.IsDigit))
                {
                    ConsoleUI.ShowError("Age can contain only numbers!");
                    ConsoleUI.PressKeyToContinue();
                    return;
                }
                else
                {
                    age = int.Parse(strAge);
                    if (age < 18)
                    {
                        ConsoleUI.ShowError("Age cannot be less than 18 years!");
                        ConsoleUI.PressKeyToContinue();
                        return;
                    }
                }

                string address = ConsoleUI.GetTextInputRaw($"New Address (current: {currentEmployee.Adress}, press Enter to keep):");
                if (string.IsNullOrWhiteSpace(address))
                {
                    address = currentEmployee.Adress;
                }

                var departaments = await _departamentService.GetAllAsync();
                ConsoleUI.ShowDepartmentsTable(departaments);

                string strDepId = ConsoleUI.GetTextInputRaw($"New Department ID (current: {currentEmployee.DepartmentId}, press Enter to keep):");
                int departamentId;
                if (string.IsNullOrWhiteSpace(strDepId))
                {
                    departamentId = currentEmployee.DepartmentId;
                }
                else if (!strDepId.All(char.IsDigit))
                {
                    ConsoleUI.ShowError("Department ID can contain only numbers!");
                    ConsoleUI.PressKeyToContinue();
                    return;
                }
                else
                {
                    departamentId = int.Parse(strDepId);
                    if (!departaments.Any(d => d.Id == departamentId))
                    {
                        ConsoleUI.ShowError("Selected department does not exist!");
                        ConsoleUI.PressKeyToContinue();
                        return;
                    }
                }

                EmployeeCreateDto employee = new();
                employee.Name = name;
                employee.Surname = surname;
                employee.Age = age;
                employee.DepartmentId = departamentId;
                employee.Adress = address;

                await _service.EditAsync(id, employee);
                ConsoleUI.ShowSuccess("Employee successfully updated!");
            }
            catch (Exception ex)
            {
                ConsoleUI.ShowError(ex.Message);
            }
            ConsoleUI.PressKeyToContinue();
        }

        public async Task GetAll()
        {
            try
            {
                ConsoleUI.PrintSectionHeader("All Employees");
                var employees = await _service.GetAllAsync();
                ConsoleUI.ShowEmployeesTable(employees);
            }
            catch (Exception ex)
            {
                ConsoleUI.ShowError(ex.Message);
            }
            ConsoleUI.PressKeyToContinue();
        }

        public async Task GetById()
        {
            try
            {
                ConsoleUI.PrintSectionHeader("Find Employee by ID");
                string strId = ConsoleUI.GetNumericInput("Employee ID:", "ID must be a number!");
                int id = int.Parse(strId);

                var employee = await _service.GetByIdAsync(id);
                ConsoleUI.ShowEmployeeBrief(employee);
            }
            catch (Exception ex)
            {
                ConsoleUI.ShowError(ex.Message);
            }
            ConsoleUI.PressKeyToContinue();
        }

        public async Task GetByAge()
        {
            try
            {
                ConsoleUI.PrintSectionHeader("Find Employees by Age");
                string strAge = ConsoleUI.GetNumericInput("Employee Age:", "Age must be a number!");
                int age = int.Parse(strAge);

                var employees = await _service.GetByAgeAsync(age);
                ConsoleUI.ShowEmployeesTable(employees);
            }
            catch (Exception ex)
            {
                ConsoleUI.ShowError(ex.Message);
            }
            ConsoleUI.PressKeyToContinue();
        }

        public async Task GetEmployeeByDepartamentId()
        {
            try
            {
                ConsoleUI.PrintSectionHeader("Find Employees by Department");
                var departaments = await _departamentService.GetAllAsync();
                ConsoleUI.ShowDepartmentsTable(departaments);

                string strId = ConsoleUI.GetNumericInput("Department ID:", "ID must be a number!");
                int id = int.Parse(strId);

                if (!departaments.Any(d => d.Id == id))
                {
                    ConsoleUI.ShowError("Selected department does not exist!");
                    ConsoleUI.PressKeyToContinue();
                    return;
                }

                var employees = await _service.GetByDepartmentIdAsync(id);
                ConsoleUI.ShowEmployeesTable(employees);
            }
            catch (Exception ex)
            {
                ConsoleUI.ShowError(ex.Message);
            }
            ConsoleUI.PressKeyToContinue();
        }

        public async Task SearchByDepartamentName()
        {
            try
            {
                ConsoleUI.PrintSectionHeader("Search Employees by Department Name");

                // ВАЖНО: Пустой ввод разрешён - это показывает всех сотрудников
                var textPrompt = ConsoleUI.GetTextInputRaw("Enter Department Name (or press Enter for all employees):");

                if (string.IsNullOrWhiteSpace(textPrompt))
                {
                    await GetAll();
                    return;
                }

                if (!textPrompt.All(char.IsLetter))
                {
                    ConsoleUI.ShowError("Input can contain only letters!");
                    ConsoleUI.PressKeyToContinue();
                    return;
                }

                var employees = await _service.SearchByDepartmentNameAsync(textPrompt);
                ConsoleUI.ShowEmployeesTable(employees);
            }
            catch (Exception ex)
            {
                ConsoleUI.ShowError(ex.Message);
            }
            ConsoleUI.PressKeyToContinue();
        }

        public async Task SearchEmployeeByNameOrSurname()
        {
            try
            {
                ConsoleUI.PrintSectionHeader("Search Employees by Name or Surname");

                // ВАЖНО: Пустой ввод разрешён - это показывает всех сотрудников
                var textPrompt = ConsoleUI.GetTextInputRaw("Enter Name or Surname (or press Enter for all employees):");

                if (string.IsNullOrWhiteSpace(textPrompt))
                {
                    await GetAll();
                    return;
                }

                if (!textPrompt.Replace(" ", "").All(char.IsLetter))
                {
                    ConsoleUI.ShowError("Input can contain only letters!");
                    ConsoleUI.PressKeyToContinue();
                    return;
                }

                var employees = await _service.SearchByNameOrSurnameAsync(textPrompt);
                ConsoleUI.ShowEmployeesTable(employees);
            }
            catch (Exception ex)
            {
                ConsoleUI.ShowError(ex.Message);
            }
            ConsoleUI.PressKeyToContinue();
        }

        public async Task GetCountEmployee()
        {
            try
            {
                ConsoleUI.PrintSectionHeader("Employee Count");
                var count = await _service.GetCountAsync();
                ConsoleUI.ShowInfo($"Total Employees: {count}");
            }
            catch (Exception ex)
            {
                ConsoleUI.ShowError(ex.Message);
            }
            ConsoleUI.PressKeyToContinue();
        }
    }
}

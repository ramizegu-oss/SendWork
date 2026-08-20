using Service.DTOs.Department;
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
    public class DepartamentController
    {
        private readonly IDepartmentService _service;
        public DepartamentController(IDepartmentService service)
        {
            _service = service;
        }

        public async Task Create()
        {
            try
            {
                ConsoleUI.PrintSectionHeader("Add New Department");

                string name = ConsoleUI.GetTextInput("Department Name:");
                if (string.IsNullOrWhiteSpace(name))
                {
                    ConsoleUI.ShowError("Department name cannot be empty!");
                    ConsoleUI.PressKeyToContinue();
                    return;
                }

                string capacityStr = ConsoleUI.GetNumericInput("Department Capacity:", "Capacity must be a number!");
                int capacity = int.Parse(capacityStr);

                DepartmentCreateDto department = new();
                department.Name = name;
                department.Capacity = capacity;

                await _service.CreateAsync(department);
                ConsoleUI.ShowSuccess("Department successfully created!");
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
                ConsoleUI.PrintSectionHeader("Delete Department");
                var departments = await _service.GetAllAsync();
                ConsoleUI.ShowDepartmentsTable(departments);

                string idStr = ConsoleUI.GetNumericInput("Department ID to delete:", "ID must be a number!");
                int id = int.Parse(idStr);

                if (!departments.Any(d => d.Id == id))
                {
                    ConsoleUI.ShowError("Department not found!");
                    ConsoleUI.PressKeyToContinue();
                    return;
                }

                if (!ConsoleUI.GetConfirmation("Are you sure you want to delete this department?"))
                {
                    ConsoleUI.ShowWarning("Deletion cancelled");
                    ConsoleUI.PressKeyToContinue();
                    return;
                }

                await _service.DeleteAsync(id);
                ConsoleUI.ShowSuccess("Department successfully deleted!");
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
                ConsoleUI.PrintSectionHeader("Update Department");
                var departments = await _service.GetAllAsync();
                ConsoleUI.ShowDepartmentsTable(departments);

                string idStr = ConsoleUI.GetNumericInput("Department ID to update:", "ID must be a number!");
                int id = int.Parse(idStr);

                if (!departments.Any(d => d.Id == id))
                {
                    ConsoleUI.ShowError("Department not found!");
                    ConsoleUI.PressKeyToContinue();
                    return;
                }

                var dep = await _service.GetByIdForUpdate(id);

                ConsoleUI.PrintSectionHeader("Enter new department data");

                // ВАЖНО: Пустой ввод разрешён - используется старое значение
                string name = ConsoleUI.GetTextInputRaw($"New Department Name (current: {dep.Name}, press Enter to keep):");
                if (string.IsNullOrWhiteSpace(name))
                {
                    name = dep.Name;
                }

                string capacityStr = ConsoleUI.GetTextInputRaw($"New Capacity (current: {dep.Capacity}, press Enter to keep):");
                int capacity;
                if (string.IsNullOrWhiteSpace(capacityStr))
                {
                    capacity = dep.Capacity;
                }
                else if (!capacityStr.Trim().All(char.IsDigit))
                {
                    ConsoleUI.ShowError("Input can contain only numbers!");
                    ConsoleUI.PressKeyToContinue();
                    return;
                }
                else
                {
                    capacity = int.Parse(capacityStr);
                }

                DepartmentCreateDto department = new();
                department.Name = name;
                department.Capacity = capacity;

                await _service.UpdateAsync(id, department);
                ConsoleUI.ShowSuccess("Department successfully updated!");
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
                ConsoleUI.PrintSectionHeader("Find Department by ID");
                string idStr = ConsoleUI.GetNumericInput("Department ID:", "ID must be a number!");
                int id = int.Parse(idStr);

                var res = await _service.GetByIdAsync(id);
                ConsoleUI.ShowDepartmentBrief(res);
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
                ConsoleUI.PrintSectionHeader("All Departments");
                var departments = await _service.GetAllAsync();
                ConsoleUI.ShowDepartmentsTable(departments);
            }
            catch (Exception ex)
            {
                ConsoleUI.ShowError(ex.Message);
            }
            ConsoleUI.PressKeyToContinue();
        }

        public async Task SearchByName()
        {
            try
            {
                ConsoleUI.PrintSectionHeader("Search Departments by Name");

                // ВАЖНО: Пустой ввод разрешён - это показывает всех departments
                var txt = ConsoleUI.GetTextInputRaw("Enter Department Name (or press Enter for all departments):");

                if (string.IsNullOrWhiteSpace(txt))
                {
                    await GetAll();
                }
                else
                {
                    var results = await _service.SearchByName(txt);
                    ConsoleUI.ShowDepartmentsTable(results);
                }
            }
            catch (Exception ex)
            {
                ConsoleUI.ShowError(ex.Message);
            }
            ConsoleUI.PressKeyToContinue();
        }

        public async Task SortByCapacity()
        {
            try
            {
                ConsoleUI.PrintSectionHeader("Sort Departments by Capacity");

                // ВАЖНО: Только "asc" или "desc" разрешены
                string key = "";
                bool validInput = false;

                while (!validInput)
                {
                    key = ConsoleUI.GetTextInputRaw("Enter sort order (asc|desc):");

                    if (string.IsNullOrWhiteSpace(key))
                    {
                        ConsoleUI.ShowError("Input cannot be empty!");
                        continue;
                    }

                    if (key != "asc" && key != "desc")
                    {
                        ConsoleUI.ShowError("Only 'asc' or 'desc' are allowed!");
                        continue;
                    }

                    validInput = true;
                }

                var departments = await _service.SortByCapacityAsync(key);
                ConsoleUI.ShowDepartmentsTable(departments);
            }
            catch (Exception ex)
            {
                ConsoleUI.ShowError(ex.Message);
            }
            ConsoleUI.PressKeyToContinue();
        }
    }
}

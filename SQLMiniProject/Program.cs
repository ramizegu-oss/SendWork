using AutoMapper;
using Repository.Data;
using Repository.Repositories;
using Service.AutoMapingProfile;
using Service.Services;
using SQLMiniProject.Controllers;
using SQLMiniProject.UI;
using Spectre.Console;

// Set UTF-8 encoding for console
Console.OutputEncoding = System.Text.Encoding.UTF8;

using var loggerFactory = Microsoft.Extensions.Logging.LoggerFactory.Create(builder => { });
var mapperConfig = new MapperConfiguration(cg => cg.AddProfile<MappingProfile>(), loggerFactory);
var mapper = mapperConfig.CreateMapper();

var context = new AppDbContext();

var employeeRepo = new EmployeeRepository(context);
var departmentRepo = new DepartmentRepository(context);

var employeeService = new EmployeeService(employeeRepo, departmentRepo, mapper);
var departmentService = new DepartmentService(departmentRepo, mapper);

var employeeController = new EmployeeController(employeeService, departmentService);
var departamentController = new DepartamentController(departmentService);

// Main Menu
ConsoleUI.ShowWelcome();

bool exit = false;

while (!exit)
{
    string mainChoice = ConsoleUI.SelectMainMenu();

    switch (mainChoice)
    {
        case "1": // Employee Management
            bool emptyEmployeeMenu = false;
            while (!emptyEmployeeMenu)
            {
                string empChoice = ConsoleUI.SelectEmployeeMenu();
                switch (empChoice)
                {
                    case "1":
                        await employeeController.Create();
                        break;
                    case "2":
                        await employeeController.GetAll();
                        break;
                    case "3":
                        await employeeController.GetById();
                        break;
                    case "4":
                        await employeeController.GetByAge();
                        break;
                    case "5":
                        await employeeController.GetEmployeeByDepartamentId();
                        break;
                    case "6":
                        await employeeController.SearchByDepartamentName();
                        break;
                    case "7":
                        await employeeController.SearchEmployeeByNameOrSurname();
                        break;
                    case "8":
                        await employeeController.GetCountEmployee();
                        break;
                    case "9":
                        await employeeController.Update();
                        break;
                    case "10":
                        await employeeController.Delete();
                        break;
                    case "0":
                        emptyEmployeeMenu = true;
                        AnsiConsole.Clear();
                        break;
                }
            }
            break;

        case "2": // Department Management
            bool emptyDepartmentMenu = false;
            while (!emptyDepartmentMenu)
            {
                string depChoice = ConsoleUI.SelectDepartmentMenu();
                switch (depChoice)
                {
                    case "1":
                        await departamentController.Create();
                        break;
                    case "2":
                        await departamentController.GetAll();
                        break;
                    case "3":
                        await departamentController.GetById();
                        break;
                    case "4":
                        await departamentController.SearchByName();
                        break;
                    case "5":
                        await departamentController.SortByCapacity();
                        break;
                    case "6":
                        await departamentController.Update();
                        break;
                    case "7":
                        await departamentController.Delete();
                        break;
                    case "0":
                        emptyDepartmentMenu = true;
                        AnsiConsole.Clear();
                        break;
                }
            }
            break;

        case "0": // Exit
            ConsoleUI.PrintSectionHeader("Goodbye!");
            exit = true;
            break;
    }
}

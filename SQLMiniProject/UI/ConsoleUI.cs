using Spectre.Console;
using Service.DTOs.Department;
using Service.DTOs.Employee;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SQLMiniProject.UI
{
    public static class ConsoleUI
    {
        // Color scheme
        private static readonly Color HeaderColor = Color.CornflowerBlue;
        private static readonly Color SuccessColor = Color.Green;
        private static readonly Color ErrorColor = Color.Red;
        private static readonly Color WarningColor = Color.Yellow;
        private static readonly Color InfoColor = Color.Cyan;

        public static void ShowWelcome()
        {
            AnsiConsole.Clear();
            AnsiConsole.Write(
                new FigletText("SQL Mini Project")
                    .Centered()
                    .Color(HeaderColor));

            AnsiConsole.Write(new Rule("[bold cyan]Welcome to Department and Employee Management System[/]").Centered());
            AnsiConsole.WriteLine();
        }

        public static string SelectMainMenu()
        {
            var choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[bold cyan]Main Menu[/]")
                    .PageSize(10)
                    .MoreChoicesText("[grey](Use arrow keys)[/]")
                    .AddChoices(new[] {
                        "👥 Employee Management",
                        "🏢 Department Management",
                        "❌ Exit"
                    }));

            return choice switch
            {
                "👥 Employee Management" => "1",
                "🏢 Department Management" => "2",
                "❌ Exit" => "0",
                _ => "0"
            };
        }

        public static string SelectEmployeeMenu()
        {
            var choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[bold cyan]Employee Management[/]")
                    .PageSize(12)
                    .MoreChoicesText("[grey](Use arrow keys)[/]")
                    .AddChoices(new[] {
                        "➕ Add Employee",
                        "📋 Show All Employees",
                        "🔍 Find Employee by ID",
                        "🔍 Find Employees by Age",
                        "🔍 Find Employees by Department",
                        "🔍 Search by Department Name",
                        "🔍 Search by Name or Surname",
                        "📊 Count Total Employees",
                        "✏️ Update Employee",
                        "🗑️ Delete Employee",
                        "⬅️ Back to Main Menu"
                    }));

            return choice switch
            {
                "➕ Add Employee" => "1",
                "📋 Show All Employees" => "2",
                "🔍 Find Employee by ID" => "3",
                "🔍 Find Employees by Age" => "4",
                "🔍 Find Employees by Department" => "5",
                "🔍 Search by Department Name" => "6",
                "🔍 Search by Name or Surname" => "7",
                "📊 Count Total Employees" => "8",
                "✏️ Update Employee" => "9",
                "🗑️ Delete Employee" => "10",
                "⬅️ Back to Main Menu" => "0",
                _ => "0"
            };
        }

        public static string SelectDepartmentMenu()
        {
            var choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[bold cyan]Department Management[/]")
                    .PageSize(10)
                    .MoreChoicesText("[grey](Use arrow keys)[/]")
                    .AddChoices(new[] {
                        "➕ Add Department",
                        "📋 Show All Departments",
                        "🔍 Find Department by ID",
                        "🔎 Search by Name",
                        "📊 Sort by Capacity",
                        "✏️ Update Department",
                        "🗑️ Delete Department",
                        "⬅️ Back to Main Menu"
                    }));

            return choice switch
            {
                "➕ Add Department" => "1",
                "📋 Show All Departments" => "2",
                "🔍 Find Department by ID" => "3",
                "🔎 Search by Name" => "4",
                "📊 Sort by Capacity" => "5",
                "✏️ Update Department" => "6",
                "🗑️ Delete Department" => "7",
                "⬅️ Back to Main Menu" => "0",
                _ => "0"
            };
        }

        public static string GetTextInput(string prompt, string? defaultValue = null)
        {
            var textPrompt = new TextPrompt<string>($"[bold cyan]{prompt}[/]");
            if (defaultValue != null)
            {
                textPrompt.AllowEmpty = true;
            }
            var input = AnsiConsole.Prompt(textPrompt);

            return string.IsNullOrWhiteSpace(input) && defaultValue != null ? defaultValue : (input ?? "");
        }

        public static string GetTextInputRaw(string prompt)
        {
            var textPrompt = new TextPrompt<string>($"[bold cyan]{prompt}[/]");
            textPrompt.AllowEmpty = true;
            var input = AnsiConsole.Prompt(textPrompt);
            return input ?? "";
        }

        public static bool GetConfirmation(string message)
        {
            return AnsiConsole.Confirm($"[bold yellow]{message}[/]");
        }

        public static void ShowSuccess(string message)
        {
            AnsiConsole.MarkupLine($"[bold {SuccessColor}]✓ {message}[/]");
        }

        public static void ShowError(string message)
        {
            AnsiConsole.MarkupLine($"[bold {ErrorColor}]✗ Error: {message}[/]");
        }

        public static void ShowWarning(string message)
        {
            AnsiConsole.MarkupLine($"[bold {WarningColor}]⚠ {message}[/]");
        }

        public static void ShowInfo(string message)
        {
            AnsiConsole.MarkupLine($"[bold {InfoColor}]ℹ {message}[/]");
        }

        public static void ShowEmployeesTable(IEnumerable<EmployeeDto> employees)
        {
            if (!employees.Any())
            {
                ShowWarning("No employees found");
                return;
            }

            var table = new Table()
                .Border(TableBorder.Rounded)
                .BorderColor(HeaderColor)
                .Title("[bold cyan]Employee List[/]")
                .AddColumn(new TableColumn("[bold cyan]ID[/]").Centered())
                .AddColumn(new TableColumn("[bold cyan]Full Name[/]").Centered())
                .AddColumn(new TableColumn("[bold cyan]Age[/]").Centered())
                .AddColumn(new TableColumn("[bold cyan]Address[/]").Centered())
                .AddColumn(new TableColumn("[bold cyan]Department[/]").Centered());

            int row = 0;
            foreach (var emp in employees)
            {
                table.AddRow(
                    new Text(emp.Id.ToString()).Centered(),
                    new Text(emp.FullName ?? "N/A"),
                    new Text(emp.Age.ToString()).Centered(),
                    new Text(emp.Adress ?? "N/A"),
                    new Text(emp.DepartmentName ?? "N/A")
                );
                row++;
            }

            AnsiConsole.Write(table);
        }

        public static void ShowDepartmentsTable(IEnumerable<DepartmentDto> departments)
        {
            if (!departments.Any())
            {
                ShowWarning("No departments found");
                return;
            }

            var table = new Table()
                .Border(TableBorder.Rounded)
                .BorderColor(HeaderColor)
                .Title("[bold cyan]Department List[/]")
                .AddColumn(new TableColumn("[bold cyan]ID[/]").Centered())
                .AddColumn(new TableColumn("[bold cyan]Name[/]").Centered())
                .AddColumn(new TableColumn("[bold cyan]Capacity[/]").Centered())
                .AddColumn(new TableColumn("[bold cyan]Free Space[/]").Centered());

            int row = 0;
            foreach (var dep in departments)
            {
                table.AddRow(
                    new Text(dep.Id.ToString()).Centered(),
                    new Text(dep.Name ?? "N/A"),
                    new Text(dep.Capacity.ToString()).Centered(),
                    new Text(dep.FreeSpace.ToString()).Centered()
                );
                row++;
            }

            AnsiConsole.Write(table);
        }

        public static void ShowDepartmentBrief(DepartmentDto department)
        {
            var panel = new Panel($"""
                [bold cyan]ID:[/] {department.Id}
                [bold cyan]Name:[/] {department.Name}
                [bold cyan]Capacity:[/] {department.Capacity}
                [bold cyan]Free Space:[/] {department.FreeSpace}
                """)
                .Border(BoxBorder.Rounded)
                .BorderColor(HeaderColor);

            AnsiConsole.Write(panel);
        }

        public static void ShowEmployeeBrief(EmployeeDto employee)
        {
            var panel = new Panel($"""
                [bold cyan]ID:[/] {employee.Id}
                [bold cyan]Full Name:[/] {employee.FullName}
                [bold cyan]Age:[/] {employee.Age}
                [bold cyan]Address:[/] {employee.Adress}
                [bold cyan]Department:[/] {employee.DepartmentName}
                """)
                .Border(BoxBorder.Rounded)
                .BorderColor(HeaderColor);

            AnsiConsole.Write(panel);
        }

        public static void PressKeyToContinue()
        {
            AnsiConsole.WriteLine();
            AnsiConsole.Markup("[grey]Press any key to continue...[/]");
            Console.ReadKey(true);
            AnsiConsole.Clear();
        }

        public static void PrintSectionHeader(string title)
        {
            AnsiConsole.WriteLine();
            AnsiConsole.Write(new Rule($"[bold {HeaderColor}]{title}[/]").Centered());
            AnsiConsole.WriteLine();
        }

        public static string GetNumericInput(string prompt, string errorMessage = "Please enter a number!")
        {
            return AnsiConsole.Prompt(
                new TextPrompt<string>($"[bold cyan]{prompt}[/]")
                    .Validate(input =>
                    {
                        if (string.IsNullOrWhiteSpace(input))
                            return ValidationResult.Error("[red]Input cannot be empty[/]");

                        if (!input.All(char.IsDigit))
                            return ValidationResult.Error($"[red]{errorMessage}[/]");

                        return ValidationResult.Success();
                    })
            );
        }

        public static string GetAlphabeticalInput(string prompt, string errorMessage = "Please enter only letters!")
        {
            return AnsiConsole.Prompt(
                new TextPrompt<string>($"[bold cyan]{prompt}[/]")
                    .Validate(input =>
                    {
                        if (string.IsNullOrWhiteSpace(input))
                            return ValidationResult.Error("[red]Input cannot be empty[/]");

                        if (!input.All(char.IsLetter))
                            return ValidationResult.Error($"[red]{errorMessage}[/]");

                        return ValidationResult.Success();
                    })
            );
        }
    }
}

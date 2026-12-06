using libCompEmp;
using Xunit;

namespace libCompEmp.Tests.Tests;

public class EmployeeTests
{
    private (Repository repo, CEFactory factory) Setup()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        return (repo, factory);
    }

    // 1. Добавление сотрудника без фабрики
    [Fact]
    public void AddEmployee_WithoutFactory_ReturnsNull()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);

        var result = repo.AddEmployee("Ivan", 1);

        Assert.Null(result);
    }

    // 2. Добавление сотрудника по объекту компании
    [Fact]
    public void AddEmployee_ByCompanyObject_AddsToCompany()
    {
        var (repo, _) = Setup();
        var company = repo.AddCompany("Test")!;

        var employee = repo.AddEmployee("Ivan", company);

        Assert.NotNull(employee);
        Assert.Equal(company.Id, employee.CompanyId);
        Assert.Equal(company, employee.Company);
        Assert.Contains(employee, company.Employees);
    }

    // 3. Добавление сотрудника по ID компании
    [Fact]
    public void AddEmployee_ByCompanyId_AddsToCompany()
    {
        var (repo, _) = Setup();
        var company = repo.AddCompany("Test")!;

        var employee = repo.AddEmployee("Petrov", company.Id);

        Assert.NotNull(employee);
        Assert.Equal(company.Id, employee.CompanyId);
        Assert.Contains(employee, company.Employees);
    }

    // 4. Добавление нескольких сотрудников
    [Fact]
    public void AddMultipleEmployees_GeneratesSequentialIdsWithinCompany()
    {
        var (repo, _) = Setup();
        var company = repo.AddCompany("Test")!;

        var e1 = repo.AddEmployee("Emp 1", company);
        var e2 = repo.AddEmployee("Emp 2", company);

        Assert.NotNull(e1);
        Assert.NotNull(e2);
        Assert.Equal(1, e1.Id);
        Assert.Equal(2, e2.Id);
    }

    // 5. Получение всех сотрудников компании
    [Fact]
    public void GetEmployees_ReturnsCorrectCount()
    {
        var (repo, _) = Setup();
        var company = repo.AddCompany("Test")!;
        repo.AddEmployee("Emp 1", company);
        repo.AddEmployee("Emp 2", company);

        var employees = repo.GetEmployees(company);

        Assert.Equal(2, employees.Count());
    }

    // 6. Получение сотрудника по ID
    [Fact]
    public void GetEmployee_ValidIds_ReturnsEmployee()
    {
        var (repo, _) = Setup();
        var company = repo.AddCompany("Test")!;
        var employee = repo.AddEmployee("Ivan", company)!;

        var result = repo.GetEmployee(employee.Id, company.Id);

        Assert.NotNull(result);
        Assert.Equal(employee.Id, result.Id);
    }

    // 7. Получение сотрудника по некорректным ID
    [Theory]
    [InlineData(0, 1)]
    [InlineData(1, 0)]
    [InlineData(-1, -1)]
    public void GetEmployee_InvalidIds_ReturnsNull(int empId, int compId)
    {
        var (repo, _) = Setup();

        var result = repo.GetEmployee(empId, compId);

        Assert.Null(result);
    }

    // 8. Обновление сотрудника
    [Fact]
    public void UpdateEmployee_ChangesName_KeepsId()
    {
        var (repo, _) = Setup();
        var company = repo.AddCompany("Test")!;
        var employee = repo.AddEmployee("Old Name", company)!;

        var updateModel = new Employee("New Name", employee.Id, company.Id);

        var updated = repo.UpdateEmployee(updateModel, company);

        Assert.NotNull(updated);
        Assert.Equal("New Name", updated.Name);
        Assert.Equal(employee.Id, updated.Id);
    }

    // 9. Удаление сотрудника
    [Fact]
    public void RemoveEmployee_RemovesFromCompany()
    {
        var (repo, _) = Setup();
        var company = repo.AddCompany("Test")!;
        var employee = repo.AddEmployee("Ivan", company)!;

        repo.RemoveEmployee(employee, company);

        Assert.DoesNotContain(employee, company.Employees);
        Assert.Empty(company.Employees);
    }
}
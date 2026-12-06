using libCompEmp;
using Xunit;

namespace libCompEmp.Tests.Tests;

public class RepositoryIntegrationTests
{
    // 1. Обязательный сценарий
    [Fact]
    public void FullScenario_CompaniesAndEmployeesWorkCorrectly()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var company1 = repo.AddCompany("TechCorp");
        var company2 = repo.AddCompany("SoftStudio");

        Assert.NotNull(company1);
        Assert.NotNull(company2);

        var emp1 = repo.AddEmployee("Ivan", company1);
        var emp2 = repo.AddEmployee("Maria", company1);
        var emp3 = repo.AddEmployee("Alex", company2);

        Assert.NotNull(emp1);
        Assert.NotNull(emp2);
        Assert.NotNull(emp3);

        Assert.Equal(2, context.Companies.Count);

        Assert.Equal(2, company1.Employees.Count);
        Assert.Single(company2.Employees);

        Assert.Equal(company1, repo.GetCompany(company1.Id));
        Assert.Equal(company2, repo.GetCompany(company2.Id));

        Assert.Equal(emp1, repo.GetEmployee(emp1.Id, company1.Id));
        Assert.Equal(emp3, repo.GetEmployee(emp3.Id, company2.Id));

        Assert.Equal(2, repo.GetEmployees(company1).Count());
        Assert.Single(repo.GetEmployees(company2));
    }

    // 2. Обязательный дополнительный тест удаления компании
    [Fact]
    public void RemoveCompany_CascadeRemovesAndDisconnectsEmployees()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var company = repo.AddCompany("CascadeCompany")!;
        var emp1 = repo.AddEmployee("Employee 1", company)!;
        var emp2 = repo.AddEmployee("Employee 2", company)!;

        repo.RemoveCompany(company);

        Assert.Null(repo.GetCompany(company.Id));
        Assert.Null(repo.GetEmployee(emp1.Id, company.Id));
        Assert.Null(emp1.Company);
        Assert.Null(emp2.Company);
    }
}
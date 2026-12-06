using libCompEmp;
using Xunit;

namespace libCompEmp.Tests.Tests;

public class CompanyTests
{
    // 1. Добавление компании без фабрики
    [Fact]
    public void AddCompany_WithoutFactory_ReturnsNull()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);

        var result = repo.AddCompany("Test");

        Assert.Null(result);
    }

    // 2. Добавление компании с фабрикой
    [Fact]
    public void AddCompany_WithFactory_CreatesAndAddsToContext()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var company = repo.AddCompany("Test");

        Assert.NotNull(company);
        Assert.Equal(1, company.Id);
        Assert.Contains(company, context.Companies);
    }

    // 3. Добавление нескольких компаний
    [Fact]
    public void AddCompanies_GeneratesSequentialIds()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var c1 = repo.AddCompany("Company 1");
        var c2 = repo.AddCompany("Company 2");
        var c3 = repo.AddCompany("Company 3");

        Assert.NotNull(c1);
        Assert.NotNull(c2);
        Assert.NotNull(c3);
        Assert.Equal(1, c1.Id);
        Assert.Equal(2, c2.Id);
        Assert.Equal(3, c3.Id);
    }

    // 4. Получение всех компаний
    [Fact]
    public void GetCompanies_ReturnsAllCreatedCompanies()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        repo.AddCompany("Company 1");
        repo.AddCompany("Company 2");

        var companies = repo.GetCompanies();

        Assert.NotNull(companies);
        Assert.Equal(2, companies.Count());
    }

    // 5. Получение компании по ID
    [Fact]
    public void GetCompany_ById_ReturnsCorrectCompany()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        var company = repo.AddCompany("Test");

        var result = repo.GetCompany(company!.Id);

        Assert.NotNull(result);
        Assert.Equal(company.Id, result.Id);
        Assert.Equal(company.Name, result.Name);
    }

    // 6. Получение компании по некорректному ID
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void GetCompany_InvalidId_ReturnsNull(int invalidId)
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);

        var result = repo.GetCompany(invalidId);

        Assert.Null(result);
    }

    // 7. Обновление компании
    [Fact]
    public void UpdateCompany_ChangesName_KeepsId()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        var company = repo.AddCompany("Old Name")!;

        var updateModel = new Company("New Name", company.Id);

        var updated = repo.UpdateCompany(updateModel);

        Assert.NotNull(updated);
        Assert.Equal("New Name", updated.Name);
        Assert.Equal(company.Id, updated.Id);
    }

    // 8. Удаление компании
    [Fact]
    public void RemoveCompany_RemovesCompanyAndDisconnectsEmployees()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var company = repo.AddCompany("Test Company")!;
        var employee = repo.AddEmployee("Ivan", company)!;

        repo.RemoveCompany(company);

        Assert.Null(repo.GetCompany(company.Id));
        Assert.Null(employee.Company);
        Assert.Empty(company.Employees);
        Assert.DoesNotContain(company, context.Companies);
    }
}
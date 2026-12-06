namespace libCompEmp;

public class Repository : IRepository
{
    private CEFactory? _factory;

    public ApplicationContext Context { get; }

    public Repository(ApplicationContext context)
    {
        Context = context ?? throw new ArgumentNullException(nameof(context), "Контекст не может быть null.");
    }

    public void FactoryRegistration(CEFactory factory)
    {
        _factory = factory ?? throw new ArgumentNullException(nameof(factory), "Фабрика не может быть null.");
    }

    public Company? AddCompany(string companyName)
    {
        if (_factory is null)
            return null;

        return _factory.CreateCompany(companyName);
    }

    public int AddCompanies(List<Company> companieslist)
    {
        if (companieslist is null)
            throw new ArgumentNullException(nameof(companieslist), "Список компаний не может быть null.");

        Context.Companies.Clear();
        foreach (var company in companieslist)
        {
            Context.Companies.Add(company);
        }

        return Context.Companies.Count;
    }

    public Company? UpdateCompany(Company company)
    {
        if (company is null)
            throw new ArgumentNullException(nameof(company), "Компания не может быть null.");

        if (string.IsNullOrWhiteSpace(company.Name))
            throw new ArgumentException("Название не может быть пустым или состоять из пробелов.", nameof(company));

        var existing = Context.Companies.FirstOrDefault(c => c.Id == company.Id);
        if (existing is null)
            return null;

        existing.Name = company.Name;
        return existing;
    }

    public void RemoveCompany(Company company)
    {
        if (company is null)
            return;

        foreach (var employee in company.Employees)
        {
            employee.Company = null;
        }

        company.Employees.Clear();
        Context.Companies.Remove(company);
    }

    public IEnumerable<Company> GetCompanies()
    {
        return Context.Companies.ToList();
    }

    public Company? GetCompany(int id)
    {
        if (id <= 0)
            return null;

        return Context.Companies.FirstOrDefault(c => c.Id == id);
    }

    public Employee? AddEmployee(string employeeName, Company company)
    {
        if (_factory is null || company is null)
            return null;

        return _factory.CreateEmployee(employeeName, company);
    }

    public Employee? AddEmployee(string employeeName, int companyId)
    {
        if (_factory is null)
            return null;

        var company = GetCompany(companyId);
        if (company is null)
            return null;

        return _factory.CreateEmployee(employeeName, company);
    }

    public int AddEmployees(List<Employee> emplist, Company company)
    {
        if (company is null)
            throw new ArgumentNullException(nameof(company), "Компания не может быть null.");

        if (emplist is null)
            throw new ArgumentNullException(nameof(emplist), "Список сотрудников не может быть null.");

        company.Employees.Clear();
        foreach (var employee in emplist)
        {
            employee.CompanyId = company.Id;
            employee.Company = company;
            company.Employees.Add(employee);
        }

        return company.Employees.Count;
    }

    public Employee? UpdateEmployee(Employee employee, Company company)
    {
        if (employee is null)
            throw new ArgumentNullException(nameof(employee), "Сотрудник не может быть null.");

        if (company is null)
            throw new ArgumentNullException(nameof(company), "Компания не может быть null.");

        var existing = company.Employees.FirstOrDefault(e => e.Id == employee.Id);
        if (existing is null)
            return null;

        existing.Name = employee.Name;
        return existing;
    }

    public void RemoveEmployee(Employee employee, Company company)
    {
        if (employee is null || company is null)
            return;

        company.Employees.Remove(employee);
    }

    public IEnumerable<Employee> GetEmployees(Company company)
    {
        if (company is null)
            return Enumerable.Empty<Employee>();

        return company.Employees.ToList();
    }

    public Employee? GetEmployee(int employeeId, int companyId)
    {
        if (employeeId <= 0 || companyId <= 0)
            return null;

        var company = GetCompany(companyId);
        if (company is null)
            return null;

        return company.Employees.FirstOrDefault(e => e.Id == employeeId);
    }
}
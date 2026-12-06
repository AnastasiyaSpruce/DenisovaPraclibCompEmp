namespace libCompEmp;

public class Company
{
    public int Id { get; private set; }

    public string Name { get; set; }

    public List<Employee> Employees { get; set; }

    public Company(string name, int id)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Название не может быть пустым или состоять из пробелов.", nameof(name));

        Name = name;
        Id = id;
        Employees = new List<Employee>();
    }
}
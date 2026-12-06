using libCompEmp;

namespace CEConsole;

public class Menu
{
    private readonly Repository _repo;

    public Menu()
    {
        _repo = AppContextInitializer.CreateRepository();
    }

    public void Run()
    {
        while (true)
        {
            ViewUtils.PrintHeader("Менеджмент компаний и сотрудников");
            Console.WriteLine("1. Управление компаниями");
            Console.WriteLine("2. Управление сотрудниками");
            Console.WriteLine("3. Просмотр данных");
            Console.WriteLine("4. Очистка всех данных");
            Console.WriteLine("5. Выход");
            Console.WriteLine();

            var choice = ConsoleInput.ReadInt("Выберите пункт: ");

            switch (choice)
            {
                case 1: ManageCompanies(); break;
                case 2: ManageEmployees(); break;
                case 3: ViewData(); break;
                case 4: ClearAllData(); break;
                case 5: return;
                default:
                    ViewUtils.PrintError("Неверный пункт меню.");
                    ViewUtils.WaitForKey();
                    break;
            }
        }
    }

    private void ManageCompanies()
    {
        while (true)
        {
            ViewUtils.PrintHeader("Управление компаниями");
            Console.WriteLine("1. Добавить компанию");
            Console.WriteLine("2. Показать список компаний");
            Console.WriteLine("3. Обновить компанию");
            Console.WriteLine("4. Удалить компанию");
            Console.WriteLine("5. Назад");

            var choice = ConsoleInput.ReadInt("Выберите пункт: ");

            switch (choice)
            {
                case 1:
                    var name = ConsoleInput.ReadString("Введите название компании: ");
                    if (string.IsNullOrWhiteSpace(name))
                    {
                        ViewUtils.PrintError("Название не может быть пустым.");
                    }
                    else
                    {
                        _repo.AddCompany(name);
                        ViewUtils.PrintMessage("Компания успешно добавлена.");
                    }
                    ViewUtils.WaitForKey();
                    break;
                case 2:
                    ViewUtils.PrintHeader("Список компаний");
                    var companies = _repo.GetCompanies().ToList();
                    if (companies.Count == 0) ViewUtils.PrintMessage("Компаний пока нет.");
                    foreach (var c in companies) ViewUtils.PrintCompanyInfo(c);
                    ViewUtils.WaitForKey();
                    break;
                case 3:
                    var idToUpdate = ConsoleInput.ReadInt("Введите ID компании для обновления: ");
                    var existingComp = _repo.GetCompany(idToUpdate);
                    if (existingComp == null)
                    {
                        ViewUtils.PrintError("Компания не найдена.");
                    }
                    else
                    {
                        var newName = ConsoleInput.ReadString("Введите новое название: ");
                        if (!string.IsNullOrWhiteSpace(newName))
                        {
                            var updateModel = new Company(newName, existingComp.Id);
                            _repo.UpdateCompany(updateModel);
                            ViewUtils.PrintMessage("Компания обновлена.");
                        }
                        else ViewUtils.PrintError("Название не может быть пустым.");
                    }
                    ViewUtils.WaitForKey();
                    break;
                case 4:
                    var idToDel = ConsoleInput.ReadInt("Введите ID компании для удаления: ");
                    var compToDel = _repo.GetCompany(idToDel);
                    if (compToDel == null)
                    {
                        ViewUtils.PrintError("Компания не найдена.");
                    }
                    else if (ConsoleInput.Confirm($"Удалить компанию '{compToDel.Name}' и всех ее сотрудников? (y/n): "))
                    {
                        _repo.RemoveCompany(compToDel);
                        ViewUtils.PrintMessage("Компания удалена.");
                    }
                    else
                    {
                        ViewUtils.PrintMessage("Действие отменено.");
                    }
                    ViewUtils.WaitForKey();
                    break;
                case 5: return;
            }
        }
    }

    private void ManageEmployees()
    {
        while (true)
        {
            ViewUtils.PrintHeader("Управление сотрудниками");
            Console.WriteLine("1. Добавить сотрудника");
            Console.WriteLine("2. Показать сотрудников");
            Console.WriteLine("3. Обновить сотрудника");
            Console.WriteLine("4. Удалить сотрудника");
            Console.WriteLine("5. Назад");

            var choice = ConsoleInput.ReadInt("Выберите пункт: ");

            switch (choice)
            {
                case 1:
                    var compId = ConsoleInput.ReadInt("Введите ID компании: ");
                    var company = _repo.GetCompany(compId);
                    if (company == null) { ViewUtils.PrintError("Компания не найдена."); ViewUtils.WaitForKey(); break; }

                    var name = ConsoleInput.ReadString("Введите имя сотрудника: ");
                    if (string.IsNullOrWhiteSpace(name)) { ViewUtils.PrintError("Имя не может быть пустым."); }
                    else { _repo.AddEmployee(name, company); ViewUtils.PrintMessage("Сотрудник добавлен."); }
                    ViewUtils.WaitForKey();
                    break;
                case 2:
                    var showCompId = ConsoleInput.ReadInt("Введите ID компании: ");
                    var showComp = _repo.GetCompany(showCompId);
                    if (showComp == null) { ViewUtils.PrintError("Компания не найдена."); }
                    else
                    {
                        ViewUtils.PrintHeader($"Сотрудники компании {showComp.Name}");
                        foreach (var e in showComp.Employees) ViewUtils.PrintEmployeeInfo(e);
                    }
                    ViewUtils.WaitForKey();
                    break;
                case 3:
                    var upCompId = ConsoleInput.ReadInt("Введите ID компании: ");
                    var upComp = _repo.GetCompany(upCompId);
                    if (upComp == null) { ViewUtils.PrintError("Компания не найдена."); ViewUtils.WaitForKey(); break; }

                    var empId = ConsoleInput.ReadInt("Введите ID сотрудника: ");
                    var emp = _repo.GetEmployee(empId, upCompId);
                    if (emp == null) { ViewUtils.PrintError("Сотрудник не найден."); }
                    else
                    {
                        var newName = ConsoleInput.ReadString("Введите новое имя: ");
                        if (!string.IsNullOrWhiteSpace(newName))
                        {
                            var updateModel = new Employee(newName, emp.Id, upComp);
                            _repo.UpdateEmployee(updateModel, upComp);
                            ViewUtils.PrintMessage("Сотрудник обновлен.");
                        }
                        else ViewUtils.PrintError("Имя не может быть пустым.");
                    }
                    ViewUtils.WaitForKey();
                    break;
                case 4:
                    var delCompId = ConsoleInput.ReadInt("Введите ID компании: ");
                    var delComp = _repo.GetCompany(delCompId);
                    if (delComp == null) { ViewUtils.PrintError("Компания не найдена."); ViewUtils.WaitForKey(); break; }

                    var delEmpId = ConsoleInput.ReadInt("Введите ID сотрудника: ");
                    var delEmp = _repo.GetEmployee(delEmpId, delCompId);
                    if (delEmp == null) { ViewUtils.PrintError("Сотрудник не найден."); }
                    else if (ConsoleInput.Confirm($"Удалить сотрудника '{delEmp.Name}'? (y/n): "))
                    {
                        _repo.RemoveEmployee(delEmp, delComp);
                        ViewUtils.PrintMessage("Сотрудник удален.");
                    }
                    else ViewUtils.PrintMessage("Действие отменено.");
                    ViewUtils.WaitForKey();
                    break;
                case 5: return;
            }
        }
    }

    private void ViewData()
    {
        ViewUtils.PrintHeader("Просмотр данных");
        var companies = _repo.GetCompanies().ToList();
        Console.WriteLine($"Всего компаний: {companies.Count}");

        if (companies.Count == 0) ViewUtils.PrintMessage("Данных нет.");

        foreach (var c in companies)
        {
            ViewUtils.PrintCompanyInfo(c);
        }
        ViewUtils.WaitForKey();
    }

    private void ClearAllData()
    {
        ViewUtils.PrintHeader("Очистка всех данных");
        if (ConsoleInput.Confirm("Вы уверены, что хотите удалить ВСЕ данные? (y/n): "))
        {
            _repo.Context.Companies.Clear();
            ViewUtils.PrintMessage("Все данные успешно очищены.");
        }
        else
        {
            ViewUtils.PrintMessage("Действие отменено.");
        }
        ViewUtils.WaitForKey();
    }
}
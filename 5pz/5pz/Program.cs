using _5pz.Models;
using HashPassword;
using System;
using System.Collections.Generic;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace _5pz
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Employees employees = new Employees();
            Clients client = new Clients();
            UserAuthorization auth = new UserAuthorization();

            Console.Write("\nВведите почту пользователя: ");
            auth.Email = Console.ReadLine();

            Console.Write("\nВведите пароль: ");
            auth.HashPassword = HashPassword.Class1.hash(Console.ReadLine());
            
            try
            {
                var context = Helper.GetContext();

                Helper.CreateAutho(auth);

                context.Entry(auth).Reload();

                Console.WriteLine($"\nПользователь добавлен. ID авторизации: {auth.ID}");


                Console.WriteLine("\nВведите кого хотите добавить (1-Клиент/2-Сотрудник):");
                string role = Console.ReadLine();

                if (role == "1")
                {

                    Console.Write("\nВведите имя клиента: ");
                    client.FirstName = Console.ReadLine();


                    Console.Write("\nВведите фамилию клиента: ");
                    client.MiddleName = Console.ReadLine();

                    Console.Write("\nВведите отчество клиента: ");
                    var lastname = Console.ReadLine();
                    if (lastname == "")
                    {
                        client.LastName = null;
                    }
                    else
                    {
                        client.LastName = lastname;
                    }

                    Console.Write("\nВведите поткатный телефон: ");
                    client.Phone = Console.ReadLine();
                    
                    client.AutID = auth.ID;

                    Helper.CreateClient(client);
                    Console.WriteLine($"\nКлиент успешно добавлен. ID клиента: {client.ClientID}");
                }

                else if (role == "2")
                {
                    Console.Write("\nВведите имя сотрудника: ");
                    employees.FirstName = Console.ReadLine();

                    Console.Write("\nВведите фамилию сотрудника: ");
                    employees.LastName = Console.ReadLine();

                    Console.Write("\nВведите отчество сотрудника: ");
                    var lastname = Console.ReadLine();
                    if (lastname == "")
                    {
                        client.LastName = null;
                    }
                    else
                    {
                        client.LastName = lastname;
                    }

                    Console.Write("\nВведите должность ID: ");
                    string post = Console.ReadLine();
                    if (post == "")
                    {
                        employees.PositionID = null;
                    }
                    else
                    {
                        employees.PositionID = Convert.ToInt32(post);
                    }

                        Console.Write("\nВведите контактный телефон: ");
                    employees.ContactPhone = Console.ReadLine();

                    employees.AutID = auth.ID;

                    Helper.CreateEmployee(employees);
                    Console.WriteLine($"\nСотрудник успешно добавлен. ID сотрудника: {employees.EmployeeID}");
                }


            }
            catch (DbUpdateException dbEx)
            {
                Console.WriteLine($"Ошибка базы данных: {dbEx.Message}");

                // Получаем самое глубокое внутреннее исключение
                Exception inner = dbEx;
                while (inner.InnerException != null)
                {
                    inner = inner.InnerException;
                }
                Console.WriteLine($"Корневая ошибка: {inner.Message}");

                // Для SQL Server исключений
                if (inner is System.Data.SqlClient.SqlException sqlEx)
                {
                    Console.WriteLine($"Код ошибки SQL: {sqlEx.Number}");
                    Console.WriteLine($"Процедура: {sqlEx.Procedure}");
                    Console.WriteLine($"Номер строки: {sqlEx.LineNumber}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Общая ошибка: {ex.Message}");
                Console.WriteLine($"StackTrace: {ex.StackTrace}");
            }
        }
    }
}

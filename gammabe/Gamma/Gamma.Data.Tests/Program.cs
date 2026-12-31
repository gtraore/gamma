using Microsoft.Extensions.Configuration;
using System.IO;
using System.Reflection;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using Gamma.Data.Contexts;
using Microsoft.EntityFrameworkCore;
using Gamma.Data.Entities.Enums;
using System;
using System.Collections.Generic;

namespace Gamma.Data.Tests
{
    public class Program
    {
        static void Main(string[] args)
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location))
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

            IConfigurationRoot config = builder.Build();

            var gammaOptionsBuilder = new DbContextOptionsBuilder<GammaContext>();
            gammaOptionsBuilder.UseSqlServer(config.GetSection("ConnectionStrings")["GammaDatabase"]);
            var gammaContext = new GammaContext(gammaOptionsBuilder.Options);

            IApplicationUnitOfWork uow = new ApplicationUnitOfWork(gammaContext, config);

            var employee = new Employee
            {
                Access = EmployeeAccess.Administrator,
                User = new User
                {
                    Name = "User",
                    FirstName = "Collaborator",
                    Type = UserType.Employee,
                    Email = "gtraore@collaborator.ml",
                    PasswordHash = "Coll@bo2K21",
                    PasswordSalt = "Coll@bo2K21",
                    Status = UserStatus.Active,
                    CreationTime = DateTime.UtcNow
                }
            };

            employee = uow.EmployeeStore.CreateAsync(employee).Result;

            IEnumerable<Employee> employeeList = uow.EmployeeStore.AllAsync().Result;

            foreach (Employee emp in employeeList)
            {
                Console.WriteLine("Name {0}", emp.User.Name);
                Console.WriteLine("FirstName {0}", emp.User.FirstName);
                Console.WriteLine("Type {0}", emp.User.Type);
                Console.WriteLine("Email {0}", emp.User.Email);
                Console.WriteLine("Status {0}", emp.User.Status);
                Console.WriteLine("Access {0}", emp.Access);
                Console.WriteLine("-----------------------------------------------------------");
            }

            Console.ReadLine();
        }
    }
}

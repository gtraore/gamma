using Gamma.Data.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Gamma.Business.Contracts;
using Gamma.Data;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using Gamma.Data.Entities.Enums;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Gamma.Business.Models.DTO;

namespace Gamma.Business.Tests
{
    class Program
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

            GenerateData(uow);
            Console.ReadLine();
        }

        static void GenerateData(IApplicationUnitOfWork uow)
        {
            Console.WriteLine("Start GenerateData");

            CreateEmployee(uow);
            CreatePerson(uow);

            Console.WriteLine("End GenerateData");
        }

        static void CreateEmployee(IApplicationUnitOfWork uow)
        {
            IEmployeeManager em = new EmployeeManager(uow);

            var employee = new Employee
            {
                Access = EmployeeAccess.Administrator,
                User = new User
                {
                    Name = "User",
                    FirstName = "Collaborator",
                    Email = "gtraore@collaborator.ml"
                }
            };

            employee = em.CreateAsync(employee, "Coll@bo2K21").Result;

            var employeeList = em.GetEmployeeListAsync(-1, 0, new Dictionary<string, string>());

            foreach (Employee emp in employeeList.Results)
            {
                Console.WriteLine("Name {0}", emp.User.Name);
                Console.WriteLine("FirstName {0}", emp.User.FirstName);
                Console.WriteLine("Type {0}", emp.User.Type);
                Console.WriteLine("Email {0}", emp.User.Email);
                Console.WriteLine("Status {0}", emp.User.Status);
                Console.WriteLine("Access {0}", emp.Access);
                Console.WriteLine("-----------------------------------------------------------");
            }
        }

        static void CreatePerson(IApplicationUnitOfWork uow)
        {
            IPersonManager pm = new PersonManager(uow);

            var person = pm.RegisterAsync(new Models.Requests.RegisterPersonRequest
            {
                Person = new Person
                {
                    User = new User
                    {
                        Name = "Traoré",
                        FirstName = "Gaoussou",
                        Email = "tgaoussou@gmail.com",
                    },
                    BirthDate = new DateTime(1986, 4, 28),
                    Civility = "1"
                },
                Password = "Coll@bo2K21",
            }).Result;

            var personList = pm.GetPersonListAsync(-1, 0, new Dictionary<string, string>());

            foreach (PersonItem per in personList.Results)
            {
                Console.WriteLine("Civility {0}", per.Civility);
                Console.WriteLine("Name {0}", per.Name);
                Console.WriteLine("FirstName {0}", per.FirstName);
                Console.WriteLine("Email {0}", per.Email);
                Console.WriteLine("Status {0}", per.StatusName);
                Console.WriteLine("BirthDate {0}", per.BirthDate);
                Console.WriteLine("-----------------------------------------------------------");
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyApp.Models;

namespace CRUD_Database.DBOperation
{
    public class EmployeeRepository
    {
        public int AddEmployee(EmployeeModels model)
        {
            using(var context=new CRUDEmpEntities())
            {
                EmployeeTb emp = new EmployeeTb()
                {
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    Email = model.Email,
                    Code = model.Code


                };

                if(model.Address != null)
                {
                    emp.AddressTb = new AddressTb()
                    {

                        Details = model.Address.Details,
                        Country = model.Address.Country,
                        State = model.Address.State

                    };
                }
                context.EmployeeTb.Add(emp);
                context.SaveChanges();
                return emp.Id;

            }
        }


        public List<EmployeeModels> GetAllEmployees()
        {

            using (var context = new CRUDEmpEntities())
            {
                // Data From Employeetable
                // type of result is list of Employee
                // we need data in EmployeeModel

                var result = context.EmployeeTb.
                    Select(x => new EmployeeModels()
                    {
                        Id = x.Id,
                        AddressId = x.AddressId,
                        Code = x.Code,
                        Email = x.Email,
                        FirstName = x.FirstName,
                        LastName = x.LastName,
                        Address = new AddressModels()
                        {
                            Id = x.AddressTb.Id,
                            Details = x.AddressTb.Details,
                            State = x.AddressTb.State,
                            Country = x.AddressTb.Country
                        }
                    }).ToList();

                return result;
            }
        }

        public EmployeeModels GetEmployees(int id)
        {

            using (var context = new CRUDEmpEntities())
            {
                // Data From Employeetable
                // type of result is list of Employee
                // we need data in EmployeeModel

                var result = context.EmployeeTb.Where(x => x.Id == id).
                    Select(x => new EmployeeModels()
                    {
                        Id = x.Id,
                        AddressId = x.AddressId,
                        Code = x.Code,
                        Email = x.Email,
                        FirstName = x.FirstName,
                        LastName = x.LastName,
                        Address = new AddressModels()
                        {
                            Id = x.AddressTb.Id,
                            Details = x.AddressTb.Details,
                            State = x.AddressTb.State,
                            Country = x.AddressTb.Country
                        }
                    }).FirstOrDefault();

                return result;
            }
        }

        public bool UpdateEmployee(int id,EmployeeModels model)
        {
            using (var context = new CRUDEmpEntities())
            {
                // get record for update
                // get same data from record
                var employee = context.EmployeeTb.FirstOrDefault(x => x.Id == id);
                if (employee != null)
                {
                    employee.FirstName = model.FirstName;
                    employee.LastName = model.LastName;
                    employee.Email = model.Email;
                    employee.Code = model.Code;
                }
                // context.SaveChanges Return int
                context.SaveChanges();
                return true;

            }

        }

        public bool DeleteEmployee(int id)
        {
            using(var context=new CRUDEmpEntities())
            {
                // first get record
                // First hit to Database
                var employee=context.EmployeeTb.FirstOrDefault(x => x.Id == id);
                if(employee != null)
                {
                    context.EmployeeTb.Remove(employee);
                    // second hit to Database
                    context.SaveChanges();
                    return true;
                }
                return false;
            }
        }
    }
}

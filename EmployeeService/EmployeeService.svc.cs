using EmployeeService.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;


namespace EmployeeService
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "Service1" in code, svc and config file together.
    // NOTE: In order to launch WCF Test Client for testing this service, please select Service1.svc or Service1.svc.cs at the Solution Explorer and start debugging.
    public class Service1 : IEmployeeService
    {

        string connectionstring = "Server=(localdb)\\MSSQLLocalDB;Database=TestDB;Trusted_Connection=True;";
    

        public Employee GetEmployeeById(int id)
        {
            var employees = new List<Employee>();

            using (var connection = new SqlConnection(connectionstring))
            {
                connection.Open();

                using (var command = connection.CreateCommand())
                {
                    command.CommandText = "SELECT ID, Name, ManagerID, Enable FROM Employee";

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            employees.Add(new Employee
                            {
                                ID = (int)reader["ID"],
                                Name = reader["Name"].ToString(),
                                ManagerID = reader["ManagerID"] == DBNull.Value ? (int?)null : (int)reader["ManagerID"],
                                Enable = (bool)reader["Enable"],
                                Employees = new List<Employee>() 
                            });
                        }
                    }
                }
            }

            Employee root = null;

            foreach (var emp in employees)
            {
                if (emp.ID == id)
                    root = emp;

                if (emp.ManagerID != null)
                {
                    var manager = employees.FirstOrDefault(e => e.ID == emp.ManagerID.Value);

                    if (manager != null)
                    {
                        manager.Employees.Add(emp);
                    }
                }
            }
            return root;
        }

        public void EnableEmployee(int id, int enable)
        {
            bool newEnableEmp = enable == 1 ? false : true;

            using (var connection = new SqlConnection(connectionstring))
            {
                connection.Open();
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = "UPDATE Employee SET Enable=@Enable WHERE ID=@ID";
                    command.Parameters.AddWithValue("@Enable", newEnableEmp);
                    command.Parameters.AddWithValue("@ID", id);
                    command.ExecuteNonQuery();
                }
            }


        }

    }
}
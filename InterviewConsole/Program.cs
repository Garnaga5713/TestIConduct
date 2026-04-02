using InterviewConsole.EmployeeServiceRef;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Http;
using System.Net.Http;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;

namespace InterviewConsole
{
    class Program
    {
        static void Main(string[] args)
        {
            const string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=TestDB;Trusted_Connection=True;";

            DataTable dtEmployees = GetQueryResult("SELECT * FROM Employee", connectionString);

            foreach (DataRow row in dtEmployees.Rows)
            {
                Console.WriteLine($"ID: {row["ID"]}\nName: {row["Name"]}\nManagerID: {row["ManagerID"]}\nEnable: {row["Enable"]}\n");
            }

            var binding = new BasicHttpBinding();
            var endpoint = new EndpointAddress("http://localhost:64014/EmployeeService.svc");

            if (dtEmployees.Rows.Count > 0)
            {
                DataRow firstRow = dtEmployees.Rows[0];
                int employeeId = int.Parse(firstRow["ID"].ToString());
                bool enableCurrent = firstRow["Enable"] != DBNull.Value && (bool)firstRow["Enable"];
                int employeeEnableValue = enableCurrent ? 1 : 0; 

                EnableEmployee(employeeId, employeeEnableValue); 
            }
            


            dtEmployees = GetQueryResult("SELECT * FROM Employee", connectionString);

            Console.WriteLine("\nAfter update:\n");

            foreach (DataRow row in dtEmployees.Rows)
            {
                Console.WriteLine($"ID: {row["ID"]}\nName: {row["Name"]}\nManagerID: {row["ManagerID"]}\nEnable: {row["Enable"]}\n");
            }




            if (dtEmployees.Rows.Count > 0)
            {
                Console.WriteLine("\nTree:\n");

                foreach (DataRow row in dtEmployees.Rows)
                {
                    GetEmployeeById(Int32.Parse(row["ID"].ToString()));
                }

                
            }
        }
        static void EnableEmployee(int employeeId, int enableValue)
        {
             var client = new HttpClient();
            string url = $"http://localhost:64014/EmployeeService.svc/EnableEmployee?id={employeeId}";

            var content = new StringContent($"{{\"enable\":{enableValue}}}", Encoding.UTF8, "application/json");

            var response = client.PutAsync(url, content).GetAwaiter().GetResult();

            if (response.IsSuccessStatusCode)
            {
                Console.WriteLine($"Employee {employeeId} sucessfully update!");
            }
            else
            {
                string respContent = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                Console.WriteLine($"Error: {response.StatusCode} - {respContent}");
            }
        }
        private static DataTable GetQueryResult(string query, string connectionString)
        {
            var dt = new DataTable();

            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();

                using (var command = connection.CreateCommand())
                {
                    command.CommandText = query;

                    using (var adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(dt);
                    }
                }
            }

            return dt;
        }

        static void GetEmployeeById(int id)
        {
            var client = new HttpClient();

            string url = $"http://localhost:64014/EmployeeService.svc/GetEmployeeById?id={id}";

            var response = client.GetAsync(url).GetAwaiter().GetResult();

            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine($"Error: {response.StatusCode}");
                return;
            }

            string json = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();

            var employee = JsonConvert.DeserializeObject<Employee>(json);

            PrintEmployee(employee, 0);
        }
        static void PrintEmployee(Employee emp, int level)
        {
            if (emp == null) return;

            
            for (int i = 0; i < level; i++)
            {
                Console.Write("\t");
            }

            Console.WriteLine($" - Name:{emp.Name}  ID:{emp.ID} ManagerId:{emp.ManagerID}");

            if (emp.Employees != null)
            {
                foreach (var e in emp.Employees)
                {
                    PrintEmployee(e, level + 1);
                }
            }
        }


    }
}

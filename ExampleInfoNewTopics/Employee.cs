using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExampleInfoNewTopics
{

    [DbTable("tbl_Employee")]
    public class Employee
    {
        [DbColumn("EmployeeId",
       IsPrimaryKey = true,
       IsInsert = false,
       IsUpdate = false)]
        public int Id { get; set; }

        [DbColumn("EmployeeName")]
        public string Name { get; set; }

        [DbColumn("EmployeeAge")]
        public int Age { get; set; }

        [DbColumn("EmployeeCity")]
        public string City { get; set; }

        [DbColumn("Salary")]
        public decimal Salary { get; set; }

        // Ignore this property completely
        public string TempValue { get; set; }

    }
}

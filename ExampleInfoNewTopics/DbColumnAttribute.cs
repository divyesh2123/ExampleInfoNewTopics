using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExampleInfoNewTopics
{
    [AttributeUsage(AttributeTargets.Property)]
    public class DbColumnAttribute: Attribute
    {
        public string ColumnName { get; }

        public bool IsInsert { get; set; } = true;

        public bool IsUpdate { get; set; } = true;

        public bool IsPrimaryKey { get; set; } = false;
        
        public bool IsSelect { get; set; }  

        public DbColumnAttribute(string columnName)
        {
            ColumnName = columnName;
        }
    }
}

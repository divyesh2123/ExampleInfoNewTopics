using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExampleInfoNewTopics
{
    [AttributeUsage(AttributeTargets.Class)]
    public class DbTableAttribute: Attribute
    {
        public string TableName { get; }

        public DbTableAttribute(string tableName)
        {
            TableName = tableName;
        }
    }
}

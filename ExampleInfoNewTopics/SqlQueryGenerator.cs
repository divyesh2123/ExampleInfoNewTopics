using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ExampleInfoNewTopics
{
    static public class SqlQueryGenerator
    {
        public static string GenerateInsertQuery<T>(T obj)
        {
            Type type = typeof(T);

            PropertyInfo[] properties = type.GetProperties();

            string tableName = type.Name;

            string columns = string.Join(",",
                          properties.Select(p => p.Name));

            string values = string.Join(",",
                            properties.Select(p =>
                            {
                                object value = p.GetValue(obj);

                                if (value == null)
                                    return "NULL";

                                if (value is string || value is DateTime)
                                    return $"'{value}'";

                                return value.ToString();
                            }));

            return $"INSERT INTO {tableName} ({columns}) VALUES ({values})";


        }


        public static string GenerateInsert<T>(T obj)
        {
            Type type = typeof(T);

            // Read Table Attribute
            var tableAttribute = type.GetCustomAttribute<DbTableAttribute>();

            string tableName = tableAttribute?.TableName ?? type.Name;

            var columns = new List<string>();

            var values = new List<string>();

            foreach (PropertyInfo property in type.GetProperties())
            {
                var attribute = property.GetCustomAttribute<DbColumnAttribute>();

                if (attribute == null)
                    continue;

                if (!attribute.IsInsert)
                    continue;

                columns.Add(attribute.ColumnName);

                object value = property.GetValue(obj);

                if (value == null)
                    values.Add("NULL");
                else if (value is string || value is DateTime)
                    values.Add($"'{value}'");
                else
                    values.Add(value.ToString());
            }

            return $"INSERT INTO {tableName} ({string.Join(",", columns)}) VALUES ({string.Join(",", values)})";
        }



    }
 }

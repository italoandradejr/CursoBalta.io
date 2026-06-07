using Blog.Models;
using Blog.Repositories;
using Dapper.Contrib.Extensions;
using Microsoft.Data.SqlClient;
using System;

namespace Blog
{
    class Program
    {
        private const string CONNECTION_STRING = @"Server=NOTE-ITALO\MSSQLSERVER3;Database=blogdb;Integrated Security=SSPI;TrustServerCertificate=True;";
        static void Main(string[] args)
        {
            var connection = new SqlConnection(CONNECTION_STRING);
            connection.Open();

            ReadUserWithRoles(connection);
           
            connection.Close();
        }
        public static void ReadUserWithRoles(SqlConnection connection)
        {
            var repository = new UserRepository(connection);
            var items = repository.GetWithRoles();

            foreach (var item in items)
            {
                Console.WriteLine(item.Name);
                foreach(var role in item.Roles)
                {
                    Console.WriteLine($" - {role.Name}");
                }
            }
        }

    

        public static void ReadRoles(SqlConnection connection)
        {
            var repository = new Repository<Role>(connection);
            var items = repository.GetItem();

            foreach (var item in items)
            {
                Console.WriteLine(item.Name);
            }
        }


        public static void ReadTags(SqlConnection connection)
        {
            var repository = new Repository<Tag>(connection);
            var items = repository.GetItem();

            foreach (var item in items)
            {
                Console.WriteLine(item.Name);
            }
        }



    }
}
using consultaDados.Models;
using Dapper;
using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Net.Http.Headers;
using System.Threading;

namespace consultaDados
{
    class Program
    {
        static void Main(string[] args)
        {
            const string connectionString = @"Server=NOTE-ITALO\MSSQLSERVER3;Database=italodb;Integrated Security=SSPI;TrustServerCertificate=True;";

            using (var connection = new SqlConnection(connectionString))
            {
                //UpdateCategory(connection);
                //ListCategories(connection);
                //CreateManyCategory(connection);
                //CreateCategory(connection);
                //ExecuteProcedure(connection);
                //ExecuteProcedureCategory(connection);
                //ExecuteReadProcedure(connection);
                //ReadView(connection);
                //OntoOne(connection);
                //OneToMany(connection);
                //QueryMultiple(connection);
                //SelectIn(connection);
                Like(connection, "api");

            }
        }

        static void ListCategories(SqlConnection connection)
        {
            var categories = connection.Query<Category>("Select Id, Title, Url from Category");

            foreach (var item in categories)
            {
                Console.WriteLine($"{item.Id} - {item.Title} - {item.Url}");
            }
        }

        static void CreateCategory(SqlConnection connection)
        {
            var category = new Category();
            category.Id = Guid.NewGuid();
            category.Title = "Amazon AWS";
            category.Url = "amazon";
            category.Description = "Categoria destinada a serviços do aws";
            category.Order = 8;
            category.Summary = "AWS Cloud";
            category.Featured = false;

            var insertSql = @"Insert INTO 
                Category 
            VALUES (
                @Id, 
                @Title, 
                @Url, 
                @Summary, 
                @Order, 
                @Description, 
                @Featured)";

            connection.Execute(insertSql, new
            {
                category.Id,
                category.Title,
                category.Url,
                category.Summary,
                category.Order,
                category.Description,
                category.Featured
            });
        }

        static void UpdateCategory(SqlConnection connection)
        {
            var updateQuery = "Update Category set Title=@title Where Id=@id";
            var rows = connection.Execute(updateQuery, new
            {
                id = new Guid("AF3407AA-11AE-4621-A2EF-2028B85507C4"),
                title = "Frontend 2025"
            });
        }

        static void CreateManyCategory(SqlConnection connection)
        {
            var category = new Category();
            category.Id = Guid.NewGuid();
            category.Title = "Categoria nova";
            category.Url = "categoria-nova";
            category.Description = "Categoria nova";
            category.Order = 9;
            category.Summary = "AWS Cloud";
            category.Featured = false;

            var category2 = new Category();
            category2.Id = Guid.NewGuid();
            category2.Title = "Amazon AWS";
            category2.Url = "amazon";
            category2.Description = "Categoria destinada a serviços do aws";
            category2.Order = 10;
            category2.Summary = "Categoria";
            category2.Featured = true;

            var insertSql = @"Insert INTO 
                Category 
            VALUES (
                @Id, 
                @Title, 
                @Url, 
                @Summary, 
                @Order, 
                @Description, 
                @Featured)";

            var rows = connection.Execute(insertSql, new[]
            {
                new
                {
                category.Id,
                category.Title,
                category.Url,
                category.Summary,
                category.Order,
                category.Description,
                category.Featured
                },

                new
                {
                category2.Id,
                category2.Title,
                category2.Url,
                category2.Summary,
                category2.Order,
                category2.Description,
                category2.Featured
                }
            });
            Console.WriteLine($"{rows} linhas inseridas");
        }

        static void ExecuteProcedure(SqlConnection connection)
        {
            var sqlProcedure = "spDeleteStudent";
            var pars = new { StudentId = "BFB6FF6E-38D7-46DF-B4D3-97EED2C242E6" };
            var affectedRows = connection.Execute(sqlProcedure, pars, commandType: CommandType.StoredProcedure);

            Console.WriteLine($"{affectedRows} linhas aferadas");
        }

        static void ExecuteProcedureCategory(SqlConnection connection)
        {
            var sqlProcedureCategory = "spDeleteCategory";
            var parsCategory = new { CategoryId = "34EA2C69-BA82-491F-A607-A3D1ADC88079" };
            connection.Execute(sqlProcedureCategory, parsCategory, commandType: CommandType.StoredProcedure);
        }

        static void ExecuteReadProcedure(SqlConnection connection)
        {
            var sqlProcedureCategory = "spGetCoursesByCategory";
            var parsCategory = new { CategoryId = "09CE0B7B-CFCA-497B-92C0-3290AD9D5142" };
            var coursesItems = connection.Query<Category>(sqlProcedureCategory, parsCategory, commandType: CommandType.StoredProcedure);

            foreach (var item in coursesItems)
            {
                Console.WriteLine(item.Id);
            }
        }

        static void ReadView(SqlConnection connection)
        {
            var sql = "select * from vwCourses";
            var courses = connection.Query(sql);

            foreach (var item in courses)
            {
                Console.WriteLine($"{item.Id} - {item.Title}");
            }
        }

        static void OntoOne(SqlConnection connection)
        {
            var sql = @"select * from CareerItem inner join Course on CareerItem.CourseId = Course.Id";
            var items = connection.Query<CareerItem, Course, CareerItem>(sql,
                (careerItem, course) =>
                {
                    careerItem.course = course;
                    return careerItem;
                }, splitOn: "Id");

            foreach (var item in items)
            {
                Console.WriteLine($"{item.Title} - Curso: {item.course.Title}");
            }
        }


        static void OneToMany(SqlConnection connection)
        {
            var sql = @"
                SELECT 
                    [Career].[Id],
                    [Career].[Title],
                    [CareerItem].[CareerId],
                    [CareerItem].[Title]
                FROM 
                    [Career] 
                INNER JOIN 
                    [CareerItem] ON [CareerItem].[CareerId] = [Career].[Id]
                ORDER BY
                    [Career].[Title]";

            var careers = new List<Career>();
            var items = connection.Query<Career, CareerItem, Career>(
                sql,
                (career, careerItem) =>
                {
                    var car = careers.Where(x => x.Id == career.Id).FirstOrDefault();
                    if (car == null)
                    {
                        car = career;
                        car.Items.Add(careerItem);
                        careers.Add(car);
                    }
                    else
                    {
                        car.Items.Add(careerItem);
                    }

                    return career;
                }, splitOn: "CareerId");

            foreach (var career in careers)
            {
                Console.WriteLine($"{career.Title}");
                foreach (var item in career.Items)
                {
                    Console.WriteLine($" - {item.Title}");
                }
            }
        }


        static void QueryMultiple(SqlConnection connection)
        {
            var query = "select * from Category; select * from course";

            using (var multi = connection.QueryMultiple(query))
            {
                var categories = multi.Read<Category>();
                var courses = multi.Read<Course>();


                foreach (var item in categories)
                {
                    Console.WriteLine(item.Title);
                }

                foreach (var item in courses)
                {
                    Console.WriteLine(item.Title);
                }
            }
        }

        static void SelectIn(SqlConnection connection)
        {
            var query = @"select * from Career where Id IN @Id";

            var items = connection.Query<Career>(query, new
            {
                Id = new[]
                {
                    "01AE8A85-B4E8-4194-A0F1-1C6190AF54CB",
                    "4327AC7E-963B-4893-9F31-9A3B28A4E72B"
                }
            });

            foreach (var item in items)
            {
                Console.WriteLine(item.Title);
            }
        }

        static void Like(SqlConnection connection, string term)
        {
            var query = @"select * from Course where Title LIKE @exp";

            var items = connection.Query<Course>(query, new
            {
                exp = $"%{term}%"
            });

            foreach (var item in items)
            {
                Console.WriteLine(item.Title);
            }
        }
    }
}
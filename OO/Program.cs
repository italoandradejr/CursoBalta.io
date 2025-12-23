using System.ComponentModel;
using System.Diagnostics.Tracing;
using System;
using OO.ContentContext;
using OO.SubscripitionContext;

namespace OO
{
    class Program
    {
        static void Main(string[] args)
        {
           var articles = new List<Article>();
           articles.Add(new Article("Artigo sobre OOP", "Orientação -oblejto"));
           articles.Add(new Article("Artigo sobre C#", "csharp"));
           articles.Add(new Article("Artigo sobre .NET", "dotnet"));

        //    foreach(var article in articles)
        //     {
        //         Console.WriteLine(article.Id);
        //         Console.WriteLine(article.Title);
        //         Console.WriteLine(article.Url);
        //     }

            var courses = new List<Course>();
            var courseOOP = new Course("Fundamentos OOP", "fundamentos-oop");
            var courseCSharp = new Course("Fundamentos C#", "fundamentos-CSharp");
            var courseAspNet = new Course("Fundamentos ASP.NET", "fundamentos-asp.net");              


            courses.Add(courseOOP);
            courses.Add(courseCSharp);
            courses.Add(courseAspNet);
            
            var careers = new List<Career>();
            var careerDotNet = new Career("Especialista .NET", "especialista-dotnet");
            var careerItem = new CareerItem(1,"Comece por aqui", "", null);
            var careerItem3 = new CareerItem(3,"Aprenda .NET", "", courseAspNet);
            var careerItem2= new CareerItem(2,"Aprenda OOP", "", courseOOP);
            careerDotNet.Items.Add(careerItem);
            careerDotNet.Items.Add(careerItem3);
            careerDotNet.Items.Add(careerItem2);
            careers.Add(careerDotNet);

            foreach (var career in careers)
            {
                Console.WriteLine(career.Title);
                foreach(var item in career.Items.OrderBy(x=> x.Order))
                {
                    Console.WriteLine($"{item.Order} - {item.Title}");
                    Console.WriteLine(item.Course?.Title);
                    Console.WriteLine(item.Course?.Level);
                }
            }

            var payPal = new PayPalSubscription();
            var student = new Student();

            student.CreateSubscription(payPal);
        }
    }
}
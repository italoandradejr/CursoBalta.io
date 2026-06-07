using BlogEntity.Data;
using BlogEntity.Models;
using System;


namespace BlogEntity
{
    class program
    {
        static void Main(string[] args)
        {
            using (var context = new BlogDataContext())
            {
                //var tag = new Tag { Name = "ASP.NET_2", Slug = "aspnet_2" };
                //context.Tags.Add(tag);
                //context.SaveChanges();

                //var tag = context.Tags.FirstOrDefault(x => x.Id == 3);
                //tag.Name = ".NET";
                //tag.Slug = "dotnet";


                //context.Update(tag);
                //context.SaveChanges();

                //context.Remove(tag);
                //context.SaveChanges();

                //var tags = context.Tags.ToList();
                //foreach (var tag in tags)
                //{
                //    Console.WriteLine(tag.Name);
                //}


                

            }
        }
    }
}
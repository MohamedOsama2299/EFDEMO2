using EFDEMO2.Contexts;
using EFDEMO2.Entites;
using System;

namespace EFDEMO2
{
    internal class Program
    {
        static void Main(string[] args)
        {


            //EF Core :ORM in .NET
            //ORM
            //1.Mapping
            //Code First [Generate Table Per Class]
            //DB First [Generate Class Per Table]
            //2. L2E [C# Code (LINQ)--->EF Core -->SQL DB]

            //3.Ways Generate
            //1.TPC [Table Per Class]
            //2.TPH [Table Per Hierarchy]
            //3.TPCC [Table Per Concrete Class]
            #region Create-Insert
            //AppDbContext Context = new AppDbContext();
            ////try {/*code*/ }
            //finally { Context.Dispose(); }

            //using (AppDbContext context = new AppDbContext()) 
            //{

            //  //}
            //  using AppDbContext context = new AppDbContext();
            //  var employee = new Employee
            //  {
            //      Name = "Mohamed",
            //      Salary=5000,
            //      Address="Ciro",
            //      Age=21
            //  };
            //  Console.WriteLine(context.Entry(employee).State); //Detached
            //  ////context.Employees.Add(employee);
            //  context.Add(employee);
            //  Console.WriteLine( context.Entry(employee).State); //Adde
            //var result=  context.SaveChanges();
            //  Console.WriteLine(context.Entry(employee).State);  //un changed
            //  Console.WriteLine(result); 
            #endregion

            #region /Read --select

            ///Read --select
            //  using AppDbContext context = new AppDbContext();
            //   ////var result=  context.Employees.Where(P=>P.Id == 1).FirstOrDefault();
            //   //var result=  context.Employees.FirstOrDefault(P => P.Id == 1);
            //   //  Console.WriteLine(result?.Id);
            //   //  Console.WriteLine(result?.Name);

            //var result=   context.Employees.Select(E=>E.Name);
            //   foreach (var item in result)
            //   {
            //       Console.WriteLine(item);
            //   } 
            #endregion

            #region Update 

            //Update 
            //using AppDbContext context = new AppDbContext();
            //var result = context.Employees.FirstOrDefault(P => P.Id == 1);
            //result.Name = "Ahmed";
            //context.SaveChanges(); 
            #endregion

            //Operatins 

            using AppDbContext context = new AppDbContext();
            var result = context.Employees.FirstOrDefault(P => P.Id == 1);
            context.Remove(result);
            context.SaveChanges();
        }
    }
}

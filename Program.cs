using SchoolSystem.Models;
using SchoolSystem;

using (var context = new SchoolContext())
{
    context.Departments.Add(new Department { Name = "CS", HiringDate = DateTime.Now });
    context.SaveChanges();

    Console.WriteLine("Database Created and Department Inserted!");
}

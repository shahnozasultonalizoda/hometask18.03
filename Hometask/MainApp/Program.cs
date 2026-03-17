using Domain.Models;
using Infrastructure.Services;

var student = new Student()
{
    Id = 1,
    FirstName = "Shahrom",
    LastName = "Sultonalizoda",
    BirthDate = new DateTime(2002,09,23),
    Address = "elkwnfr"
};

var student1 = new Student()
{
    Id = 2,
    FirstName = "Shahnoza",
    LastName = "Sultonalizoda",
    BirthDate = new DateTime(2004,11,12),
    Address = "elkwnfr"
};

var student2 = new Student()
{
    Id = 3,
    FirstName = "Surush",
    LastName = "Sultonalizoda",
    BirthDate = new DateTime(2007,02,15),
    Address = "elkwnfr"
};

var stdService = new StudentService();
stdService.AddStudent(student);
stdService.AddStudent(student1);
stdService.AddStudent(student2);

foreach (var item in stdService.GetStudents())
{
    System.Console.WriteLine($"{item.Id}. {item.FirstName} {item.LastName} {item.Address} ");
}

System.Console.WriteLine();

stdService.UpdateStudent(student1);
{
    student1.Address = "ekfnqwrjvdvrwfg";
}

foreach (var item in stdService.GetStudents())
{
    System.Console.WriteLine($"{item.Id}. {item.FirstName} {item.LastName} {item.Address} ");
}

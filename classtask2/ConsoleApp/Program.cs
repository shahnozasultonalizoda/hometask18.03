using Domain.Model;
using Infrastructure.Services;

var std = new Student()
{
    Id = 1,
    Name = "Surush",
    Age = 19
};

var std1 = new Student()
{
    Id = 2,
    Name = "Shahrom",
    Age = 23
};

var std2 = new Student()
{
    Id = 3,
    Name = "Shahnoza",
    Age = 21
};

var stdService = new StudentService();
stdService.CreateStudent(std);
stdService.CreateStudent(std1);
stdService.CreateStudent(std2);

foreach(var item in stdService.GetStudents())
{
    System.Console.WriteLine($"{item.Id}. {item.Name} {item.Age}");
}

System.Console.WriteLine();
stdService.UpdateStudent(std);
{
    std.Name = "ekwl";
    std.Age = 23;
}
stdService.DeleteStudent(3);

foreach(var item in stdService.GetStudents())
{
    System.Console.WriteLine($"{item.Id}. {item.Name} {item.Age}");
}
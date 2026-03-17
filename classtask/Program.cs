using classtask;
var people = new Person[3];
people[0] = new Person();

Console.Write("Person : ");
people[0].Id = Convert.ToInt32(Console.ReadLine());
System.Console.Write("Name : ");
people[0].Name = Console.ReadLine();
System.Console.WriteLine("Surname");
people[0].Surname = Console.ReadLine();
System.Console.Write("Age : ");
people[0].Age = Convert.ToInt32(Console.ReadLine());


people[1] = new Person();

Console.Write("Person : ");
people[1].Id = Convert.ToInt32(Console.ReadLine());
System.Console.Write("Name : ");
people[1].Name = Console.ReadLine();
System.Console.WriteLine("Surname");
people[1].Surname = Console.ReadLine();
System.Console.Write("Age : ");
people[1].Age = Convert.ToInt32(Console.ReadLine());


people[2] = new Person();

Console.Write("Person : ");
people[2].Id = Convert.ToInt32(Console.ReadLine());
System.Console.Write("Name : ");
people[2].Name = Console.ReadLine();
System.Console.WriteLine("Surname");
people[2].Surname = Console.ReadLine();
System.Console.Write("Age : ");
people[2].Age = Convert.ToInt32(Console.ReadLine());


foreach (var item in people)
{
    item.GetInfo();
}



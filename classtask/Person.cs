namespace classtask;

public class Person
{
    public int Id {get; set;}
    public string Name {get; set;} ="";
    public string Surname {get; set;} ="";
    public int Age {get; set;}

    public void GetInfo()
    {
        System.Console.WriteLine($"{Id}. Hello! My name is {Name} {Surname}");
    }
}

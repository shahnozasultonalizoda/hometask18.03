using Domain.Model;

namespace Infrastructure.Services;

public class StudentService
{
    public List<Student> students = [];

    public void CreateStudent(Student student)
    {
        students.Add(student);
    }

    public List<Student> GetStudents()
    {
        return students;
    }

    public void UpdateStudent(Student student)
    {
        foreach (var item in students)
        {
            if(item.Id == student.Id)
            {
                item.Name = student.Name;
                item.Age = student.Age;
            }
        }
    }

    public void DeleteStudent(int id)
    {
        students.RemoveAll(rem => rem.Id == id);
    }

}

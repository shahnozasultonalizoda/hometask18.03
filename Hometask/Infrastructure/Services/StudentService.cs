using Domain.Models;

namespace Infrastructure.Services;

public class StudentService
{
    public List<Student> students = [];
    public List<Student> GetStudents()
    {
        return students;
    }

    public void AddStudent(Student student)
    {
        students.Add(student);
    }

    public void UpdateStudent(Student student)
    {
        foreach (var item in students)
        {
            if(item.Id == student.Id)
            {
                item.FirstName = student.FirstName;
                item.LastName = student.LastName;
                item.BirthDate = student.BirthDate;
                item.Address = student.Address;
            }
        }
    }

    public void Delete(int id)
    {
        students.RemoveAll(rem => rem.Id == id);
    }
}

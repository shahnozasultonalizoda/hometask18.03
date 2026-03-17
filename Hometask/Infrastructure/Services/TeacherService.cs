using Domain.Models;

namespace Infrastructure.Services;

public class TeacherService
{
    public List<Teacher> teachers = [];
    public List<Teacher> GetTeachers()
    {
        return teachers;
    }

    public void AddTeacher(Teacher teacher)
    {
        teachers.Add(teacher);
    }

    public void UpdateTeacher(Teacher teacher)
    {
        foreach (var item in teachers)
        {
            if(item.Id == teacher.Id)
            {
                item.Firstname = teacher.Firstname;
                item.Lastname = teacher.Lastname;
                item.Position = teacher.Position;
                item.ExperienceAmount = teacher.ExperienceAmount;
            }
        }
    }

    public void Delete(int id)
    {
        teachers.RemoveAll(rem => rem.Id == id);
    }
}

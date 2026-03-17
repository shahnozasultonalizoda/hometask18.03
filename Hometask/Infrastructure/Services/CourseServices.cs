using Domain.Models;

namespace Infrastructure.Services;

public class CourseServices
{
    public List<Course> courses = [];
    public List<Course> GetCourses()
    {
        return courses;
    }

    public void AddCourse(Course course)
    {
        courses.Add(course);
    }

    public void UpdateCourse(Course course)
    {
        foreach (var item in courses)
        {
            if(item.Id == course.Id)
            {
                item.Title = course.Title;
                item.Description = course.Description;
                item.Fee = course.Fee;
                item.HasDiscount = course.HasDiscount;
            }
        }
    }

    public void Delete(int id)
    {
        courses.RemoveAll(rem => rem.Id == id);
    }
}

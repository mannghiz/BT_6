using System.Collections.Generic;
using System.Data.Entity.Migrations; // Để dùng hàm AddOrUpdate
using System.Linq;
using Dal; // Gọi project Dal

namespace Bus
{
    public class StudentService
    {
        public List<Student> GetAll()
        {
            Model1 context = new Model1();
            // SỬA: .Students -> .Student (Bỏ chữ 's' cuối)
            return context.Student.ToList();
        }

        public List<Student> GetAllHasNoMajor()
        {
            Model1 context = new Model1();
            // SỬA: .Students -> .Student
            return context.Student.Where(p => p.MajorID == null).ToList();
        }

        public Student FindById(string studentId)
        {
            Model1 context = new Model1();
            // SỬA: .Students -> .Student
            return context.Student.FirstOrDefault(p => p.StudentID == studentId);
        }

        public void InsertUpdate(Student s)
        {
            Model1 context = new Model1();
            // SỬA: .Students -> .Student
            context.Student.AddOrUpdate(s);
            context.SaveChanges();
        }

        public void DeleteById(string studentId)
        {
            Model1 context = new Model1();
            // SỬA: .Students -> .Student
            var s = context.Student.FirstOrDefault(p => p.StudentID == studentId);
            if (s != null)
            {
                context.Student.Remove(s);
                context.SaveChanges();
            }
        }
    }
}
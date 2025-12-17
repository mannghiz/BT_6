using System.Collections.Generic;
using System.Linq;
using Dal; // Gọi project Dal

namespace Bus
{
    public class FacultyService
    {
        public List<Faculty> GetAll()
        {
            // SỬA LỖI 1: Đổi StudentModel -> Model1
            Model1 context = new Model1();

            // SỬA LỖI 2: Đổi .Faculties -> .Faculty (số ít)
            return context.Faculty.ToList();
        }
    }
}
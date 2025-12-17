using System.Collections.Generic;
using System.Linq;
using Dal; // Kết nối tới tầng DAL

namespace Bus
{
    public class MajorService
    {
        // Hàm lấy danh sách Chuyên ngành dựa theo Mã Khoa
        public List<Major> GetAllByFaculty(int facultyID)
        {
            // Lưu ý: Tên class kết nối CSDL của bạn là Model1 (theo hình ảnh)
            Model1 context = new Model1();

            // Lọc ra những chuyên ngành thuộc khoa được chọn
            return context.Major.Where(p => p.FacultyID == facultyID).ToList();
        }
    }
}
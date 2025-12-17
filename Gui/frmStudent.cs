using Bus;
using Dal;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Gui
{
    public partial class frmStudent : Form
    {
        // Khai báo Service
        private readonly StudentService studentService = new StudentService();
        private readonly FacultyService facultyService = new FacultyService();

        // Biến lưu đường dẫn ảnh tạm thời
        private string selectedAvatarPath = "";

        public frmStudent()
        {
            InitializeComponent();
        }

        private void frmStudent_Load(object sender, EventArgs e)
        {
            try
            {
                setGridViewStyle(dgvStudent);
                var listFacultys = facultyService.GetAll();
                FillFalcultyCombobox(listFacultys);
                var listStudents = studentService.GetAll();
                BindGrid(listStudents);
                chkUnregisterMajor.Checked = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load dữ liệu: " + ex.Message);
            }
        }

        // --- CÁC HÀM HỖ TRỢ ---
        private void FillFalcultyCombobox(List<Faculty> listFacultys)
        {
            this.cmbFaculty.DataSource = listFacultys;
            this.cmbFaculty.DisplayMember = "FacultyName";
            this.cmbFaculty.ValueMember = "FacultyID";
        }

        private void BindGrid(List<Student> listStudent)
        {
            dgvStudent.Rows.Clear();
            foreach (var item in listStudent)
            {
                int index = dgvStudent.Rows.Add();
                dgvStudent.Rows[index].Cells[0].Value = item.StudentID;
                dgvStudent.Rows[index].Cells[1].Value = item.FullName;

                if (item.Faculty != null)
                    dgvStudent.Rows[index].Cells[2].Value = item.Faculty.FacultyName;

                dgvStudent.Rows[index].Cells[3].Value = item.AverageScore;

                if (item.Major != null)
                    dgvStudent.Rows[index].Cells[4].Value = item.Major.Name;

                // Lưu tên ảnh vào Tag
                dgvStudent.Rows[index].Tag = item.Avatar;
            }
        }

        private void ShowAvatar(string ImageName)
        {
            if (string.IsNullOrEmpty(ImageName))
            {
                picAvatar.Image = null;
            }
            else
            {
                string imagesFolder = Path.Combine(Application.StartupPath, "Images");
                string imagePath = Path.Combine(imagesFolder, ImageName);
                if (File.Exists(imagePath))
                {
                    picAvatar.Image = Image.FromFile(imagePath);
                    picAvatar.Refresh();
                }
                else
                {
                    picAvatar.Image = null;
                }
            }
        }

        public void setGridViewStyle(DataGridView dgview)
        {
            dgview.BorderStyle = BorderStyle.None;
            dgview.DefaultCellStyle.SelectionBackColor = Color.DarkTurquoise;
            dgview.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgview.BackgroundColor = Color.White;
            dgview.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        // --- CÁC SỰ KIỆN (ĐÚNG TÊN VỚI DESIGNER) ---

        // 1. Sự kiện nút Upload ảnh
        private void btnUploadImage_Click(object sender, EventArgs e)
        {
            OpenFileDialog open = new OpenFileDialog();
            open.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
            if (open.ShowDialog() == DialogResult.OK)
            {
                selectedAvatarPath = open.FileName;
                picAvatar.Image = Image.FromFile(selectedAvatarPath);
            }
        }

        // 2. Sự kiện Click vào ảnh
        private void picAvatar_Click(object sender, EventArgs e)
        {
            btnUploadImage_Click(sender, e);
        }

        // 3. Sự kiện Thêm / Sửa
        private void btnAddUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtStudentID.Text) || string.IsNullOrEmpty(txtFullName.Text))
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                    return;
                }

                if (cmbFaculty.SelectedValue == null)
                {
                    MessageBox.Show("Vui lòng chọn Khoa!");
                    return;
                }

                Student s = new Student();
                s.StudentID = txtStudentID.Text;
                s.FullName = txtFullName.Text;
                if (double.TryParse(txtAverageScore.Text, out double score))
                    s.AverageScore = score;
                s.FacultyID = (int)cmbFaculty.SelectedValue;

                // Xử lý ảnh
                if (!string.IsNullOrEmpty(selectedAvatarPath))
                {
                    string imagesFolder = Path.Combine(Application.StartupPath, "Images");
                    if (!Directory.Exists(imagesFolder)) Directory.CreateDirectory(imagesFolder);

                    string ext = Path.GetExtension(selectedAvatarPath);
                    string fileName = s.StudentID + ext;
                    string destPath = Path.Combine(imagesFolder, fileName);

                    File.Copy(selectedAvatarPath, destPath, true);
                    s.Avatar = fileName;
                }
                else
                {
                    var oldStudent = studentService.FindById(s.StudentID);
                    if (oldStudent != null) s.Avatar = oldStudent.Avatar;
                }

                studentService.InsertUpdate(s);
                MessageBox.Show("Lưu thành công!");
                BindGrid(studentService.GetAll());
                selectedAvatarPath = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        // 4. Sự kiện Xóa
        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                string studentID = txtStudentID.Text;
                var student = studentService.FindById(studentID);
                if (student == null)
                {
                    MessageBox.Show("Không tìm thấy sinh viên!");
                    return;
                }

                if (MessageBox.Show("Bạn có chắc muốn xóa?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    studentService.DeleteById(studentID);
                    MessageBox.Show("Xóa thành công!");
                    BindGrid(studentService.GetAll());

                    if (!string.IsNullOrEmpty(student.Avatar))
                    {
                        string imagePath = Path.Combine(Application.StartupPath, "Images", student.Avatar);
                        if (File.Exists(imagePath))
                        {
                            try { File.Delete(imagePath); } catch { }
                        }
                    }

                    // Reset form
                    txtStudentID.Text = "";
                    txtFullName.Text = "";
                    txtAverageScore.Text = "";
                    picAvatar.Image = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa: " + ex.Message);
            }
        }

        // 5. Sự kiện Click GridView
        private void dgvStudent_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvStudent.Rows[e.RowIndex];
                txtStudentID.Text = row.Cells[0].Value.ToString();
                txtFullName.Text = row.Cells[1].Value.ToString();
                txtAverageScore.Text = row.Cells[3].Value.ToString();

                string facultyName = row.Cells[2].Value?.ToString();
                int index = cmbFaculty.FindStringExact(facultyName);
                if (index != -1) cmbFaculty.SelectedIndex = index;

                var studentID = txtStudentID.Text;
                var student = studentService.FindById(studentID);
                if (student != null)
                {
                    ShowAvatar(student.Avatar);
                }
            }
        }

        // 6. Sự kiện Checkbox Lọc
        private void chkUnregisterMajor_CheckedChanged(object sender, EventArgs e)
        {
            var listStudents = new List<Student>();
            if (this.chkUnregisterMajor.Checked)
                listStudents = studentService.GetAllHasNoMajor();
            else
                listStudents = studentService.GetAll();

            BindGrid(listStudents);
        }
    }
}
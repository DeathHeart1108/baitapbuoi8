using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Windows.Forms;
using baitapbuoi8.Models;

namespace baitapbuoi8
{
    public partial class Form1 : Form
    {
        private SchoolContext context;
        private BindingSource bindingSource;

        public Form1()
        {
            InitializeComponent();
            context = new SchoolContext();
            bindingSource = new BindingSource();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // 1. Khởi tạo danh sách Major (Phải khớp với dữ liệu trong SQL)
            cmbMajor.Items.Clear();
            cmbMajor.Items.AddRange(new string[] {
                "Công nghệ thông tin",
                "Kế toán",
                "Quản trị kinh doanh",
                "Ngôn ngữ Anh",
                "Marketing",
                "Thiết kế đồ họa",
                "Kỹ thuật phần mềm",
                "Luật kinh tế",
                "Logistics"
            });

            // 2. Tải dữ liệu từ DB
            LoadData();

            // 3. Thiết lập DataBinding
            // Sử dụng "Text" cho ComboBox để tránh mất dữ liệu khi Next/Prev
            txtFullName.DataBindings.Add("Text", bindingSource, "FullName", true, DataSourceUpdateMode.OnValidation);
            txtAge.DataBindings.Add("Text", bindingSource, "Age", true, DataSourceUpdateMode.OnValidation);
            cmbMajor.DataBindings.Add("Text", bindingSource, "Major", true, DataSourceUpdateMode.OnValidation);

            // 4. Gán nguồn dữ liệu cho DataGridView
            dgvStudents.DataSource = bindingSource;
        }

        private void LoadData()
        {
            try
            {
                // Load dữ liệu từ Database vào Local
                context.Students.Load();
                bindingSource.DataSource = context.Students.Local.ToBindingList();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtFullName.Text))
                {
                    MessageBox.Show("Vui lòng nhập tên!");
                    return;
                }

                var student = new Student
                {
                    FullName = txtFullName.Text.Trim(),
                    Age = int.TryParse(txtAge.Text, out int age) ? age : 0,
                    Major = cmbMajor.Text // Lấy text trực tiếp từ ComboBox
                };

                context.Students.Add(student);
                context.SaveChanges();

                MessageBox.Show("Thêm thành công!");
                bindingSource.MoveLast(); // Di chuyển đến dòng cuối vừa thêm
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm: " + ex.InnerException?.Message ?? ex.Message);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (bindingSource.Current == null) return;

            try
            {
                var student = (Student)bindingSource.Current;
                student.FullName = txtFullName.Text.Trim();
                student.Age = int.Parse(txtAge.Text);
                student.Major = cmbMajor.Text;

                context.SaveChanges();
                dgvStudents.Refresh();
                MessageBox.Show("Cập nhật thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi sửa: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var student = bindingSource.Current as Student;
            if (student == null) return;

            if (MessageBox.Show($"Bạn có chắc muốn xóa sinh viên {student.FullName}?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    context.Students.Remove(student);
                    context.SaveChanges();
                    MessageBox.Show("Xóa thành công!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa: " + ex.Message);
                }
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            bindingSource.MoveNext();
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            bindingSource.MovePrevious();
        }
    }
}
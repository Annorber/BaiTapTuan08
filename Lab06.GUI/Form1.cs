using System;
using System.Windows.Forms;
using Lab06.BLL;
using Lab06.DAL.Models;
using System.Collections.Generic;
using Lab06.DAL;

namespace Lab06.GUI
{
    public partial class Form1 : Form
    {
        private readonly StudentService studentService = new StudentService();
        
        // 1. Khai báo BindingSource để làm trung gian điều hướng
        private BindingSource bs = new BindingSource(); 

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Cài đặt ComboBox
            cmbMajor.Items.Add("CNTT");
            cmbMajor.Items.Add("Ngôn Ngữ Anh");
            cmbMajor.Items.Add("Quản Trị Kinh Doanh");
            cmbMajor.Items.Add("Marketing");
            cmbMajor.SelectedIndex = 0;

            // Cài đặt DataGridView
            dgvStudent.SelectionMode = DataGridViewSelectionMode.FullRowSelect; // Chọn cả dòng
            
            LoadData();
            
            // 2. Liên kết BindingSource với DataGridView
            dgvStudent.DataSource = bs;
            
            // 3. Binding dữ liệu từ BindingSource vào TextBox (Để khi nhấn Next/Prev thì Textbox tự nhảy theo)
            BindControls();
        }

        private void LoadData()
        {
            // Gán dữ liệu vào BindingSource thay vì gán trực tiếp vào Grid
            bs.DataSource = studentService.GetAll();
            
            // Ẩn cột ID
            if (dgvStudent.Columns["StudentId"] != null)
                dgvStudent.Columns["StudentId"].Visible = false;
        }

        private void BindControls()
        {
            // Xóa binding cũ để tránh lỗi khi reload
            txtName.DataBindings.Clear();
            txtAge.DataBindings.Clear();
            cmbMajor.DataBindings.Clear();

            // Binding 2 chiều: Dữ liệu Grid thay đổi <-> TextBox thay đổi
            txtName.DataBindings.Add("Text", bs, "FullName", true, DataSourceUpdateMode.OnPropertyChanged);
            txtAge.DataBindings.Add("Text", bs, "Age", true, DataSourceUpdateMode.OnPropertyChanged);
            cmbMajor.DataBindings.Add("Text", bs, "Major", true, DataSourceUpdateMode.OnPropertyChanged);
        }

        // --- NÚT THÊM ---
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                Student s = new Student();
                s.FullName = txtName.Text;
                s.Age = int.Parse(txtAge.Text);
                s.Major = cmbMajor.Text;

                studentService.Add(s);
                LoadData(); // Load lại để cập nhật danh sách
                
                // Di chuyển con trỏ đến dòng cuối cùng vừa thêm
                bs.MoveLast();
                MessageBox.Show("Thêm thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        // --- NÚT SỬA ---
        private void btnEdit_Click(object sender, EventArgs e)
        {
            // Lấy sinh viên đang chọn từ BindingSource
            if (bs.Current is Student currentStudent)
            {
                // Cập nhật thông tin từ TextBox vào đối tượng
                currentStudent.FullName = txtName.Text;
                currentStudent.Age = int.Parse(txtAge.Text);
                currentStudent.Major = cmbMajor.Text;

                // Gọi Service để update xuống DB (Code First)
                studentService.Update(currentStudent);// Hàm Update bạn đã viết trong BLL
                
                LoadData();
                MessageBox.Show("Sửa thành công!");
            }
        }

        // --- NÚT XÓA ---
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (bs.Current is Student currentStudent)
            {
                var result = MessageBox.Show("Bạn có chắc muốn xóa?", "Cảnh báo", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    studentService.Delete(currentStudent.StudentId);
                    LoadData();
                    MessageBox.Show("Xóa thành công!");
                }
            }
        }

        // --- CÁC NÚT ĐIỀU HƯỚNG ---
        private void btnPrev_Click(object sender, EventArgs e)
        {
            if (bs.Position > 0)
            {
                bs.MovePrevious();
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (bs.Position < bs.Count - 1)
            {
                bs.MoveNext();
            }
        }
    }
}
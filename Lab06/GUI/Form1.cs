using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Lab06.BLL;
using Lab06.DAL;

namespace Lab06.GUI
{
    public partial class Form1 : Form
    {
        private readonly StudentService _service = new StudentService();
        private BindingSource _bindingSource = new BindingSource();

        public Form1()
        {
            InitializeComponent();
            LoadData();
            SetupBinding();
        }

        private void LoadData()
        {
            _bindingSource.DataSource = _service.GetAll();
            dgvStudents.DataSource = _bindingSource; // [cite: 26, 30]
        }

        private void SetupBinding()
        {
            // Xóa binding cũ nếu có và tạo mới để đồng bộ TextBox/ComboBox với Grid
            txtFullName.DataBindings.Clear();
            txtAge.DataBindings.Clear();
            cmbMajor.DataBindings.Clear();

            txtFullName.DataBindings.Add("Text", _bindingSource, "FullName", true); // [cite: 19, 33]
            txtAge.DataBindings.Add("Text", _bindingSource, "Age", true); // [cite: 19]
            cmbMajor.DataBindings.Add("Text", _bindingSource, "Major", true); // [cite: 20, 33]
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var s = new Student { FullName = txtFullName.Text, Age = int.Parse(txtAge.Text), Major = cmbMajor.Text };
            _service.Add(s);
            LoadData();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (_bindingSource.Current is Student current)
            {
                current.FullName = txtFullName.Text;
                current.Age = int.Parse(txtAge.Text);
                current.Major = cmbMajor.Text;
                _service.Update(current);
                LoadData();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_bindingSource.Current is Student current)
            {
                _service.Delete(current.StudentId);
                LoadData();
            }
        }

        // Nút điều hướng giống ảnh <<< và >>>
        private void btnPrev_Click(object sender, EventArgs e) => _bindingSource.MovePrevious(); // [cite: 35, 36]
        private void btnNext_Click(object sender, EventArgs e) => _bindingSource.MoveNext(); // [cite: 35, 36]
    }
}

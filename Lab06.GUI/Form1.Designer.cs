namespace Lab06.GUI
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            cmbMajor = new ComboBox();
            dgvStudent = new DataGridView();
            lblTitle = new Label();
            txtAge = new TextBox();
            txtName = new TextBox();
            groupBox1 = new GroupBox();
            btnNext = new Button();
            btnPrev = new Button();
            btnDelete = new Button();
            btnEdit = new Button();
            btnAdd = new Button();
            label4 = new Label();
            lblAge = new Label();
            lblFullName = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvStudent).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // cmbMajor
            // 
            cmbMajor.FormattingEnabled = true;
            cmbMajor.Location = new Point(97, 259);
            cmbMajor.Name = "cmbMajor";
            cmbMajor.Size = new Size(203, 28);
            cmbMajor.TabIndex = 0;
            // 
            // dgvStudent
            // 
            dgvStudent.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStudent.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStudent.Location = new Point(385, 146);
            dgvStudent.Name = "dgvStudent";
            dgvStudent.RowHeadersWidth = 51;
            dgvStudent.Size = new Size(685, 532);
            dgvStudent.TabIndex = 1;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = SystemColors.HotTrack;
            lblTitle.Location = new Point(281, 32);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(479, 62);
            lblTitle.TabIndex = 2;
            lblTitle.Text = "QUẢN LÝ SINH VIÊN";
            // 
            // txtAge
            // 
            txtAge.Location = new Point(97, 161);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(130, 27);
            txtAge.TabIndex = 3;
            // 
            // txtName
            // 
            txtName.Location = new Point(97, 63);
            txtName.Name = "txtName";
            txtName.Size = new Size(203, 27);
            txtName.TabIndex = 4;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnNext);
            groupBox1.Controls.Add(btnPrev);
            groupBox1.Controls.Add(btnDelete);
            groupBox1.Controls.Add(btnEdit);
            groupBox1.Controls.Add(btnAdd);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(lblAge);
            groupBox1.Controls.Add(lblFullName);
            groupBox1.Controls.Add(txtName);
            groupBox1.Controls.Add(txtAge);
            groupBox1.Controls.Add(cmbMajor);
            groupBox1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.ForeColor = SystemColors.HotTrack;
            groupBox1.Location = new Point(12, 146);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(367, 532);
            groupBox1.TabIndex = 5;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông Tin Sinh Viên";
            // 
            // btnNext
            // 
            btnNext.ForeColor = SystemColors.ControlText;
            btnNext.Location = new Point(255, 468);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(94, 29);
            btnNext.TabIndex = 11;
            btnNext.Text = ">>>";
            btnNext.UseVisualStyleBackColor = true;
            btnNext.Click += btnNext_Click;
            // 
            // btnPrev
            // 
            btnPrev.ForeColor = SystemColors.ControlText;
            btnPrev.Location = new Point(21, 468);
            btnPrev.Name = "btnPrev";
            btnPrev.Size = new Size(94, 29);
            btnPrev.TabIndex = 10;
            btnPrev.Text = "<<<";
            btnPrev.UseVisualStyleBackColor = true;
            btnPrev.Click += btnPrev_Click;
            // 
            // btnDelete
            // 
            btnDelete.ForeColor = SystemColors.ControlText;
            btnDelete.Location = new Point(255, 360);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(94, 29);
            btnDelete.TabIndex = 9;
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnEdit
            // 
            btnEdit.ForeColor = SystemColors.ControlText;
            btnEdit.Location = new Point(133, 360);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(94, 29);
            btnEdit.TabIndex = 8;
            btnEdit.Text = "Sửa";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnAdd
            // 
            btnAdd.ForeColor = SystemColors.ControlText;
            btnAdd.Location = new Point(21, 360);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(94, 29);
            btnAdd.TabIndex = 6;
            btnAdd.Text = "Thêm";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(21, 262);
            label4.Name = "label4";
            label4.Size = new Size(56, 20);
            label4.TabIndex = 7;
            label4.Text = "Ngành";
            // 
            // lblAge
            // 
            lblAge.AutoSize = true;
            lblAge.Location = new Point(21, 164);
            lblAge.Name = "lblAge";
            lblAge.Size = new Size(39, 20);
            lblAge.TabIndex = 6;
            lblAge.Text = "Tuổi";
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Location = new Point(21, 66);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(56, 20);
            lblFullName.TabIndex = 5;
            lblFullName.Text = "Họ tên";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1082, 690);
            Controls.Add(groupBox1);
            Controls.Add(lblTitle);
            Controls.Add(dgvStudent);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvStudent).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbMajor;
        private DataGridView dgvStudent;
        private Label lblTitle;
        private TextBox txtAge;
        private TextBox txtName;
        private GroupBox groupBox1;
        private Label label4;
        private Label lblAge;
        private Label lblFullName;
        private Button btnNext;
        private Button btnPrev;
        private Button btnDelete;
        private Button btnEdit;
        private Button btnAdd;
    }
}

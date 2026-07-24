namespace Bai04_CSDL_Entity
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            dgvSinhVien = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            Column5 = new DataGridViewTextBoxColumn();
            Column6 = new DataGridViewTextBoxColumn();
            groupBox1 = new GroupBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            dpkNgaysinh = new DateTimePicker();
            btnLammoi = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnThem = new Button();
            button1 = new Button();
            rdoNu = new RadioButton();
            rdoNam = new RadioButton();
            cbbKhoa = new ComboBox();
            txtDTB = new TextBox();
            txHoten = new TextBox();
            txtMSSV = new TextBox();
            label7 = new Label();
            lblTongSo = new Label();
            label9 = new Label();
            lblTrangThai = new Label();
            label10 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // dgvSinhVien
            // 
            dataGridViewCellStyle1.BackColor = Color.LightBlue;
            dataGridViewCellStyle1.ForeColor = Color.DimGray;
            dgvSinhVien.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvSinhVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.Red;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = Color.MediumTurquoise;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvSinhVien.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvSinhVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSinhVien.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3, Column4, Column5, Column6 });
            dgvSinhVien.Location = new Point(334, 108);
            dgvSinhVien.Name = "dgvSinhVien";
            dgvSinhVien.RowHeadersWidth = 51;
            dgvSinhVien.Size = new Size(779, 479);
            dgvSinhVien.TabIndex = 0;
            // 
            // Column1
            // 
            Column1.HeaderText = "Mã số";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            // 
            // Column2
            // 
            Column2.HeaderText = "Họ tên";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            // 
            // Column3
            // 
            Column3.HeaderText = "Ngày sinh";
            Column3.MinimumWidth = 6;
            Column3.Name = "Column3";
            // 
            // Column4
            // 
            Column4.HeaderText = "Giới tính";
            Column4.MinimumWidth = 6;
            Column4.Name = "Column4";
            // 
            // Column5
            // 
            Column5.HeaderText = "Tên khoa";
            Column5.MinimumWidth = 6;
            Column5.Name = "Column5";
            // 
            // Column6
            // 
            Column6.HeaderText = "Điểm TB";
            Column6.MinimumWidth = 6;
            Column6.Name = "Column6";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(dpkNgaysinh);
            groupBox1.Controls.Add(btnLammoi);
            groupBox1.Controls.Add(btnSua);
            groupBox1.Controls.Add(btnXoa);
            groupBox1.Controls.Add(btnThem);
            groupBox1.Controls.Add(button1);
            groupBox1.Controls.Add(rdoNu);
            groupBox1.Controls.Add(rdoNam);
            groupBox1.Controls.Add(cbbKhoa);
            groupBox1.Controls.Add(txtDTB);
            groupBox1.Controls.Add(txHoten);
            groupBox1.Controls.Add(txtMSSV);
            groupBox1.Location = new Point(12, 108);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(316, 479);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin sinh viên";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label6.Location = new Point(36, 300);
            label6.Name = "label6";
            label6.Size = new Size(73, 20);
            label6.TabIndex = 5;
            label6.Text = "Điểm TB:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label5.Location = new Point(30, 242);
            label5.Name = "label5";
            label5.Size = new Size(49, 20);
            label5.TabIndex = 5;
            label5.Text = "Khoa:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label4.Location = new Point(30, 185);
            label4.Name = "label4";
            label4.Size = new Size(69, 20);
            label4.TabIndex = 5;
            label4.Text = "Giới tính";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label3.Location = new Point(30, 131);
            label3.Name = "label3";
            label3.Size = new Size(83, 20);
            label3.TabIndex = 5;
            label3.Text = "Ngày sinh:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label2.Location = new Point(30, 78);
            label2.Name = "label2";
            label2.Size = new Size(60, 20);
            label2.TabIndex = 5;
            label2.Text = "Họ tên:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label1.Location = new Point(30, 24);
            label1.Name = "label1";
            label1.Size = new Size(77, 20);
            label1.TabIndex = 5;
            label1.Text = "Mã số SV:";
            // 
            // dpkNgaysinh
            // 
            dpkNgaysinh.Format = DateTimePickerFormat.Short;
            dpkNgaysinh.Location = new Point(30, 154);
            dpkNgaysinh.Name = "dpkNgaysinh";
            dpkNgaysinh.Size = new Size(251, 27);
            dpkNgaysinh.TabIndex = 4;
            // 
            // btnLammoi
            // 
            btnLammoi.BackColor = SystemColors.AppWorkspace;
            btnLammoi.Location = new Point(163, 416);
            btnLammoi.Name = "btnLammoi";
            btnLammoi.Size = new Size(117, 41);
            btnLammoi.TabIndex = 3;
            btnLammoi.Text = "Làm mới";
            btnLammoi.UseVisualStyleBackColor = false;
            // 
            // btnSua
            // 
            btnSua.BackColor = Color.DodgerBlue;
            btnSua.Location = new Point(163, 366);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(117, 41);
            btnSua.TabIndex = 3;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = false;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.Red;
            btnXoa.Location = new Point(30, 416);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(117, 41);
            btnXoa.TabIndex = 3;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.FromArgb(0, 192, 0);
            btnThem.Location = new Point(30, 366);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(117, 41);
            btnThem.TabIndex = 3;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            // 
            // button1
            // 
            button1.BackColor = Color.Yellow;
            button1.Location = new Point(192, 265);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 3;
            button1.Text = "+";
            button1.UseVisualStyleBackColor = false;
            // 
            // rdoNu
            // 
            rdoNu.AutoSize = true;
            rdoNu.Location = new Point(108, 211);
            rdoNu.Name = "rdoNu";
            rdoNu.Size = new Size(50, 24);
            rdoNu.TabIndex = 2;
            rdoNu.TabStop = true;
            rdoNu.Text = "Nữ";
            rdoNu.UseVisualStyleBackColor = true;
            // 
            // rdoNam
            // 
            rdoNam.AutoSize = true;
            rdoNam.Location = new Point(29, 211);
            rdoNam.Name = "rdoNam";
            rdoNam.Size = new Size(62, 24);
            rdoNam.TabIndex = 2;
            rdoNam.TabStop = true;
            rdoNam.Text = "Nam";
            rdoNam.UseVisualStyleBackColor = true;
            // 
            // cbbKhoa
            // 
            cbbKhoa.FormattingEnabled = true;
            cbbKhoa.Location = new Point(30, 265);
            cbbKhoa.Name = "cbbKhoa";
            cbbKhoa.Size = new Size(156, 28);
            cbbKhoa.TabIndex = 1;
            // 
            // txtDTB
            // 
            txtDTB.Location = new Point(30, 324);
            txtDTB.Name = "txtDTB";
            txtDTB.Size = new Size(256, 27);
            txtDTB.TabIndex = 0;
            // 
            // txHoten
            // 
            txHoten.Location = new Point(30, 101);
            txHoten.Name = "txHoten";
            txHoten.Size = new Size(256, 27);
            txHoten.TabIndex = 0;
            // 
            // txtMSSV
            // 
            txtMSSV.Location = new Point(30, 47);
            txtMSSV.Name = "txtMSSV";
            txtMSSV.Size = new Size(256, 27);
            txtMSSV.TabIndex = 0;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = SystemColors.Control;
            label7.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.RoyalBlue;
            label7.Location = new Point(302, 37);
            label7.Name = "label7";
            label7.Size = new Size(450, 38);
            label7.TabIndex = 5;
            label7.Text = "QUẢN LÝ THÔNG TIN SINH VIÊN";
            // 
            // lblTongSo
            // 
            lblTongSo.AutoSize = true;
            lblTongSo.Location = new Point(934, 597);
            lblTongSo.Name = "lblTongSo";
            lblTongSo.Size = new Size(27, 20);
            lblTongSo.TabIndex = 6;
            lblTongSo.Text = "---";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(821, 597);
            label9.Name = "label9";
            label9.Size = new Size(107, 20);
            label9.TabIndex = 6;
            label9.Text = "Tổng sinh viên:";
            // 
            // lblTrangThai
            // 
            lblTrangThai.AutoSize = true;
            lblTrangThai.Location = new Point(98, 597);
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(27, 20);
            lblTrangThai.TabIndex = 6;
            lblTrangThai.Text = "---";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(18, 597);
            label10.Name = "label10";
            label10.Size = new Size(75, 20);
            label10.TabIndex = 6;
            label10.Text = "Trạng thái";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1121, 626);
            Controls.Add(label10);
            Controls.Add(lblTrangThai);
            Controls.Add(label9);
            Controls.Add(lblTongSo);
            Controls.Add(groupBox1);
            Controls.Add(dgvSinhVien);
            Controls.Add(label7);
            Name = "Form1";
            Text = "Quản lý sinh viên";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvSinhVien;
        private GroupBox groupBox1;
        private ComboBox cbbKhoa;
        private TextBox txtDTB;
        private TextBox txHoten;
        private TextBox txtMSSV;
        private Button btnSua;
        private Button btnThem;
        private Button button1;
        private RadioButton rdoNu;
        private RadioButton rdoNam;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private DateTimePicker dpkNgaysinh;
        private Button btnLammoi;
        private Button btnXoa;
        private Label label7;
        private Label lblTongSo;
        private Label label9;
        private Label lblTrangThai;
        private Label label10;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column5;
        private DataGridViewTextBoxColumn Column6;
    }
}

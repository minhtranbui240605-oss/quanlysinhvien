using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;

#nullable disable

public partial class f_AddStudent : Form
{
    private byte[] studentImage = null;

    public f_AddStudent()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        this.Text = "Thêm Sinh Viên Mới";
        this.Size = new Size(720, 750);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Font = new Font("Segoe UI", 10F);

        // === Controls ===
        TextBox txtMSSV = new TextBox { Name = "txtMSSV", Location = new Point(180, 50), Width = 200 };
        TextBox txtFname = new TextBox { Name = "txtFname", Location = new Point(180, 90), Width = 200 };
        TextBox txtLname = new TextBox { Name = "txtLname", Location = new Point(180, 130), Width = 200 };
        
        DateTimePicker dtpDob = new DateTimePicker 
        { 
            Name = "dtpDob", 
            Location = new Point(180, 170), 
            Width = 200, 
            Value = DateTime.Now.AddYears(-18) 
        };

        ComboBox cboGender = new ComboBox { Name = "cboGender", Location = new Point(180, 210), Width = 200 };
        cboGender.Items.AddRange(new string[] { "Nam", "Nữ", "Khác" });
        cboGender.SelectedIndex = 0;

        TextBox txtPhone = new TextBox { Name = "txtPhone", Location = new Point(180, 250), Width = 200 };
        TextBox txtAddress = new TextBox { Name = "txtAddress", Location = new Point(180, 290), Width = 380 };
        TextBox txtHometown = new TextBox { Name = "txtHometown", Location = new Point(180, 330), Width = 380 };
        TextBox txtEmail = new TextBox { Name = "txtEmail", Location = new Point(180, 370), Width = 380 };

        PictureBox picStudent = new PictureBox 
        { 
            Name = "picStudent", 
            Location = new Point(500, 50), 
            Size = new Size(160, 200), 
            BorderStyle = BorderStyle.FixedSingle, 
            SizeMode = PictureBoxSizeMode.Zoom 
        };

        Button btnChooseImage = new Button { Text = "Chọn Ảnh", Location = new Point(500, 270), Width = 160 };
        Button btnAdd = new Button 
        { 
            Text = "Thêm Sinh Viên", 
            Location = new Point(180, 530), 
            Width = 170, 
            Height = 45, 
            BackColor = Color.LightGreen 
        };
        Button btnClear = new Button 
        { 
            Text = "Xóa Trắng", 
            Location = new Point(370, 530), 
            Width = 140, 
            Height = 45 
        };

        // === Labels ===
        this.Controls.Add(new Label { Text = "MSSV (*):", Location = new Point(50, 53), AutoSize = true });
        this.Controls.Add(new Label { Text = "Họ:", Location = new Point(50, 93), AutoSize = true });
        this.Controls.Add(new Label { Text = "Tên (*):", Location = new Point(50, 133), AutoSize = true });
        this.Controls.Add(new Label { Text = "Ngày sinh:", Location = new Point(50, 173), AutoSize = true });
        this.Controls.Add(new Label { Text = "Giới tính:", Location = new Point(50, 213), AutoSize = true });
        this.Controls.Add(new Label { Text = "SĐT:", Location = new Point(50, 253), AutoSize = true });
        this.Controls.Add(new Label { Text = "Địa chỉ:", Location = new Point(50, 293), AutoSize = true });
        this.Controls.Add(new Label { Text = "Quê quán:", Location = new Point(50, 333), AutoSize = true });
        this.Controls.Add(new Label { Text = "Email:", Location = new Point(50, 373), AutoSize = true });

        // Thêm tất cả controls vào Form
        this.Controls.AddRange(new Control[] 
        { 
            txtMSSV, txtFname, txtLname, dtpDob, cboGender, txtPhone, 
            txtAddress, txtHometown, txtEmail, picStudent, 
            btnChooseImage, btnAdd, btnClear 
        });

        // Gán sự kiện
        btnChooseImage.Click += BtnChooseImage_Click;
        btnAdd.Click += BtnAdd_Click;
        btnClear.Click += BtnClear_Click;
    }

    // ====================== EVENTS ======================
    private void BtnChooseImage_Click(object sender, EventArgs e)
    {
        using (OpenFileDialog ofd = new OpenFileDialog())
        {
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                var pic = this.Controls["picStudent"] as PictureBox;
                if (pic != null)
                {
                    pic.Image = Image.FromFile(ofd.FileName);

                    using (MemoryStream ms = new MemoryStream())
                    {
                        pic.Image.Save(ms, pic.Image.RawFormat);
                        studentImage = ms.ToArray();
                    }
                }
            }
        }
    }

    private void BtnAdd_Click(object sender, EventArgs e)
    {
        var txtMSSV = this.Controls["txtMSSV"] as TextBox;
        var txtLname = this.Controls["txtLname"] as TextBox;

        if (txtMSSV == null || txtLname == null || 
            string.IsNullOrWhiteSpace(txtMSSV.Text) || 
            string.IsNullOrWhiteSpace(txtLname.Text))
        {
            MessageBox.Show("Vui lòng nhập MSSV và Tên!", "Cảnh báo");
            return;
        }

        Student sv = new Student(
            int.Parse(txtMSSV.Text),
            (this.Controls["txtFname"] as TextBox)?.Text ?? "",
            txtLname.Text,
            (this.Controls["dtpDob"] as DateTimePicker)?.Value ?? DateTime.Now,
            (this.Controls["cboGender"] as ComboBox)?.Text ?? "Nam",
            (this.Controls["txtPhone"] as TextBox)?.Text ?? "",
            (this.Controls["txtAddress"] as TextBox)?.Text ?? "",
            (this.Controls["txtHometown"] as TextBox)?.Text ?? "",
            (this.Controls["txtEmail"] as TextBox)?.Text ?? "",
            studentImage);

        if (sv.AddStudent())
            MessageBox.Show("Thêm sinh viên thành công!", "Thành công");
        else
            MessageBox.Show("Thêm thất bại!\nMSSV có thể đã tồn tại hoặc lỗi khác.", "Lỗi");
    }

    private void BtnClear_Click(object sender, EventArgs e)
    {
        foreach (Control c in this.Controls)
        {
            if (c is TextBox txt) txt.Clear();
            if (c is ComboBox cb) cb.SelectedIndex = 0;
            if (c is DateTimePicker dtp) dtp.Value = DateTime.Now.AddYears(-18);
        }
        var pic = this.Controls["picStudent"] as PictureBox;
        if (pic != null) pic.Image = null;
        studentImage = null;
    }
}
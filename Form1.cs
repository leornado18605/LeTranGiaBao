using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;

namespace LeTranGiaBao_2023600496
{
    public partial class Form1 : Form
    {
        DataUtil data = new DataUtil();    // Khởi tạo đối tượng xử lý XML (DataUtil)

        public Form1()
        {
            InitializeComponent();         // Khởi tạo UI
        }

        // ===============================
        //       NÚT SỬA THÔNG TIN
        // ===============================
        private void sua_Click(object sender, EventArgs e)
        {
            LopHoc lh = GetClass();        // Lấy dữ liệu từ textbox tạo thành 1 đối tượng LopHoc

            // Kiểm tra xem đã nhập mã lớp chưa
            if (string.IsNullOrEmpty(lh.malop))
            {
                Error("Vui lòng nhập mã lớp để sửa.");
                return;
            }

            // Gọi hàm sửa trong DataUtil
            if (data.UpdateClass(lh))
            {
                DisplayData();             // Hiển thị lại dữ liệu sau khi sửa
                MessageBox.Show("Sửa thông tin thành công!", "Thông báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                Error("Không tìm thấy mã lớp để sửa.");
            }
        }


        // ===============================
        //          NÚT THÊM
        // ===============================
        private void btnThem_Click(object sender, EventArgs e)
        {
            // Nếu thêm thành công
            if (data.AddClass(GetClass()))
            {
                DisplayData();             // Cập nhật bảng
            }
            else
            {
                Error("Trung ma lop");     // Báo lỗi trùng mã lớp
            }
        }

        // Hàm lấy thông tin từ TextBox để tạo đối tượng LopHoc
        LopHoc GetClass()
        {
            return new LopHoc
            {
                diachi = txtDiaChi.Text,
                hoten = txtHoTen.Text,
                malop = txtMaLop.Text,
                masv = txtMasv.Text,
                phonghoc = txtPhongHoc.Text
            };
        }

        // Hiển thị toàn bộ dữ liệu lên DataGridView
        void DisplayData()
        {
            dgv.DataSource = null;
            dgv.DataSource = data.GetAllClass();
        }

        // Hàm tiện ích hiển thị thông báo lỗi
        void Error(string errorMessage)
        {
            MessageBox.Show(errorMessage, "loi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        // Nút HIỂN THỊ danh sách
        private void btnHienThi_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Nút hiển thị đang chạy!");
            DisplayData();
        }

        // Khi form load lên → tự hiển thị dữ liệu
        private void Form1_Load(object sender, EventArgs e)
        {
            dgv.AutoGenerateColumns = true;
            DisplayData();
        }

        // ===============================
        //             NÚT XÓA
        // ===============================
        private void btnXoa_Click(object sender, EventArgs e)
        {
            // Kiểm tra mã lớp có tồn tại không
            if (data.GetAllClass().Any(l => l.malop == txtMaLop.Text))
            {
                // Xác nhận trước khi xóa
                DialogResult result = MessageBox.Show(
                    "Ban co chac muon xoa lop hoc nay khong?",
                    "Thong bao", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                // Nếu chọn Yes → xóa
                if ((result == DialogResult.Yes))
                {
                    data.DeleteClass(txtMaLop.Text);
                    DisplayData();             // Cập nhật bảng sau khi xóa
                }
            }
            else
            {
                // Không tìm thấy mã lớp
                Error($"Khong ton tai ma lop{txtMaLop.Text}");
            }
        }


        // ===============================
        //    CLICK 1 DÒNG TRONG BẢNG
        //    → ĐỔ DỮ LIỆU LÊN TEXTBOX
        // ===============================
        private void dgv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            LopHoc lopHoc = dgv.CurrentRow.DataBoundItem as LopHoc;

            if (lopHoc != null)
            {
                txtMaLop.Text = lopHoc.malop;
                txtPhongHoc.Text = lopHoc.phonghoc;
                txtMasv.Text = lopHoc.masv;
                txtHoTen.Text = lopHoc.hoten;
                txtDiaChi.Text = lopHoc.diachi;
            }
        }

        // (Chưa dùng)
        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
        }

        // ===============================
        //          NÚT TÌM KIẾM
        // ===============================
        private void btnTim_Click(object sender, EventArgs e)
        {
            if (!String.IsNullOrEmpty(txtTimKiem.Text))
            {
                // Nếu tìm thấy dữ liệu
                if (data.FindClass(txtTimKiem.Text) != null)
                {
                    dgv.DataSource = data.FindClass(txtTimKiem.Text);
                }
                else
                {
                    // Không thấy kết quả
                    Error($"Khong tim thay phong hoc co ten {txtTimKiem.Text}");
                }
            }
        }

        // ===============================
        //           NÚT CLEAR
        // ===============================
        private void button5_Click(object sender, EventArgs e)
        {
            txtMaLop.Text = "";
            txtPhongHoc.Text = "";
            txtMasv.Text = "";
            txtHoTen.Text = "";
            txtDiaChi.Text = "";
            txtTimKiem.Text = "";

            txtMaLop.Focus();     // Đưa con trỏ về textbox đầu tiên
        }

        private void button4_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn thoát không?",
                "Xác nhận thoát",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

    }
}

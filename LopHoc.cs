using System;

namespace LeTranGiaBao_2023600496
{
    // Lớp này đại diện cho 1 đối tượng "Lớp học"
    internal class LopHoc
    {
        // Mã lớp (khóa chính) - dùng để xác định lớp duy nhất
        public string malop { get; set; }

        // Tên phòng học nơi lớp học được diễn ra
        public string phonghoc { get; set; }

        // Mã sinh viên của người đăng ký lớp
        public string masv { get; set; }

        // Họ tên sinh viên
        public string hoten { get; set; }

        // Địa chỉ của sinh viên
        public string diachi { get; set; }
    }
}

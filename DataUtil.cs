using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml;

namespace LeTranGiaBao_2023600496
{
    internal class DataUtil
    {
        private XmlDocument doc;      // Đối tượng XML để thao tác file
        private XmlElement root;      // Thẻ gốc <truonghoc>
        private string fileName;      // Tên file XML

        public DataUtil()
        {
            doc = new XmlDocument();
            fileName = "truonghoc.xml";

            // Nếu file chưa tồn tại → tạo file mới
            if (!File.Exists(fileName))
            {
                XmlElement truonghoc = doc.CreateElement("truonghoc");
                doc.AppendChild(truonghoc);
                doc.Save(fileName);
            }

            // Load dữ liệu từ file
            doc.Load(fileName);
            root = doc.DocumentElement;
        }

        // ========================
        //     THÊM LỚP HỌC
        // ========================
        public bool AddClass(LopHoc lh)
        {
            // Kiểm tra trùng mã lớp
            if (GetAllClass().Any(l => l.malop == lh.malop))
                return false;

            XmlElement lophoc = doc.CreateElement("lophoc");

            XmlElement malop = doc.CreateElement("malop");
            malop.InnerText = lh.malop;

            XmlElement phonghoc = doc.CreateElement("phonghoc");
            phonghoc.InnerText = lh.phonghoc;

            XmlElement sinhvien = doc.CreateElement("sinhvien");
            sinhvien.SetAttribute("masv", lh.masv);

            XmlElement hoten = doc.CreateElement("hoten");
            hoten.InnerText = lh.hoten;

            XmlElement diachi = doc.CreateElement("diachi");
            diachi.InnerText = lh.diachi;

            // Ghép vào node <sinhvien>
            sinhvien.AppendChild(hoten);
            sinhvien.AppendChild(diachi);

            // Ghép vào node <lophoc>
            lophoc.AppendChild(malop);
            lophoc.AppendChild(phonghoc);
            lophoc.AppendChild(sinhvien);

            // Thêm vào root
            root.AppendChild(lophoc);

            doc.Save(fileName);
            return true;
        }

        // ========================
        //     LẤY TẤT CẢ LỚP
        // ========================
        public List<LopHoc> GetAllClass()
        {
            List<LopHoc> list = new List<LopHoc>();

            XmlNodeList nodes = root.SelectNodes("lophoc");

            foreach (XmlNode node in nodes)
            {
                list.Add(new LopHoc
                {
                    malop = node.SelectSingleNode("malop").InnerText,
                    phonghoc = node.SelectSingleNode("phonghoc").InnerText,
                    masv = node.SelectSingleNode("sinhvien").Attributes["masv"].Value,
                    hoten = node.SelectSingleNode("sinhvien/hoten").InnerText,
                    diachi = node.SelectSingleNode("sinhvien/diachi").InnerText
                });
            }

            return list;
        }

        // ========================
        //          XÓA
        // ========================
        public void DeleteClass(string id)
        {
            XmlNode oldNode = root.SelectSingleNode($"lophoc[malop='{id}']");

            if (oldNode != null)
            {
                root.RemoveChild(oldNode);
                doc.Save(fileName);
            }
        }

        // ========================
        //       TÌM KIẾM (gần đúng)
        // ========================
        public List<LopHoc> FindClass(string malop)
        {
            // Lấy danh sách tất cả lớp
            List<LopHoc> list = GetAllClass();

            // Tìm lớp theo mã (chỉ theo malop)
            var result = list.Where(l => l.malop.Equals(malop, StringComparison.OrdinalIgnoreCase)).ToList();

            return result.Count > 0 ? result : null;
        }


        // ========================
        //          SỬA
        // ========================
        public bool UpdateClass(LopHoc lh)
        {
            XmlNode node = root.SelectSingleNode($"lophoc[malop='{lh.malop}']");

            if (node == null)
                return false;

            // Cập nhật phòng học
            node.SelectSingleNode("phonghoc").InnerText = lh.phonghoc;

            // Cập nhật sinh viên
            XmlNode sv = node.SelectSingleNode("sinhvien");
            sv.Attributes["masv"].Value = lh.masv;
            sv.SelectSingleNode("hoten").InnerText = lh.hoten;
            sv.SelectSingleNode("diachi").InnerText = lh.diachi;

            doc.Save(fileName);
            return true;
        }
    }
}

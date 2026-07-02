using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.View
{
    public class HDLDDetail
    {
        public string ID { get; set; }
        public string IDPer { get; set; }         // Mã nhân viên → «MSNV»
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int? TypeH { get; set; }
        public string TypeName { get; set; }      // Tên loại HĐ → «typeHD»
        public decimal? BasicS { get; set; }

        public string ChucVu { get; set; }
        public DateTime? CreateDate { get; set; }
        public string DiaChi { get; set; }
        public string HoTen { get; set; }

        public DateTime? NgayCap { get; set; }
        public DateTime? NgaySinh { get; set; }
        public string NoiCap { get; set; }
        public string BornPlace { get; set; }     // Quê quán/nơi sinh → «bornplace»

        public decimal PerformanceS { get; set; }
        public string SoCMND { get; set; }
        public string SignerName { get; set; }
        public string SignerPosition { get; set; }

        public string PhoneNumber { get; set; } 
        public string CurLocation { get; set; }
    }
}

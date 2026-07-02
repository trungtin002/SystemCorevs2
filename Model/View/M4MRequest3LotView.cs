using System;

namespace Model.View
{
    /// <summary>
    /// DTO class phục vụ cho việc hiển thị danh sách M4MRequest3Lot
    /// </summary>
    public class M4MRequest3LotView
    {
        public long ID { get; set; }
        public long IDRequest { get; set; }
        public string Content { get; set; }
        public string File { get; set; }
        public bool? Type { get; set; }
        public string CreateBy { get; set; }
        public DateTime? CreateDate { get; set; }
    }
}

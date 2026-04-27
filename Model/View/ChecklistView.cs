using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Model.EF;
using Model.Dao;

namespace Model.View
{

    public class Checklist1
    {
        public long ID { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string Name { get; set; }
        public string Note { get; set; }
    }
    public class Checklist2
    {
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string Equipment { get; set; }
        public string EquipID { get; set; }
        public string Request { get; set; }
        public double? Parameter { get; set; }
        public string Category { get; set; }
        public bool Result { get; set; }
        public string Note { get; set; }
    }
    public class FullChecklistQuestion
    {
        public ChecklistForm item { get; set; }
        public List<ChecklistQuestion> detail { get; set; }
        public FullChecklistQuestion(ChecklistForm fitem, List<ChecklistQuestion> fdetail)
        {
            item = fitem;
            detail = fdetail;
        }
        public FullChecklistQuestion()
        {
            item = null;
            detail = null;
        }
        //public FullChecklistQuestion GetDetail(long id)
        //{
        //    var full = new FullChecklistQuestion();
        //    var dao = new BOMItemDao();

        //    var fitem = dao1.ViewDetail(id);
        //    var fdetail = dao2.ListID(id);

        //    full.item = fitem;
        //    full.item.ID = id;
        //    full.detail = fdetail;
        //    return full;
        //}

    }

}

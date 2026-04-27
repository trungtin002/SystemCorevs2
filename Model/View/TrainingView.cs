using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Model.EF;
using Model.Dao;

namespace Model.View
{
    public class TrainingView1
    {
        public long ID { get; set; }
        public string Name { get; set; }
        public string TeacherName { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public double? Time { get; set; }
        public int Type { get; set; }
        public int SL { get; set; }
        public long? PlanID { get; set; }
    }

    public class FullTraining
    {
        public Training item { get; set; }
        public List<DetailTraining> detail { get; set; }
        public FullTraining(Training fitem, List<DetailTraining> fdetail)
        {
            item = fitem;
            detail = fdetail;
        }
        public FullTraining()
        {
            item = null;
            detail = null;
        }
        public FullTraining GetDetail(long id)
        {
            var full = new FullTraining();
            var dao1 = new TrainingDao();
            var dao2 = new DetailTrainingDao();

            var fitem = dao1.ViewDetail(id);
            var fdetail = dao2.ListID(id);

            full.item = fitem;
            full.item.ID = id;
            full.detail = fdetail;
            return full;
        }
       

    }
    public class TrainingPlanView1
    {
        public long ID { get; set; }
        public string NameSub { get; set; }
        public string TeacherName { get; set; }
        public DateTime TimeFrom { get; set; }
        public DateTime TimeTo { get; set; }
        public int Quantity { get; set; }
        public long CountLearned { get; set; }
    }
    public class TrainingPlanView2
    {
        public long ID { get; set; }
        public string NameSub { get; set; }
        public string TeacherName { get; set; }
        public DateTime TimeFrom { get; set; }
        public DateTime TimeTo { get; set; }
    }
 

}


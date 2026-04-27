using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Model.Dao;

namespace Model.View
{
    public class TaskView1
    {
        public long ID { get; set; }
        public string CreateBy { get; set; }
        public string ImageC { get; set; }
        public DateTime? CreateDate { get; set; }
        public string Subject { get; set; }
        public DateTime? FinishDate { get; set; }
        public bool Finish { get; set; }
        public string Owner { get; set; }
        public string ImageO { get; set; }
        public DateTime Deadline { get; set; }
        public bool Refuse { get; set; }
        public bool Canceled { get; set; }
        public bool Paused { get; set; }
        public long? Status { get; set; }
        public int Rate { get; set; }
        public string Description { get; set; }
        public int Imqualified { get; set; }
        public int Proportion { get; set; }
        public long? LinkID { get; set; }
        public string listTag { get; set; }
        public string LogDL { get; set; }
    }
    public class TaskFast1
    {
        
        public string Subject { get; set; }
        public string Owner { get; set; }
        public string listTag { get; set; }
        public DateTime Deadline { get; set; }        
        public string Description { get; set; }
        public int sophut { get; set; }

    }
    public class TaskFast2
    {

        public string Subject { get; set; }
        public string Owner { get; set; }
        public string listTag { get; set; }
        public DateTime Deadline { get; set; }
        public string Description { get; set; }
        public int sophut { get; set; }
        public long IDPro { get; set; }
        public long IDPar { get; set; }

    }
    public class TaskFullBPView1
    {
        public List<TaskView1> listTask{ get; set; }
        public List<Personal8> listPer { get; set; }
        public TaskFullBPView1(List<TaskView1> ftask, List<Model.View.Personal8> fper)
        {
            listTask = ftask;
            listPer = fper;
        }
         public TaskFullBPView1()
        {
            listTask = null;
            listPer = null;
        }
         public TaskFullBPView1 GetDetail(long mabp, string status, string ngay1, string ngay2)
        {
            var full = new TaskFullBPView1();
            var dao1 = new PersonalDao();
            var dao2 = new TaskDao();

            var fper = dao1.ListMyStaff(mabp);
            var dao3 = new List<TaskView1>();

            foreach (var item in fper)
            {
                var temp = dao2.Report2(item.UserName,status,ngay1,ngay2);
                foreach(var it in temp)
                {
                    dao3.Add(it);
                }                
            }
            full.listTask = dao3;
            full.listPer = fper;
            return  full;
        }
        public TaskFullBPView1 GetDetail1(long mabp, DateTime ngay1, DateTime ngay2)
        {
            var full = new TaskFullBPView1();
            var dao1 = new PersonalDao();
            var dao2 = new TaskDao();
            var fper = dao1.ListMyStaff(mabp);
            var dao3 = new List<TaskView1>();
            foreach (var item in fper)
            {
                var temp = dao2.Report21(item.UserName, ngay1, ngay2);
                foreach (var it in temp)
                {
                    dao3.Add(it);
                }
            }
            full.listTask = dao3;
            full.listPer = fper;
            return full;
        }

        public TaskFullBPView1 GetDetail2(long idproject)
        {
            var full = new TaskFullBPView1();
            full.listTask = new TaskDao().ListinProject(idproject);
            full.listPer = new ProjectMemberDao().ListMember(idproject);
            return full;
        }
        //public TaskFullBPView1 GetDetail3(string manv, DateTime ngay1, DateTime ngay2)
        //{
        //    var full = new TaskFullBPView1();
        //    var dao1 = new PersonalDao();
        //    var dao2 = new TaskDao();
        //    var fper = dao1.ListMyInfo(manv);
        //    var dao3 = new List<TaskView1>();
        //    foreach (var item in fper)
        //    {
        //        var temp = dao2.Report21(item.UserName, ngay1, ngay2);
        //        foreach (var it in temp)
        //        {
        //            dao3.Add(it);
        //        }
        //    }
        //    full.listTask = dao3;
        //    full.listPer = fper;
        //    return full;
        //}
    }
    public class TaskView4
    {
        public long ID { get; set; }
        public string CreateBy { get; set; }
        public string ImageC { get; set; }
        public DateTime CreateDate { get; set; }
        public string Subject { get; set; }
        public string LinkType { get; set; }
        public DateTime? FinishDate { get; set; }
        public bool Finish { get; set; }
        public string Owner { get; set; }
        public string ImageO { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime Deadline { get; set; }
        public bool Refuse { get; set; }
        public bool Paused { get; set; }
        public bool Canceled { get; set; }
        public long? IDPro { get; set; }
        public long? IDPar { get; set; }
        public long? IDKey { get; set; }
        public long? IDDep { get; set; }
        public int Rate { get; set; }
        public long? Status { get; set; }
        public int Imqualified { get; set; }
        public string LogDL { get; set; }
    }

    
    public class TaskView3
    {
        public long ID { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string Subject { get; set; }
        public DateTime? FinishDate { get; set; }
        public bool Finish { get; set; }
        public string Owner { get; set; }
        public DateTime Deadline { get; set; }
        public bool Refuse { get; set; }
        public bool Canceled { get; set; }
        public int Rate { get; set; }
    }
    public class TaskView2
    {
        public long ID { get; set; }
        public string CreateBy { get; set; }
        public string Subject { get; set; }
        public DateTime? FinishDate { get; set; }
        public bool Finish { get; set; }
        public string Owner { get; set; }
        public DateTime Deadline { get; set; }
        public string Description { get; set; }
        public string Note { get; set; }
        public int Rate { get; set; }
        public long Status { get; set; }
        public bool Refuse { get; set; }
        public bool Canceled { get; set; }

    }
    public class TaskView5
    {
        public long ID { get; set; }
        public long? LinkID { get; set; }
        public string CreateBy { get; set; }
        public string Subject { get; set; }
        public bool Finish { get; set; }
        public string Owner { get; set; }
        public DateTime Deadline { get; set; }


    }
   
}

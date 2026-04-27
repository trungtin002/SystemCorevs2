using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Model.EF;
using Model.Dao;

namespace Model.View
{
    public class QuestionView1
    {
        public long ID { get; set; }
        public string Name { get; set; }
        public string CreateName { get; set; }
        public string CateName { get; set; }
        public int Point { get; set; }

    }
    public class TestQuestionView1
    {
        public long ID { get; set; }
        public string Name { get; set; }
        public string CreateName { get; set; }
        public DateTime CreateDate { get; set; }
    }
    public class DoTestQuestionView1
    {
        public long ID { get; set; }
        public string TestQuestionName { get; set; }
        public string CreateName { get; set; }
        public DateTime CreateDate { get; set; }
        public int PointSum { get; set; }
    }

    public class FullQuestion
    {
        public Question item { get; set; }
        public List<DetailQuestion> detail { get; set; }
        public FullQuestion(Question fitem, List<DetailQuestion> fdetail)
        {
            item = fitem;
            detail = fdetail;
        }
        public FullQuestion()
        {
            item = null;
            detail = null;
        }
        public FullQuestion GetDetail(long id)
        {
            var full = new FullQuestion();
            var dao1 = new QuestionDao();
            var dao2 = new DetailQuestionDao();
            var fitem = dao1.ViewDetail(id);
            var fdetail = dao2.ListID(id);

            full.item = fitem;
            full.item.ID = id;
            full.detail = fdetail;
            return full;
        }

    }
    public class FullTestQuestion
    {
        public TestQuestion item { get; set; }
        public List<DetailTestQuestion> detail { get; set; }
        public FullTestQuestion(TestQuestion fitem, List<DetailTestQuestion> fdetail)
        {
            item = fitem;
            detail = fdetail;
        }
        public FullTestQuestion()
        {
            item = null;
            detail = null;
        }
        public FullTestQuestion GetDetail(long id)
        {
            var full = new FullTestQuestion();
            var dao1 = new TestQuestionDao();
            var dao2 = new DetailTestQuestionDao();
            var fitem = dao1.ViewDetail(id);
            var fdetail = dao2.ListID(id);

            full.item = fitem;
            full.item.ID = id;
            full.detail = fdetail;
            return full;
        }

    }
    public class FullTestQuestion2
    {
        public TestQuestion item { get; set; }
        public List<FullQuestion> detail { get; set; }
        public FullTestQuestion2(TestQuestion fitem, List<FullQuestion> fdetail)
        {
            item = fitem;
            detail = fdetail;
        }
        public FullTestQuestion2()
        {
            item = null;
            detail = null;
        }
        public FullTestQuestion2 GetDetail(long id)
        {
            var full = new FullTestQuestion2();
            var dao1 = new TestQuestionDao();
            var dao2 = new DetailTestQuestionDao();
            var fdetail = new List<FullQuestion>();
            var fitem = dao1.ViewDetail(id);
            var f1detail = dao2.ListID(id);
            foreach(var item in f1detail)
            {
                fdetail.Add(new FullQuestion().GetDetail(item.IDQue));
            }
            full.item = fitem;
            full.item.ID = id;
            full.detail = fdetail;
            return full;
        }

    }
    public class FullDoTestQuestion
    {
        public DoTestQuestion item { get; set; }
        public List<DetailDoTestQuestion> detail { get; set; }
        public FullDoTestQuestion(DoTestQuestion fitem, List<DetailDoTestQuestion> fdetail)
        {
            item = fitem;
            detail = fdetail;
        }
        public FullDoTestQuestion()
        {
            item = null;
            detail = null;
        }
        public FullDoTestQuestion GetDetail(long id)
        {
            var full = new FullDoTestQuestion();
            var dao1 = new DoTestQuestionDao();
            var dao2 = new DetailDoTestQuestionDao();
            var fitem = dao1.ViewDetail(id);
            var fdetail = dao2.ListID(id);

            full.item = fitem;
            full.item.ID = id;
            full.detail = fdetail;
            return full;
        }

    }


}

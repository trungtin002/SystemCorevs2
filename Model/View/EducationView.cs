using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Model.EF;
using Model.Dao;

namespace Model.View
{
    public class ListEducation
    {
        public long ID { get; set; }
        public string EduName { get; set; }
        public string TechName { get; set; }
        public DateTime StartDate { get; set; }
        public double Time { get; set; }
        public int Student { get; set; }
    }
    public class FullEducation
    {
        public Education item { get; set; }
        public DateTime StartDate { get; set; }
        public List<PersonalCompetence> detail { get; set; }

        public FullEducation(Education fitem, List<PersonalCompetence> fdetail)
        {
            item = fitem;
            detail = fdetail;

        }
        public FullEducation()
        {
            item = null;
            detail = null;
        }
        public FullEducation GetDetail(long id)
        {
            var full = new FullEducation();
            var dao1 = new EducationDao();
            var dao2 = new PersonalCompetenceDao();

            var fitem = dao1.ViewDetail(id);
            var fdetail = dao2.ListID(id);

            full.item = fitem;
            full.item.ID = id;
            full.detail = fdetail;
            return full;
        }

    }


}

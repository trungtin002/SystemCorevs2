using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Model.EF;
using Model.Dao;

namespace Model.View
{
    public class ProjectView1
    {
        public long ID { get; set; }
        public string CreateBy { get; set; }
        public DateTime StartDate { get; set; }
        public string Name { get; set; }
        public DateTime EndDate { get; set; }

    }
    public class ProjectFile1
    {
        public long ID { get; set; }
        public long IDPro { get; set; }
        public string CreateBy { get; set; }
        public string Type { get; set; }
        public int Status { get; set; }
        public string Name { get; set; }
        public string ProjectName { get; set; }
        public DateTime ApplyDate { get; set; }
        public string FileName { get; set; }
        public string Customer { get; set; }
        public string Verion { get; set; }

    }
    public class ProjectList
    {
        public long ID { get; set; }
        public string CreateBy { get; set; }
        public string ImageOwner { get; set; }
        public List<Dropdownlist3> Member { get; set; }
        public DateTime StartDate { get; set; }
        public string Name { get; set; }
        public DateTime EndDate { get; set; }
        public int Status { get; set; }
        public int Count1 { get; set; }
        public int Count2 { get; set; }
        public string Customer { get; set; }
        public string ProCode { get; set; }
        public List<string> ListItem { get; set; }
        public string ProgressStatus { get; set; }

    }
    public class FullProject
    {
        public Project item { get; set; }
        public List<Project> detail { get; set; }
        public List<ProjectMember> member { get; set; }

        public FullProject(Project fitem, List<Project> fdetail, List<ProjectMember> fmember)
        {
            item = fitem;
            detail = fdetail;
            member = fmember;
        }
        public FullProject()
        {
            item = null;
            detail = null;
            member = null;
        }
        public FullProject GetDetail(long id)
        {
            var full = new FullProject();
            var fitem = new ProjectDao().ViewDetail(id);
            var fdetail = new ProjectDao().ListKey(id);
            var fmember = new ProjectMemberDao().ListID(id);

            full.item = fitem;
            full.item.ID = id;
            full.detail = fdetail;
            full.member = fmember;

            return full;
        }

    }
}

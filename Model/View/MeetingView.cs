using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Model.EF;
using Model.Dao;

namespace Model.View
{
    public class Meeting1
    {
        public long ID { get; set; }
        public string CreateBy { get; set; }
        public DateTime TimeTo { get; set; }
        public DateTime TimeFrom { get; set; }
        public string RoomName { get; set; }
        public string Reason { get; set; }
        public string Subject { get; set; }
        public bool Cared { get; set; }   
    }
    public class Meeting2
    {
        public long ID { get; set; }
        public string RoomName { get; set; }
        public string Reason { get; set; }
        public DateTime TimeTo { get; set; }
        public DateTime TimeFrom { get; set; }
        public bool Cared { get; set; }   
    }
    public class Meeting3
    {
        public long ID { get; set; }
        public DateTime TimeTo { get; set; }
        public DateTime TimeFrom { get; set; }
    }
    public class MeetingGroupBy
    {
        public string RoomName { get; set; }
        public DateTime Date { get; set; }
        public List<Meeting2> detail { get; set; }

    }

    public class FullMeeting
    {
        public Meeting item { get; set; }
        public DateTime date { get; set; }
        public string time1 { get; set; }
        public string time2 { get; set; }
        public int tuanlap { get; set; }
        public List<DetailMeeting> detail { get; set; }
        public FullMeeting (Meeting fitem,List<DetailMeeting> fdetail)
        {
            item = fitem;
            detail = fdetail;
        }
        public FullMeeting()
        {
            item = null;
            detail = null;
        }
        public FullMeeting GetDetail(long id)
        {
            var full = new FullMeeting();
            var dao1 = new MeetingDao();
            var dao2 = new DetailMeetingDao();           
            var fitem = dao1.ViewDetail(id);
            var fdetail = dao2.ListID(id);
           
            full.item = fitem;
            full.item.ID = id;
            full.detail = fdetail;
            full.date = fitem.TimeFrom;
            full.time1 = fitem.TimeFrom.ToString("HH:mm.f");
            full.time2 = fitem.TimeTo.ToString("HH:mm.f");
            return  full;
        }

        
    }
    public class FullMeeting2
    {
        public Meeting item { get; set; }
        public DateTime date { get; set; }
        public string time1 { get; set; }
        public string time2 { get; set; }
        public List<DetailMeeting1> detail { get; set; }
        public FullMeeting2(Meeting fitem, List<DetailMeeting1> fdetail)
        {
            item = fitem;
            detail = fdetail;
        }
        public FullMeeting2()
        {
            item = null;
            detail = null;
        }
        public FullMeeting2 GetDetail(long id)
        {
            var full = new FullMeeting2();
            var dao1 = new MeetingDao();
            var dao2 = new DetailMeetingDao();
            var fitem = dao1.ViewDetail(id);
            var fdetail = dao2.ListName(id);
            full.item = fitem;
            full.item.ID = id;
            full.detail = fdetail;
            full.date = fitem.TimeFrom;
            full.time1 = fitem.TimeFrom.ToString("HH:mm.f");
            full.time2 = fitem.TimeTo.ToString("HH:mm.f");
            return full;
        }


    }


}

using Model.EF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Dao
{
    public class MapDeviceDao
    {
        DataAccess db = null;
        public MapDeviceDao()
        {
            db = new DataAccess();
        }
        public MapDevice ViewDetail(long id)
        {
            return db.MapDevices.Find(id);
        }
        public long Edit(string device, string Ip, long id)
        {
            try
            {
                var model = db.MapDevices.Find(id);
                model.DeviceID = device;
                model.IpAddress =  Ip;
                db.SaveChanges();
                return model.ID;
            }
            catch (Exception ex) { return 0; }
        }
        public long Insert(MapDevice mapDevice)
        {
            try
            {
                db.MapDevices.Add(mapDevice);
                db.SaveChanges();
                return mapDevice.ID;
            }
            catch (Exception ex) { return 0; }
        }
        public long Delete(long id, long map) 
        {
            try
            {
                var model = db.MapDevices.Find(id);
                db.MapDevices.Remove(model);
                db.SaveChanges();
                return map;
            }
            catch (Exception ex) { return 0; }
        }
        public IEnumerable<MapDeviceScale> GetIndexScale(long mapId)
        {
            var model = (from m in db.MapDevices
                         join d in db.Personals
                            on m.DeviceID equals d.ID
                         join u in db.FactoryMaps
                            on m.MapId equals u.ID
                         where m.MapId == mapId
                         select new MapDeviceScale
                         {
                             ID = m.ID,
                             DeviceID = m.DeviceID,
                             MapId = m.MapId,
                             XPercent = m.XPercent,
                             YPercent = m.YPercent,
                             WidthPercent = m.WidthPercent,
                             HeightPercent = m.HeightPercent,
                             ImgDevice = d.Image,
                         }).ToList();
            return model;
        }
        
    }
}

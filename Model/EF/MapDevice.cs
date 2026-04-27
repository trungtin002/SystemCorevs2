using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.EF
{
    [Table("MapDevice")]
    public class MapDevice
    {
        public long ID { get; set; }
        public string DeviceID { get; set; }
        public long MapId { get; set; }
        public string IpAddress { get; set; }
        public double XPercent { get; set; }
        public double YPercent { get; set; }
        public double WidthPercent { get; set; }
        public double HeightPercent { get; set; }
    }
    public class MapDeviceScale
    {
 
        public long ID { get; set; }
        public string DeviceID { get; set; }
        public string ImgDevice { get; set; }
        public string IpAddress { get; set; }
        public long MapId { get; set; }
        public double XPercent { get; set; }
        public double YPercent { get; set; }
        public double WidthPercent { get; set; }
        public double HeightPercent { get; set; }

    } 
}

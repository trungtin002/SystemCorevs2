using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.EF
{
    [Table("FactoryMaps")]
    public class FactoryMaps
    {
        public long ID { get; set; }
        public string Name { get; set; }    
        public string Map { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.EF
{
    [Table("Factory")]
    public partial class Factory
    {
        [Key]   
        public string Id { get; set; }
        public string NameFactory { get; set; }
        public string Description {  get; set; }
    }

}

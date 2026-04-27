using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.EF
{
    public partial class NotificationAccess : DbContext
    {
        public NotificationAccess(): base("name=Notification") 
        {
        
        }
        public virtual DbSet<Notification03> Notification03 { get; set; }
    }
}

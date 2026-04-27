using Model.EF;
using PagedList;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using System.Linq;
using System.Net.PeerToPeer;
using System.Text;
using System.Threading.Tasks;
using static System.Data.Entity.Infrastructure.Design.Executor;

namespace Model.Dao
{
    public class LogHistoryDao
    {
        DataAccess db = null;
        public LogHistoryDao() 
        {
            db = new DataAccess();
        }
        public void LogAllChanges<T>(string tableName, string typeId, T oldObj, T newObj, string user)
        {
            var props = typeof(T).GetProperties();
            if (newObj == null) return;

            foreach (var prop in props)
            {
                var oldValue = prop.GetValue(oldObj)?.ToString();
                var newValue = prop.GetValue(newObj)?.ToString();

                if (oldValue != newValue && newValue != null)
                {
                    db.LogHistories.Add(new LogHistory
                    {
                        
                        Type = tableName,
                        TypeID = typeId.ToString(),
                        ColumnName = prop.Name,
                        OldValue = oldValue,
                        NewValue = newValue,
                        UpdateBy = user,
                        UpdateDate = DateTime.Now
                    });
                    
                }
            }
            db.SaveChanges();
        }

       
    }
}

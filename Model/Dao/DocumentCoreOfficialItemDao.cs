using Model.EF;
using System;
using System.Collections.Generic;
using System.Linq;
using static iTextSharp.text.pdf.AcroFields;


namespace Model.Dao
{
    public class DocumentCoreOfficialItemDao
    {
        DataAccess db;
        public DocumentCoreOfficialItemDao()
        {
            db = new DataAccess();
        }
        public int CountDoc(string itemid)
        {
            var docId = new DocumentCoreOfficialItemDao().ViewDetail(itemid);
            var docGroup = new ItemSimilarDao().GetGroup(itemid);

            var ids1 = docGroup != null
                ? docGroup.DocGroupID.Split(',').Select(x => x.Trim())
                : Enumerable.Empty<string>();

            var ids2 = docId != null
                ? docId.DocId.Split(',').Select(x => x.Trim())
                : Enumerable.Empty<string>();

            var docIds = ids1.Concat(ids2).Distinct().ToList();
            var model = db.DocumentCoreGroups.Where(a => docIds.Contains(a.ID.ToString())).Count();
            
            return model;
        }
        public int CountDoc1(string itemID)
        {
            var item = db.DocumentCoreOfficialItems.FirstOrDefault(x => x.ItemID.Contains(itemID));
            if(item == null) return 0;
            return (item.DocId ?? "")
                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .Count();
          
        }
        public bool AddDocItem(string itemID, string docItem, string user)
        {
            try
            {
                var model = ViewDetail(itemID);
                if (model != null)
                {
                    model.DocId = docItem;
                }
                else
                {
                    var item = new DocumentCoreOfficialItem();
                    item.CreateDate = DateTime.Now;
                    item.CreateBy = user;
                    item.ItemID = itemID;
                    item.DocId = docItem;
                    db.DocumentCoreOfficialItems.Add(item);
                }
                db.SaveChanges();
                return true;
            }
            catch { return false; }
            
        }
        public DocumentCoreOfficialItem ViewDetail(string itemID) 
        {
            var model = db.DocumentCoreOfficialItems.FirstOrDefault(x => x.ItemID == itemID);
            if (model != null) return model;
            var itemSimilar = new ItemSimilarDao();
            var similar1 = itemSimilar.GetAll().FirstOrDefault(x => (x.ItemID1 == itemID ) );
            if (similar1 != null)
            {
                model = db.DocumentCoreOfficialItems.FirstOrDefault(x => x.ItemID == similar1.ItemID1);
            }
            return model;
        }
    }
}

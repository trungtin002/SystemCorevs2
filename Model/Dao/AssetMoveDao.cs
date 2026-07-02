using Model.EF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Dao
{
    public class AssetMoveDao
    {
        private DataAccess db = null;

        public AssetMoveDao()
        {
            db = new DataAccess();
        }

        public long Insert(AssetMove entity)
        {
            entity.CreateDate = DateTime.Now;
            db.AssetMoves.Add(entity);
            db.SaveChanges();
            return entity.ID;
        }
        public bool Update(AssetMove entity)
        {
            try
            {
                var assetMove = db.AssetMoves.Find(entity.ID);
                if (assetMove != null)
                {
                    assetMove.AssetID = entity.AssetID;
                    assetMove.Location1 = entity.Location1;
                    assetMove.Location2 = entity.Location2;
                    assetMove.Owner = entity.Owner;
                    assetMove.Comfirm = entity.Comfirm;
                    assetMove.ComfirmDate = entity.ComfirmDate;
                    assetMove.IsMoveOutGate = entity.IsMoveOutGate;
                    assetMove.GuardApproveOut = entity.GuardApproveOut;
                    assetMove.GuardOutDate = entity.GuardOutDate;
                    assetMove.GuardOutBy = entity.GuardOutBy;
                    assetMove.GuardApproveIn = entity.GuardApproveIn;
                    assetMove.GuardInDate = entity.GuardInDate;
                    assetMove.GuardInBy = entity.GuardInBy;
                    
                    db.SaveChanges();
                    return true;
                }
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool Delete(long id)
        {
            try
            {
                var assetMove = db.AssetMoves.Find(id);
                if (assetMove != null)
                {
                    db.AssetMoves.Remove(assetMove);
                    db.SaveChanges();
                    return true;
                }
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public List<AssetMove> ListAll()
        {
            return db.AssetMoves.OrderByDescending(x => x.CreateDate).ToList();
        }

        public List<AssetMove> ListByAssetId(string assetId)
        {
            // AsNoTracking: chỉ đọc, không cần EF theo dõi entity để tiết kiệm bộ nhớ
            return db.AssetMoves.AsNoTracking()
                .Where(x => x.AssetID == assetId)
                .OrderByDescending(x => x.CreateDate)
                .Take(10) // Giới hạn 10 bản ghi gần nhất
                .ToList();
        }

        public AssetMove GetById(long id)
        {
            return db.AssetMoves.FirstOrDefault(x => x.ID == id);
        }
        public object ListTransferLogsDto(string assetId)
        {
            var list = ListByAssetId(assetId);
            var ownerIds = list.Select(x => x.Owner).Where(x => !string.IsNullOrEmpty(x)).Distinct().ToList();
            var personDict = new PersonalDao().GetNamesByIds(ownerIds);
            return list.Select(x => new {
                x.ID,
                x.Location1,
                x.Location2,
                FormattedDate = x.CreateDate.ToString("dd/MM/yyyy"),
                x.CreateBy,
                OwnerName = (!string.IsNullOrEmpty(x.Owner) && personDict.ContainsKey(x.Owner)) ? personDict[x.Owner] : x.Owner,
                x.Comfirm,
                x.Owner
            }).ToList();
        }

        // Lấy danh sách giao dịch qua cổng cho bảo vệ (Paging, No-tracking, Server-side filtering)
        public List<GateTransferDto> ListGateTransfers(string searchString, int page, int pageSize, out int totalCount)
        {
            // Lọc phía Server: chỉ lấy bản ghi cần chuyển qua cổng
            var query = db.AssetMoves.AsNoTracking().Where(x => x.IsMoveOutGate);

            if (!string.IsNullOrEmpty(searchString))
            {
                searchString = searchString.Trim().ToLower();
                
                // Left join với Assets đề phòng trường hợp AssetID không tìm thấy
                var queryJoined = from m in query
                                  join a in db.Assets.AsNoTracking() on m.AssetID equals a.ID into joinedAsset
                                  from a in joinedAsset.DefaultIfEmpty()
                                  where m.AssetID.ToLower().Contains(searchString) || 
                                        (a != null && a.AssetName.ToLower().Contains(searchString)) ||
                                        m.Location2.ToLower().Contains(searchString)
                                  select new { m, AssetName = a != null ? a.AssetName : "N/A" };

                totalCount = queryJoined.Count();

                // Phân trang bằng Skip/Take và sắp xếp thời gian tạo mới nhất
                var pagedList = queryJoined
                    .OrderByDescending(x => x.m.CreateDate)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                var ownerIds = pagedList.Select(x => x.m.Owner).Where(x => !string.IsNullOrEmpty(x)).Distinct().ToList();
                var personDict = new PersonalDao().GetNamesByIds(ownerIds);

                return pagedList.Select(x => new GateTransferDto
                {
                    ID = x.m.ID,
                    AssetID = x.m.AssetID,
                    AssetName = x.AssetName,
                    Location1 = x.m.Location1,
                    Location2 = x.m.Location2,
                    CreateDate = x.m.CreateDate,
                    CreateBy = x.m.CreateBy,
                    Owner = x.m.Owner,
                    OwnerName = (!string.IsNullOrEmpty(x.m.Owner) && personDict.ContainsKey(x.m.Owner)) ? personDict[x.m.Owner] : x.m.Owner,
                    Comfirm = x.m.Comfirm,
                    ComfirmDate = x.m.ComfirmDate,
                    IsMoveOutGate = x.m.IsMoveOutGate,
                    GuardApproveOut = x.m.GuardApproveOut,
                    GuardOutDate = x.m.GuardOutDate,
                    GuardOutBy = x.m.GuardOutBy,
                    GuardApproveIn = x.m.GuardApproveIn,
                    GuardInDate = x.m.GuardInDate,
                    GuardInBy = x.m.GuardInBy
                }).ToList();
            }
            else
            {
                var queryJoined = from m in query
                                  join a in db.Assets.AsNoTracking() on m.AssetID equals a.ID into joinedAsset
                                  from a in joinedAsset.DefaultIfEmpty()
                                  select new { m, AssetName = a != null ? a.AssetName : "N/A" };

                totalCount = queryJoined.Count();

                var pagedList = queryJoined
                    .OrderByDescending(x => x.m.CreateDate)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                var ownerIds = pagedList.Select(x => x.m.Owner).Where(x => !string.IsNullOrEmpty(x)).Distinct().ToList();
                var personDict = new PersonalDao().GetNamesByIds(ownerIds);

                return pagedList.Select(x => new GateTransferDto
                {
                    ID = x.m.ID,
                    AssetID = x.m.AssetID,
                    AssetName = x.AssetName,
                    Location1 = x.m.Location1,
                    Location2 = x.m.Location2,
                    CreateDate = x.m.CreateDate,
                    CreateBy = x.m.CreateBy,
                    Owner = x.m.Owner,
                    OwnerName = (!string.IsNullOrEmpty(x.m.Owner) && personDict.ContainsKey(x.m.Owner)) ? personDict[x.m.Owner] : x.m.Owner,
                    Comfirm = x.m.Comfirm,
                    ComfirmDate = x.m.ComfirmDate,
                    IsMoveOutGate = x.m.IsMoveOutGate,
                    GuardApproveOut = x.m.GuardApproveOut,
                    GuardOutDate = x.m.GuardOutDate,
                    GuardOutBy = x.m.GuardOutBy,
                    GuardApproveIn = x.m.GuardApproveIn,
                    GuardInDate = x.m.GuardInDate,
                    GuardInBy = x.m.GuardInBy
                }).ToList();
            }
        }

        // Bảo vệ xác nhận tài sản chuyển ra cổng
        public bool GuardCheckOut(long id, string guardUser)
        {
            try
            {
                var assetMove = db.AssetMoves.Find(id);
                if (assetMove != null)
                {
                    assetMove.GuardApproveOut = true;
                    assetMove.GuardOutDate = DateTime.Now;
                    assetMove.GuardOutBy = guardUser;
                    db.SaveChanges();
                    return true;
                }
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }

        // Bảo vệ xác nhận tài sản chuyển vào cổng
        public bool GuardCheckIn(long id, string guardUser)
        {
            try
            {
                var assetMove = db.AssetMoves.Find(id);
                if (assetMove != null)
                {
                    assetMove.GuardApproveIn = true;
                    assetMove.GuardInDate = DateTime.Now;
                    assetMove.GuardInBy = guardUser;
                    db.SaveChanges();
                    return true;
                }
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}

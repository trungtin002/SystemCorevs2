using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.PeerToPeer;
using System.Security.Cryptography.Pkcs;
using System.Text;
using System.Text.RegularExpressions;
using Model.EF;
using Model.View;
using PagedList;
namespace Model.Dao
{
    public class UserDao
    {
        DataAccess db = null;
        public UserDao()
        {
            db = new DataAccess();
        }
        public User ViewDetail2(string codeid)
        {
            try
            {
                var user = db.Users.FirstOrDefault(x => x.CodeID == codeid);
                return user != null ? user : null;
            }
            catch { return null; }
        }
        public string GetNameID(string username)
        {
            try
            {
                var user = db.Users.Find(username);

                return user.FullName +" - " + user.CodeID;
            }
            catch { return ""; }
        }
        public bool UpdateToken(string token, string username)
        {
            try
            {
                var user = db.Users.Find(username);
                user.Token = token;
                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public IEnumerable<UserAPI> GetAllUserAPI()
        {
            var model = from a in db.Users
                        join b in db.Personals
                        on a.CodeID equals b.ID
                        where b.Status == true
                        select new UserAPI { Username = a.Username, Name = b.Name, CodeID = b.ID, Img = b.Image };
            return model.OrderBy(x => x.CodeID);
        }

        public string GetAllEmail(List<string> listId)
        {
            var userIDs = new PersonalGroupDao().GetAllPersonal(listId);
            var emails = db.Users.Where(x=>userIDs.Contains(x.CodeID) && !string.IsNullOrEmpty(x.Email) && x.Email.Contains("@")).Distinct().Select(x=>x.Email).ToList();
            return string.Join(",", emails);
        }
        public string GetEmailByUserName(List<string> listId)
        {
            var emails = db.Users.Where(x => listId.Contains(x.Username) && !string.IsNullOrEmpty(x.Email) && x.Email.Contains("@")).Select(x => x.Email).ToList();
            return string.Join(",", emails);
        }

        public string Insert(User entity)
        {
            try
            {
                entity.Status = true;
                entity.CreateDate = DateTime.Today;
                db.Users.Add(entity);
                db.SaveChanges();
                return entity.Username;
            }
            catch { return "error"; }
        }
        public string GetUserByCode(string PerCode)
        {
            try
            {
                return db.Users.Where(x => x.CodeID == PerCode).FirstOrDefault().Username;
            }
            catch (Exception)
            {
                return "";
            }

        }
        public Dropdownlist5 MyCostCenter(string userName)
        {

            var model = (from a in db.Users
                         join b in db.Personals
                             on a.CodeID equals b.ID
                         join c in db.PersonalGroups
                         on b.GroupID equals c.ID
                         where a.Username == userName
                         select new Dropdownlist5
                         {
                             ID = b.GroupID,
                             Name = c.CostID,
                         });

            return model.FirstOrDefault();
        }
        public IEnumerable<Dropdownlist2> DropdrowlistAllUser()
        {
            var model = (from a in db.Users
                         orderby a.Status descending, a.Username
                         select new Dropdownlist2
                         {
                             ID = a.Username,
                             Name = a.Username + " - " + a.FullName + (a.Status ? "Enable" : "Disable"),
                         });
            return model.ToList();
        }
        public List<Dropdownlist2> MyNV(string maNV)
        {
            var model = (from a in db.Users
                         join b in db.Personals
                             on a.CodeID equals b.ID
                         join c in db.PersonalGroups
                         on b.GroupID equals c.ID
                         where (c.Sep1 == maNV || c.Sep2 == maNV || c.Sep3 == maNV || c.Sep4 == maNV) & a.Username != "admin"
                         orderby b.Status descending
                         select new Dropdownlist2
                         {
                             ID = a.Username,
                             Name = b.Name + "-" + (b.Status ? "" : "(đã nghỉ)") + " " + b.ID,
                         });

            return model.ToList();
        }
        public List<Dropdownlist2> ListNVBP(long iddep)
        {
            var model = (from a in db.Users
                         where a.Status == true && a.DeID == iddep
                         select new Dropdownlist2
                         {
                             ID = a.Username,
                             Name = a.FullName,
                         });

            return model.ToList();
        }
        public bool Update(User entity)
        {
            try
            {
                var user = db.Users.Find(entity.Username);
                user.FullName = entity.FullName;
                user.Password = entity.Password;
                user.IsMM = entity.IsMM;
                user.CodeID = entity.CodeID;
                user.Email = entity.Email;
                user.DeID = entity.DeID;      
                user.Status = entity.Status;
                user.BossPer = entity.BossPer;
                db.SaveChanges();
                return true;
            }
            catch 
            {
                return false;
            }

        }
        public bool UpdateMyFriend(string username, string friend)
        {
            try
            {
                var user = db.Users.Find(username);
                user.MyFriend = friend;

                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }

        }
        public bool IsBOSS(string userBOSS, string userNV)
        {
            try
            {
                var uNV1 = db.Users.Find(userNV);

                if (uNV1.BossPer != null)
                {
                    if (uNV1.BossPer == userBOSS)
                    { return true; }
                    else
                    {
                        var uNV2 = db.Users.Find(uNV1.BossPer);
                        if (uNV2.BossPer != null)
                        {
                            if (uNV2.BossPer == userBOSS)
                            { return true; }
                            else
                            {
                                var uNV3 = db.Users.Find(uNV2.BossPer);
                                if (uNV3.BossPer != null)
                                {
                                    if (uNV3.BossPer == userBOSS)
                                    { return true; }
                                    else
                                    { return false; }
                                }
                                else
                                { return false; }
                            }
                        }
                        else
                        { return false; }
                    }
                }
                else
                { return false; }

            }
            catch (Exception)
            {
                return false;
            }

        }
        public bool MyTBPorBGD(string userBOSS, string userNV)
        {
            try
            {
                string maNV = db.Users.Find(userNV).CodeID; //A800
                string maBO = db.Users.Find(userBOSS).CodeID;//A001
                var perNV = db.Personals.Find(maNV);
                var groNV = db.PersonalGroups.Find(perNV.GroupID);

                if ((maBO == groNV.Sep2) || (maBO == groNV.Sep3) || (maBO == groNV.Sep4))
                {
                    return true;
                }
                else
                { return false; }

            }
            catch (Exception)
            {
                return false;
            }

        }

        public string GetmyTBP(string userNV)
        {
            try
            {
                string maNV = db.Users.Find(userNV).CodeID; //A800              
                var perNV = db.Personals.Find(maNV);
                var groNV = db.PersonalGroups.Find(perNV.GroupID);
                string maTBP = groNV.Sep2;
                string userTBP = db.Users.Where(x => x.CodeID == maTBP).FirstOrDefault().Username;

                return userTBP;

            }
            catch (Exception)
            {
                return null;
            }
        }
        public string GetmyBOSS(string userNV)
        {
            try
            {
                return db.Users.Find(userNV).BossPer;
            }
            catch
            {
                return null;
            }
        }
        public string GetImage(string userNV)
        {
            try
            {
                string manv = db.Users.Find(userNV).CodeID;
                var kq = db.Personals.Find(manv).Image;
                if (kq == null || kq == "" || kq.Length < 9)
                { kq = "../../../Assets/theme3/dist/img/user.png"; }
                return kq;
            }
            catch (Exception)
            {
                return null;
            }
        }
        public IEnumerable<User> GetListAllUser(List<string> listId)
        {
            return db.Users.Where(x => listId.Contains(x.Username) && !string.IsNullOrEmpty(x.Email) && x.Email.Contains("@")).ToList();
        }
        public bool ChangePassword(string userName, string pass)
        {
            try
            {
                var user = db.Users.Find(userName);
                user.Password = pass;
                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }

        }
        public IEnumerable<User> ListAllPaging1(string searchString, int page, int pageSize)
        {
            IQueryable<User> model = db.Users;
            if (!string.IsNullOrEmpty(searchString))
            {
                model = model.Where(x => x.Username.Contains(searchString) || x.FullName.Contains(searchString));
            }

            return model.OrderByDescending(x => x.CreateDate).ToPagedList(page, pageSize);
        }
        public IEnumerable<User> ListAllPaging2(string searchString, int page, int pageSize, string userName)
        {
            IQueryable<User> model = db.Users.Where(x => x.Username == userName);
            if (!string.IsNullOrEmpty(searchString))
            {
                model = model.Where(x => x.Username.Contains(searchString));
            }

            return model.OrderByDescending(x => x.CreateDate).ToPagedList(page, pageSize);
        }
        public User ViewDetail(string userName)
        {
            return db.Users.Find(userName);
        }
        public string GetIDName(string userName)
        {
            try
            {
                var item = db.Users.Find(userName);
                return "(" + item.Username + ") " + item.FullName;
            }
            catch { return ""; }
        }
        public int Login(string userName, string passWord, bool isLoginAdmin = false)
        {

            try
            {
                var manv = db.Users.Find(userName).CodeID;
                var ngaynghi = db.Personals.Find(manv).EndDate;
                bool conlam = db.Personals.Find(manv).Status;
                if (conlam == true || (conlam == false && ngaynghi > DateTime.Now))
                {
                    var result = db.Users.SingleOrDefault(x => x.Username == userName);
                    if (result == null)
                    {
                        return 0;
                    }
                    else
                    {
                        if (result.Status == false)
                        {
                            return -1;
                        }
                        else
                        {
                            if (result.Password == passWord)
                            {                               
                                return 1;
                            }
                            else
                            {
                                return -2;
                            }
                        }
                    }
                }
                else
                { return -3; }
            }
            catch
            {
                return -1;
            }

        }
        public bool ChangeStatus(string userName)
        {
            var user = db.Users.Find(userName);
            user.Status = !user.Status;
            db.SaveChanges();
            return user.Status;
        }
        public bool ChangeOffMail(string userName)
        {
            var user = db.Users.Find(userName);
            user.OffMail = !user.OffMail;
            db.SaveChanges();
            return user.OffMail;
        }
        public bool Delete(string userName)
        {
            try
            {
                var user = db.Users.Find(userName);
                db.Users.Remove(user);
                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }

        }
        public bool CheckUserName(string userName)
        {
            return db.Users.Count(x => x.Username == userName) > 0;
        }
        public bool CheckIsMM(string userName)
        {
            return db.Users.Where(x => x.Username == userName).FirstOrDefault().IsMM;
        }
        public bool CheckUserMM(string userName)
        {
            return db.Users.Find(userName).IsMM;
        }
        public bool CheckMMBOD(string userName)
        {
            try
            {
                var manv = db.Users.Find(userName).CodeID;
                string level = db.Personals.Find(manv).GroupID2;
                if (level == "1" || level == "2" || level == "3")
                    return true;
                else
                    return false;
            }
            catch (Exception)
            {
                return false;
            }

        }

        public bool CheckEmail(string email)
        {
            return db.Users.Count(x => x.Email == email) > 0;
        }
        public User GetById(string userName)
        {
            return db.Users.SingleOrDefault(x => x.Username == userName);
        }
        public UserView1 ViewInfo1(string userName)
        {
            try
            {
                var manv = db.Users.Find(userName).CodeID;
                var per = db.Personals.Find(manv);
                var group = db.PersonalGroups.Find(per.GroupID);
                var model = new UserView1()
                {
                    FullName = per.Name,
                    DepartmentName = group.Name,
                };
                return model;
            }
            catch { return null; }

        }
        
        public InfoUser1 GetInfoSendMailUser(string userName)
        {
            try
            {
                var user = db.Users.Find(userName);
                var per = db.Personals.Find(user.CodeID);
                var group = db.PersonalGroups.Find(per.GroupID);
                var model = new InfoUser1()
                {
                    UserName = userName,
                    FullName = per.Name,
                    DepartmentName = group.Name,
                    Email = user.Email,
                };
                return model;
            }
            catch { return null; }


        }
        public InfoUser1 GetInfoSendMailHORecruiment()
        {

            var model = (from a in db.Users
                         join b in db.Departments
                             on a.DeID equals b.ID
                         where a.DeID == 4 && a.Level == "Trưởng Phòng"
                         select new InfoUser1
                         {
                             UserName = a.Username,
                             FullName = a.FullName,
                             DepartmentName = b.Name,
                             Email = a.Email,
                         });

            return model.ToList()[0];
        }
        public InfoUser1 GetInfoSendMailTPHCNS()
        {

            var model = (from a in db.Users
                         join b in db.Personals
                             on a.CodeID equals b.ID
                         where b.GroupID == 7 && a.Level == "Trưởng Phòng"
                         select new InfoUser1
                         {
                             UserName = a.Username,
                             FullName = a.Username,
                             DepartmentName = "HÀNH CHÍNH NHÂN SỰ",
                             Email = a.Email,
                         });

            return model.ToList()[0];
        }

        public InfoUser1 GetInfoSendMailHODUseraaa(string userName)
        {
            try
            {
                var user = db.Users.Find(userName);
                var per = db.Personals.Find(user.CodeID);
                var group = db.PersonalGroups.Find(per.GroupID);
                var per2 = db.Personals.Find(user.CodeID);
                var user2 = db.Users.Find(userName);
                var model = new InfoUser1()
                {
                    UserName = userName,
                    FullName = per.Name,
                    DepartmentName = group.Name,
                    Email = user.Email,
                };
                return model;
            }
            catch { return null; }

            //var DepartID = ViewDetail(userName).DeID;
            //var model = (from a in db.Users
            //             join b in db.Departments
            //                 on a.DeID equals b.ID
            //             where a.DeID == DepartID && a.Level == "Trưởng Phòng"
            //             select new InfoUser1
            //             {
            //                 FullName = a.FullName,
            //                 DepartmentName = b.Name,
            //                 Email = a.Email,
            //             });

            //return model.ToList()[0];
        }
        public InfoUser2 GetHODUser(string userName)
        {
            var DepartID = ViewDetail(userName).DeID;
            var model = (from a in db.Users
                         join b in db.Departments
                             on a.DeID equals b.ID
                         where a.DeID == DepartID && a.Level == "Trưởng Phòng" && a.Status == true
                         select new InfoUser2
                         {
                             UserName = a.Username,
                         });

            return model.ToList()[0];
        }
        public bool GetHODUser(string userB, string userL)
        {
            var MaNV = ViewDetail(userL).CodeID;
            var MaNVSep = ViewDetail(userB).CodeID;
            var MaNhom = db.Personals.Find(MaNV).GroupID;
            string Sep2 = db.PersonalGroups.Find(MaNhom).Sep2;
            if (MaNVSep == Sep2)
                return true;
            else
                return false;
        }
        public bool CheckSupervisor(string userB, string userL)
        {
            var MaNV = ViewDetail(userL).CodeID;
            var MaNVSep = ViewDetail(userB).CodeID;
            var MaNhom = db.Personals.Find(MaNV).GroupID;
            string Sep2 = db.PersonalGroups.Find(MaNhom).Sep2;
            string Sep3 = db.PersonalGroups.Find(MaNhom).Sep3;
            string Sep4 = db.PersonalGroups.Find(MaNhom).Sep4;
            if (MaNVSep == Sep2 || MaNVSep == Sep3 || MaNVSep == Sep4)
                return true;
            else
                return false;
        }
        public bool AppovalIO(string userB, string userL)
        {
            var MaNV = ViewDetail(userL).CodeID;
            var MaNVSep = ViewDetail(userB).CodeID;
            var MaNhom = db.Personals.Find(MaNV).GroupID;
            string Sep2 = db.PersonalGroups.Find(MaNhom).Sep2;
            string QL4 = db.PersonalGroups.Find(MaNhom).QL4;
            string QL5 = db.PersonalGroups.Find(MaNhom).QL5;
            if (MaNVSep == Sep2 || MaNVSep == QL4 || MaNVSep == QL5)
                return true;
            else
                return false;
        }
        public bool AppovalIO2(string userB, string manvL)
        {
            var MaNVSep = ViewDetail(userB).CodeID;
            var MaNhom = db.Personals.Find(manvL).GroupID;
            string Sep2 = db.PersonalGroups.Find(MaNhom).Sep2;
            string Sep3 = db.PersonalGroups.Find(MaNhom).Sep3;
            string Sep4 = db.PersonalGroups.Find(MaNhom).Sep4;
            string QL4 = db.PersonalGroups.Find(MaNhom).QL4;
            string QL5 = db.PersonalGroups.Find(MaNhom).QL5;
            if (MaNVSep == Sep2 || MaNVSep == QL4 || MaNVSep == QL5 || MaNVSep == Sep3 || MaNVSep == Sep4)
                return true;
            else
                return false;
        }
        //public bool GetTBPUser(string userB, string userL)
        //{
        //    var GroupID = ViewDetail(userL).GroupID;
        //    string Sep2 = db.Departments.Find(DepartID).Sep2;
        //    if (userB == Sep2)
        //        return true;
        //    else
        //        return false;
        //}
        public string GetTBPHCNS()
        {
            return db.Departments.Find(4).Sep2;
        }
        public IEnumerable<string> GetBOSSUser(string userName)
        {
            var DepartID = ViewDetail(userName).DeID;
            var model = (from a in db.Users
                         join b in db.Departments
                             on a.DeID equals b.ID
                         where a.DeID == DepartID && a.IsMM == true && a.Status == true
                         select a.Username);

            return model.ToList();
        }
        public IEnumerable<UserView2> ListUserHeadMaintenance()
        {
            var model = (from a in db.Users
                         where (a.DeID == 1 || a.DeID == 11) && (a.Level == "Trưởng Phòng" || a.Level == "Tổ Trưởng") && a.Status == true
                         select new UserView2
                         {
                             UserName = a.Username,
                             FullName = a.FullName,
                         });

            return model.ToList();
        }
        public IEnumerable<UserView2> ListInferiorUser2(string username)
        {
            var model = (from a in db.Users
                         where a.BossPer == username && a.Status == true
                         select new UserView2
                         {
                             UserName = a.Username,
                             FullName = a.FullName,
                         });

            return model.ToList();
        }
        public IEnumerable<UserView2> ListInferiorUser(string username)
        {
            var temp = db.Departments.Where(x => x.Sep1 == username || x.Sep2 == username || x.Sep3 == username).Select(x => x.ID);
            var model = (from a in db.Users
                         where a.Status == true && temp.Contains(a.DeID)
                         select new UserView2
                         {
                             UserName = a.Username,
                             FullName = a.FullName,
                         });

            return model.ToList();
        }
        public IEnumerable<UserView2> ListUserMM()
        {
            var model = (from a in db.Users
                         where a.IsMM == true
                         select new UserView2
                         {
                             UserName = a.Username,
                             FullName = a.FullName,
                         });

            return model.ToList();
        }
        public int CountUserMM()
        {
            return db.Users.Where(x => x.Status == true && x.IsMM == true).Count();
        }
        public IEnumerable<UserView2> ListUserMaintenance()
        {
            var model = (from a in db.Users
                         where (a.DeID == 1 || a.DeID == 11) && a.Status == true
                         select new UserView2
                         {
                             UserName = a.Username,
                             FullName = a.FullName,
                         });
            //model.ToList();
            //model.Join(new UserView2() { UserName = "khong ro", FullName = "chua ro", });
            return model.ToList();
        }
        public IEnumerable<UserView2> ListAllUser()
        {
            var model = (from a in db.Users
                         where a.Status == true
                         select new UserView2
                         {
                             UserName = a.Username,
                             FullName = a.FullName,
                         });
            return model.ToList();
        }
        public IEnumerable<UserView2> ListAllUser2()
        {
            var model = (from a in db.Users
                         join b in db.Departments
                            on a.DeID equals b.ID
                         where a.Status == true
                         orderby a.DeID descending
                         select new UserView2
                         {
                             UserName = a.Username,
                             FullName = b.Name + " - " + a.FullName,
                         });
            return model.ToList();
        }
        public List<Dropdownlist2> ListAllUser3()
        {
            var model = (from a in db.Users
                         join b in db.Personals
                             on a.CodeID equals b.ID
                         where a.Username != "admin"
                         orderby b.Status descending
                         select new Dropdownlist2
                         {
                             ID = a.Username,
                             Name = b.Name + "-" + (b.Status ? "" : "(đã nghỉ)") + " " + b.ID,
                         });

            return model.ToList();
        }
        public List<Dropdownlist2> ListAllUser4()
        {
            var model = (from a in db.Users
                         join b in db.Personals
                             on a.CodeID equals b.ID
                         where a.Username != "admin"
                         orderby b.Status descending
                         select new Dropdownlist2
                         {
                             ID = b.ID,
                             Name = b.Name + "-" + (b.Status ? "" : "(đã nghỉ)") + " " + b.ID,
                         });

            return model.ToList();
        }

        public List<Dropdownlist2> ListAllUser5(bool danghi)
        {

            if (danghi)
            {
                var model = (from a in db.Users
                             join b in db.Personals
                                 on a.CodeID equals b.ID
                             join c in db.PersonalGroups
                                 on b.GroupID equals c.ID
                             where a.Username != "admin"
                             orderby c.ID, b.Status descending
                             select new Dropdownlist2
                             {
                                 ID = a.Username,
                                 Name = (b.Status ? "" : "(đã nghỉ)") + " " + b.Name + "-" + b.ID + "-" + c.Name,
                             });
                return model.ToList();
            }
            else
            {
                var model = (from a in db.Users
                             join b in db.Personals
                                 on a.CodeID equals b.ID
                             join c in db.PersonalGroups
                                 on b.GroupID equals c.ID
                             where a.Username != "admin" && (b.Status == true || (b.Status == false && b.EndDate != null && b.EndDate > DateTime.Today))
                             orderby c.ID descending
                             select new Dropdownlist2
                             {
                                 ID = a.Username,
                                 Name = b.Name + "-" + b.ID + "-" + c.Name,
                             });
                return model.ToList();
            }


        }
        public List<Dropdownlist2> ListAllUser6(bool danghi)
        {

            if (danghi)
            {
                var model = (from a in db.Users
                             join b in db.Personals
                                 on a.CodeID equals b.ID
                             join c in db.Positions
                                 on b.IDPosition equals c.ID
                             where a.Username != "admin"
                             orderby c.ID, b.Status descending
                             select new Dropdownlist2
                             {
                                 ID = a.Username,
                                 Name = (b.Status ? "" : "(đã nghỉ)") + " " + b.Name + "-" + b.ID + "-" + c.Name,
                             });
                return model.ToList();
            }
            else
            {
                var model = (from a in db.Users
                             join b in db.Personals
                                 on a.CodeID equals b.ID
                             join c in db.Positions
                                 on b.IDPosition equals c.ID
                             where a.Username != "admin" && (b.Status == true || (b.Status == false && b.EndDate != null && b.EndDate > DateTime.Today))
                             orderby c.ID descending
                             select new Dropdownlist2
                             {
                                 ID = a.Username,
                                 Name = b.Name + "-" + b.ID + "-" + c.Name,
                             });
                return model.ToList();
            }


        }

        public int GetLevel(string user)
        {
            int t1 = db.Departments.Where(x => x.Sep3 == user).ToList().Count;
            int t2 = db.Departments.Where(x => x.Sep1 == user).ToList().Count;
            int t3 = db.Departments.Where(x => x.Sep2 == user).ToList().Count;
            if (t1 > 0)
            { return 1; }
            else
            {
                if (t2 > 0)
                { return 2; }
                else
                {
                    if (t3 > 0)
                    { return 3; }
                    else
                    {
                        return 4;
                    }
                }
            }
        }
        public User FindUser(string id)
        {
            return db.Users.FirstOrDefault(x=>x.Username == id);
        }

    }
}

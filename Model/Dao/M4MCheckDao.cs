using Model.EF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Dao
{
    public class M4MCheckDao
    {
        DataAccess db = null;
        public M4MCheckDao()
        {
            db = new DataAccess();
        }
        public bool CheckYesNo(long questionId, bool yesno, long requestId, string user)
        {
            try
            {
                var existingCheck = db.M4MChecks.FirstOrDefault(x => x.RequestID == requestId && x.QuestionID == questionId);

                if (existingCheck != null)
                {

                    existingCheck.CheckQuestion = yesno;
                    existingCheck.ModifyDate = DateTime.Now;
                    existingCheck.ModifyBy = user;
                }
                else
                {

                    var check = new M4MCheck
                    {
                        RequestID = requestId,
                        QuestionID = questionId,
                        CheckQuestion = yesno,
                        CreateDate = DateTime.Now,
                        CreateBy = user
                    };
                    db.M4MChecks.Add(check);
                }
                db.SaveChanges();
                return true;
            }
            catch (Exception ex) 
            {
                
                return false;
            }
            
        }
    }
}

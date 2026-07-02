using System;

namespace Model.View
{
    public class TrainingExamPlanView
    {
        public long ID { get; set; }
        public string MaNV { get; set; }
        public string EmployeeName { get; set; }
        public string DepartmentName { get; set; }
        public string PositionName { get; set; }
        public long IDExam { get; set; }
        public string ExamName { get; set; }
        public DateTime Deadline { get; set; }
        public bool Status { get; set; } // true: đã làm, false: chưa làm
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
    }

    public class UserTrainingDashboardView
    {
        public string EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public string DepartmentName { get; set; }
        public string PositionName { get; set; }

        // Counts
        public int CompletedExamsCount { get; set; }
        public int PendingExamsCount { get; set; }
        public int OverdueExamsCount { get; set; }
        public int ReadDocsCount { get; set; }
        public int UnreadDocsCount { get; set; }

        // Detailed Lists
        public System.Collections.Generic.List<UserExamDetail> CompletedExams { get; set; }
        public System.Collections.Generic.List<UserExamDetail> PendingExams { get; set; }
        public System.Collections.Generic.List<UserExamDetail> OverdueExams { get; set; }
        public System.Collections.Generic.List<UserDocDetail> ReadDocs { get; set; }
        public System.Collections.Generic.List<UserDocDetail> UnreadDocs { get; set; }
        public System.Collections.Generic.List<UserExamDetail> SearchResults { get; set; }
    }

    public class UserExamDetail
    {
        public long ID { get; set; }
        public long ExamID { get; set; }
        public string ExamName { get; set; }
        public DateTime Deadline { get; set; }
        public System.Collections.Generic.List<DocumentView2> ListDoc { get; set; }
    }

    public class UserDocDetail
    {
        public long DocID { get; set; }
        public string DocName { get; set; }
        public string Link { get; set; }
        public string Link2 { get; set; }
    }

    public class TrainerTrainingDashboardView
    {
        public int CurrentYear { get; set; }
        public int TotalAssignedExams { get; set; }
        public int TotalCompletedExams { get; set; }
        public int TotalOverdueExams { get; set; }
        public double OverallCompletionRate { get; set; }

        public System.Collections.Generic.List<LateEmployeeDetail> LateEmployees { get; set; }
        public System.Collections.Generic.List<DepartmentStatDetail> DepartmentStats { get; set; }
        public System.Collections.Generic.List<ExamStatDetail> ExamsInYear { get; set; }
    }

    public class LateEmployeeDetail
    {
        public string EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public string DepartmentName { get; set; }
        public string ExamName { get; set; }
        public DateTime Deadline { get; set; }
    }

    public class DepartmentStatDetail
    {
        public long DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public int AssignedCount { get; set; }
        public int CompletedCount { get; set; }
        public int OverdueCount { get; set; }
        public double CompletionRate { get; set; }
    }

    public class ExamStatDetail
    {
        public long ExamId { get; set; }
        public string ExamName { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public int CountTime { get; set; }
        public int Benchmark { get; set; }
        public int AssignedEmployeesCount { get; set; }
    }

    public class TrainingExamPlanEmployeeDetailView
    {
        public long PlanID { get; set; }
        public string EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public string DepartmentName { get; set; }
        public DateTime Deadline { get; set; }
        public bool Status { get; set; }
        public bool IsOverdue { get; set; }
        public int? Score { get; set; }
        public DateTime? CompletedDate { get; set; }
    }
}


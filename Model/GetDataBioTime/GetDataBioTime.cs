using Model.EFBioTime;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Model.GetDataBioTime.GetDataBioTime;

namespace Model.GetDataBioTime
{
    public class GetDataBioTime
    {
        private List<Employee> employees;
        private List<OverTime> overTimes;
        private List<Iclock_transaction> iclockTransactions;
        private List<TemporarySchedule> temporarySchedules;
        private List<TimeInterval> timeIntervals;
        private List<AttEmployee> attEmployees;
        private List<AttDepartmentSchedule> attDepartmentSchedule;
        private List<AttAttSchedule> attAttSchedules;
        private List<EmpolyeeSchedule> empolyeeSchedules;
        private List<GroupSchedule> groupSchedules;

        public GetDataBioTime()
        {
            employees = new List<Employee>();
            overTimes = new List<OverTime>();
            iclockTransactions = new List<Iclock_transaction>();
            temporarySchedules = new List<TemporarySchedule>();
            timeIntervals = new List<TimeInterval>();
            attEmployees = new List<AttEmployee>();
            attDepartmentSchedule = new List<AttDepartmentSchedule>();
            attAttSchedules = new List<AttAttSchedule>();
            empolyeeSchedules = new List<EmpolyeeSchedule>();
            groupSchedules = new List<GroupSchedule>();
        }
      
            //Hàm kết nối database
            public SqlConnection OpenConnection(string connectionString)
            {
                SqlConnection conn = new SqlConnection(connectionString);
                conn.Open();
                return conn;
            }
        
        //Lấy thông tin set ca làm việc đặc biệt cho một nhân viên
        public List<AttAttSchedule> GetAttAttSchedules(SqlConnection conn, string month, string year)
        {
            string query = @"select p.emp_code,
	                            a.shift_id
                            from att_attschedule a
                            join personnel_employee p on a.employee_id = p.id
                            where month(end_date) <= @month and YEAR(end_date) <= @year";
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@month", int.Parse(month));
                cmd.Parameters.AddWithValue("@year", int.Parse(year));
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        AttAttSchedule attSchedule = new AttAttSchedule()
                        {

                            emp_id = reader["emp_code"].ToString(),
                            shift_id = reader["shift_id"].ToString()
                        };
                        attAttSchedules.Add(attSchedule);
                    }
                }
            }
            return attAttSchedules;
        }
        public List<GroupSchedule> GetGroupSchedules(SqlConnection conn)
        {
            string query = @"
                SELECT g.start_date,
	                g.end_date,
	                g.group_id,
	                s.shift_id,
	                s.time_interval_id
                FROM att_groupschedule g
                join att_shiftdetail s on g.shift_id = s.shift_id
            ";
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        GroupSchedule groupSchedule = new GroupSchedule
                        {
                            GroupID = reader["group_id"].ToString(),
                            ShiftID = reader["shift_id"].ToString(),
                            StartDate = Convert.ToDateTime(reader["start_date"]).ToString("yyyy-MM-dd HH:mm"),
                            EndDate = Convert.ToDateTime(reader["end_date"]).ToString("yyyy-MM-dd HH:mm"),
                            TimeIntervalID = reader["time_interval_id"].ToString(),
                        };
                        groupSchedules.Add(groupSchedule);
                    };

                }
            }
            return groupSchedules;
        }
        public List<EmpolyeeSchedule> GetEmpolyeeSchedules(SqlConnection conn)
        {
            string query = @"
                select DISTINCT 
	                p.emp_code,
	                e.start_date,
	                e.end_date,
	                d.time_interval_id
                from att_attschedule e
                join att_attshift a on e.shift_id = a.id
                join att_shiftdetail d on d.shift_id = a.id
                join personnel_employee p on e.employee_id = p.id                
            ";
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {


                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        EmpolyeeSchedule empolyeeSchedule = new EmpolyeeSchedule
                        {
                            EmpCode = reader["emp_code"].ToString(),
                            StartDate = Convert.ToDateTime(reader["start_date"]).ToString("yyyy-MM-dd HH:mm"),
                            EndDate = Convert.ToDateTime(reader["end_date"]).ToString("yyyy-MM-dd HH:mm"),
                            TimeIntervalId = reader["time_interval_id"].ToString()

                        };
                        empolyeeSchedules.Add(empolyeeSchedule);
                    };

                }
            }
            return empolyeeSchedules;
        }

        public List<AttEmployee> GetAttEmployees(SqlConnection conn)
        {
            string query = @"
                select e.emp_id ,e.group_id, emp.emp_code
                    from att_attemployee e
                    join personnel_employee emp on emp.id = e.emp_id
                    join att_attgroup g on g.id = e.group_id
                    where e.group_id is not null                       
            ";
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        AttEmployee attEmployee = new AttEmployee()
                        {
                            EmpId = reader["emp_id"].ToString(),
                            GroupId = int.Parse(reader["group_id"].ToString()),
                            EmpCode = reader["emp_code"].ToString(),
                        };
                        attEmployees.Add(attEmployee);
                    }
                }
            }
            return attEmployees;
        }

        //Hàm lấy thông tin nhân viên
        public List<Employee> GetEmployees(SqlConnection conn)
        {
            string query = @"
                select 
                    e.id,
                    e.emp_code, 
                    e.first_name, 
                    d.dept_name, 
                    p.position_name, 
                    e.nickname, 
                    e.hire_date,
                    d.id as department_id,
                    e.position_id
                    
                from 
                    personnel_employee e
                join 
                    personnel_department d on e.department_id = d.id
                join 
                    personnel_position p on e.position_id = p.id
                where status = 0
                order by
                    e.emp_code";

            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Employee employee = new Employee
                        {
                            Id = reader["id"].ToString(),
                            EmployeeCode = reader["emp_code"].ToString(),
                            Name = reader["first_name"].ToString(),
                            NickName = reader["nickname"].ToString(),
                            Department = reader["dept_name"].ToString(),
                            DepartmentId = int.Parse(reader["department_id"].ToString()),
                            Position = reader["position_name"].ToString(),
                            CreateTime = Convert.ToDateTime(reader["hire_date"]).ToString("yyyy-MM-dd"),
                            PositionId = int.Parse(reader["position_id"].ToString()),
                            AcceptanceDate = reader["hire_date"] != DBNull.Value ? Convert.ToDateTime(reader["hire_date"]) : (DateTime?)null,
                            WorkForm = reader["nickname"].ToString() // Gán biệt danh làm hình thức công tác (WorkForm)
                        };
                        employees.Add(employee);
                    }
                }
            }

            return employees;
        }

        //Hàm lấy thông tin chấm công
        public List<Iclock_transaction> GetIclock_Transactions(SqlConnection conn, string year, string month)
        {
            string query = @"SELECT emp_id, punch_time
                            FROM iclock_transaction
                            WHERE punch_time >= DATEFROMPARTS(@year, @month, 1)
                            AND punch_time < DATEADD(DAY, 1, 
                                DATEFROMPARTS(
                                    CASE WHEN @month = 12 THEN @year + 1 ELSE @year END, 
                                    CASE WHEN @month = 12 THEN 1 ELSE @month + 1 END, 
                                    1
                                )
                            )";
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@month", int.Parse(month));
                cmd.Parameters.AddWithValue("@year", int.Parse(year));

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Iclock_transaction iclock_trasaction = new Iclock_transaction
                        {
                            EmployeeId = reader["emp_id"].ToString(),
                            PunchTime = Convert.ToDateTime(reader["punch_time"]).ToString("yyyy-MM-dd HH:mm")
                        };
                        iclockTransactions.Add(iclock_trasaction);
                    };

                }
            }
            return iclockTransactions;
        }

        //Hàm lấy thông tin tăng ca
        public List<OverTime> GetOverTime(SqlConnection conn, string year, string month)
        {

            string query = @"
                SELECT 
                    ot.workflowinstance_ptr_id,
                    ot.start_time,
                    ot.end_time,
                    emp.id ,
                    emp.emp_code,
                    emp.first_name,
                    emp_d.dept_name
                FROM att_overtime ot
                JOIN workflow_workflowinstance wf ON ot.workflowinstance_ptr_id = wf.id
                JOIN personnel_employee emp ON wf.employee_id = emp.id
                JOIN personnel_department emp_d ON emp.department_id = emp_d.id
                WHERE MONTH(ot.start_time) = @month
                AND YEAR(ot.start_time) = @year";
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@month", int.Parse(month));
                cmd.Parameters.AddWithValue("@year", int.Parse(year));

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        OverTime overtime = new OverTime
                        {
                            workflowinstance_id = int.Parse(reader["workflowinstance_ptr_id"].ToString()),
                            start_time = Convert.ToDateTime(reader["start_time"]).ToString("yyyy-MM-dd HH:mm"),
                            end_time = Convert.ToDateTime(reader["end_time"]).ToString("yyyy-MM-dd HH:mm"),
                            employee_id = reader["emp_code"].ToString(),
                            employee_name = reader["first_name"].ToString(),
                            dept_name = reader["dept_name"].ToString(),
                        };

                        overTimes.Add(overtime);
                    }
                }

            }
            return overTimes;
        }

        //Hàm lấy thông tin chia ca
        public List<TemporarySchedule> GetTemporarySchedules(SqlConnection conn, string year, string month)
        {
            var query = @"SELECT tps.id
                          ,employee_id
	                      ,att_date	 
                          ,time_interval_id
						  ,t.alias
                      FROM att_temporaryschedule tps
					  join  att_timeinterval t on t.id = tps.time_interval_id
                      where year(att_date) = @year
		                    and month(att_date)= @month ";
            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@month", int.Parse(month));
                cmd.Parameters.AddWithValue("@year", int.Parse(year));

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        TemporarySchedule temporarySchedule = new TemporarySchedule()
                        {
                            Id = int.Parse(reader["Id"].ToString()),
                            EmployeeId = int.Parse(reader["employee_id"].ToString()),
                            AliasId = reader["time_interval_id"].ToString(),
                            Alias = reader["alias"].ToString(),
                            AttDate = Convert.ToDateTime(reader["att_date"]).ToString("yyyy-MM-dd HH:mm")
                        };
                        temporarySchedules.Add(temporarySchedule);
                    }
                }
            }
            return temporarySchedules;
        }

        //Hàm lấy thông tin của ca
        public List<TimeInterval> GetTimeIntervals(SqlConnection conn)
        {
            var query = @" 
                select id, alias, in_time, duration
                from att_timeinterval
            ";
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        TimeInterval timeInterval = new TimeInterval()
                        {
                            Id = int.Parse(reader["Id"].ToString()),
                            Name = reader["alias"].ToString(),
                            InTime = Convert.ToDateTime(reader["in_time"]).ToString("HH:mm"),
                            Duration = int.Parse(reader["duration"].ToString())
                        };
                        timeIntervals.Add(timeInterval);
                    }
                }
            }
            return timeIntervals;
        }

        //Lấy ca làm việc của từng bộ phân
        public List<AttDepartmentSchedule> GetAttDepartmentSchedule(SqlConnection conn)
        {
            string query = @"
                select DISTINCT s.time_interval_id, d.department_id, d.start_date, d.end_date from att_departmentschedule d
                join att_shiftdetail s on d.shift_id = s.shift_id
            ";
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        AttDepartmentSchedule attEmployee = new AttDepartmentSchedule()
                        {
                            TimeIntervalID = reader["time_interval_id"].ToString(),
                            Department = int.Parse(reader["department_id"].ToString()),
                            StartDate = Convert.ToDateTime(reader["start_date"]).ToString("yyyy-MM-dd HH:mm"),
                            EndDate = Convert.ToDateTime(reader["end_date"]).ToString("yyyy-MM-dd HH:mm"),

                        };
                        attDepartmentSchedule.Add(attEmployee);
                    }
                }
            }
            return attDepartmentSchedule;
        }
    }
}

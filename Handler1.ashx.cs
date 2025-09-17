using System;
using System.Web;
using System.Data;
using MySql.Data.MySqlClient;
using System.Web.Script.Serialization;
using System.IO;
using System.Collections.Generic;

namespace Task1
{
    public class Handler1 : IHttpHandler
    {
        private string connStr = System.Configuration.ConfigurationManager
            .ConnectionStrings["studentrecordConnectionString"].ConnectionString;

        public void ProcessRequest(HttpContext context)
        {
            context.Response.ContentType = "application/json";

            // Read JSON body
            string body;
            using (var reader = new StreamReader(context.Request.InputStream))
            {
                body = reader.ReadToEnd();
            }

            var serializer = new JavaScriptSerializer();
            var data = serializer.Deserialize<Dictionary<string, object>>(body);

            string action = data.ContainsKey("action") ? data["action"].ToString() : "";

            try
            {
                switch (action)
                {
                    /* ========== STUDENTS ========== */
                    case "getStudents":
                        context.Response.Write(serializer.Serialize(GetStudents()));
                        break;

                    case "addStudent":

                        ExecNonQuery("INSERT INTO students (rollno, name, grade) VALUES (@rollno,@name,@grade)",
                            ("@rollno", data["rollno"]), ("@name", data["name"]), ("@grade", data["grade"]));
                        context.Response.Write("{\"success\":true}");
                        break;

                    case "editStudent":
                        ExecNonQuery("UPDATE students SET rollno=@rollno, name=@name, grade=@grade WHERE student_id=@id",
                            ("@rollno", data["rollno"]), ("@name", data["name"]), ("@grade", data["grade"]), ("@id", data["student_id"]));
                        context.Response.Write("{\"success\":true}");
                        break;

                    case "deleteStudent":
                        ExecNonQuery("DELETE FROM students WHERE student_id=@id",
                            ("@id", data["student_id"]));
                        context.Response.Write("{\"success\":true}");
                        break;

                    /* ========== COURSES ========== */
                    case "getCourses":
                        context.Response.Write(serializer.Serialize(GetCourses()));
                        break;

                    case "addCourse":
                        ExecNonQuery("INSERT INTO courses (course_code, course_name, credits) VALUES (@code,@name,@credits)",
                            ("@code", data["course_code"]), ("@name", data["course_name"]), ("@credits", data["credits"]));
                        context.Response.Write("{\"success\":true}");
                        break;

                    case "editCourse":
                        ExecNonQuery("UPDATE courses SET course_code=@code, course_name=@name, credits=@credits WHERE course_id=@id",
                            ("@code", data["course_code"]), ("@name", data["course_name"]), ("@credits", data["credits"]), ("@id", data["course_id"]));
                        context.Response.Write("{\"success\":true}");
                        break;

                    case "deleteCourse":
                        ExecNonQuery("DELETE FROM courses WHERE course_id=@id",
                            ("@id", data["course_id"]));
                        context.Response.Write("{\"success\":true}");
                        break;

                    /* ========== ASSIGNMENTS ========== */
                    case "getAssignments":
                        context.Response.Write(serializer.Serialize(GetAssignments()));
                        break;

                    case "assignCourse":
                        ExecNonQuery("INSERT INTO student_courses (student_id, course_id) VALUES (@sid,@cid)",
                            ("@sid", data["student_id"]), ("@cid", data["course_id"]));
                        context.Response.Write("{\"success\":true}");
                        break;

                    case "deleteAssignment":
                        ExecNonQuery("DELETE FROM student_courses WHERE student_id=@sid AND course_id=@cid",
                            ("@sid", data["student_id"]), ("@cid", data["course_id"]));
                        context.Response.Write("{\"success\":true}");
                        break;

                    default:
                        context.Response.Write("{\"error\":\"Unknown action\"}");
                        break;
                }
            }
            catch (Exception ex)
            {
                context.Response.Write("{\"error\":\"" + ex.Message.Replace("\"", "'") + "\"}");
            }
        }

        /* ---------- Helpers ---------- */
        private List<Dictionary<string, object>> GetStudents()
        {
            return ExecQuery("SELECT * FROM students");
        }

        private List<Dictionary<string, object>> GetCourses()
        {
            return ExecQuery("SELECT * FROM courses");
        }

        private List<Dictionary<string, object>> GetAssignments()
        {
            string sql = @"SELECT sc.student_id, sc.course_id, s.name AS student_name, c.course_name
                           FROM student_courses sc
                           JOIN students s ON sc.student_id=s.student_id
                           JOIN courses c ON sc.course_id=c.course_id";
            return ExecQuery(sql);
        }

        private List<Dictionary<string, object>> ExecQuery(string sql, params (string, object)[] prms)
        {
            var list = new List<Dictionary<string, object>>();
            using (var conn = new MySqlConnection(connStr))
            using (var cmd = new MySqlCommand(sql, conn))
            {
                foreach (var p in prms)
                    cmd.Parameters.AddWithValue(p.Item1, p.Item2);

                conn.Open();
                using (var rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        var dict = new Dictionary<string, object>();
                        for (int i = 0; i < rd.FieldCount; i++)
                            dict[rd.GetName(i)] = rd.GetValue(i);
                        list.Add(dict);
                    }
                }
            }
            return list;
        }

        private void ExecNonQuery(string sql, params (string, object)[] prms)
        {
            using (var conn = new MySqlConnection(connStr))
            using (var cmd = new MySqlCommand(sql, conn))
            {
                foreach (var p in prms)
                    cmd.Parameters.AddWithValue(p.Item1, p.Item2);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private void ExecNonQuery( params (string, object)[] prms)
        {
            using (var conn = new MySqlConnection(connStr))
            using (var cmd = new MySqlCommand("INSERT INTO students (rollno, name, grade) VALUES (@rollno,@name,@grade)", conn))
            {
                foreach (var p in prms)
                    cmd.Parameters.AddWithValue(p.Item1, p.Item2);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public bool IsReusable { get { return false; } }
    }
}

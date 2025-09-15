using System;
using System.Web;
using System.Data;
using MySql.Data.MySqlClient;
using System.Web.Script.Serialization;
using System.Collections.Generic;

public class Handler1 : IHttpHandler
{
    private string connStr = System.Configuration.ConfigurationManager
        .ConnectionStrings["studentrecordConnectionString"].ConnectionString;

    public void ProcessRequest(HttpContext context)
    {
        context.Response.ContentType = "application/json";
        context.Response.AddHeader("Access-Control-Allow-Origin", "*");
        context.Response.AddHeader("Access-Control-Allow-Methods", "GET, POST, OPTIONS");
        context.Response.AddHeader("Access-Control-Allow-Headers", "Content-Type");

        if (context.Request.HttpMethod == "OPTIONS")
        {
            context.Response.StatusCode = 200;
            return;
        }

        string action = context.Request["action"];
        var serializer = new JavaScriptSerializer();

        try
        {
            switch (action)
            {
                // Students
                case "getStudents": context.Response.Write(serializer.Serialize(GetStudents())); break;
                case "addStudent": context.Response.Write(serializer.Serialize(AddStudent(context))); break;
                case "editStudent": context.Response.Write(serializer.Serialize(EditStudent(context))); break;
                case "deleteStudent": context.Response.Write(serializer.Serialize(DeleteStudent(context))); break;

                // Courses
                case "getCourses": context.Response.Write(serializer.Serialize(GetCourses())); break;
                case "addCourse": context.Response.Write(serializer.Serialize(AddCourse(context))); break;
                case "editCourse": context.Response.Write(serializer.Serialize(EditCourse(context))); break;
                case "deleteCourse": context.Response.Write(serializer.Serialize(DeleteCourse(context))); break;

                // Assignments
                case "getAssignments": context.Response.Write(serializer.Serialize(GetAssignments())); break;
                case "assignCourse": context.Response.Write(serializer.Serialize(AssignCourse(context))); break;
                case "deleteAssignment": context.Response.Write(serializer.Serialize(DeleteAssignment(context))); break;

                default:
                    context.Response.Write(serializer.Serialize(new { success = false, error = "Unknown action" }));
                    break;
            }
        }
        catch (Exception ex)
        {
            context.Response.Write(serializer.Serialize(new { success = false, error = ex.Message }));
        }
    }

    // ---------- Students ----------
    private List<object> GetStudents()
    {
        var list = new List<object>();
        using (var conn = new MySqlConnection(connStr))
        {
            conn.Open();
            var cmd = new MySqlCommand("SELECT * FROM students", conn);
            var rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                list.Add(new
                {
                    student_id = rdr["student_id"],
                    rollno = rdr["rollno"],
                    name = rdr["name"],
                    grade = rdr["grade"]
                });
            }
        }
        return list;
    }

    private object AddStudent(HttpContext ctx)
    {
        string rollno = ctx.Request["rollno"];
        string name = ctx.Request["name"];
        string grade = ctx.Request["grade"];
        using (var conn = new MySqlConnection(connStr))
        {
            conn.Open();
            var cmd = new MySqlCommand("INSERT INTO students (rollno,name,grade) VALUES (@r,@n,@g)", conn);
            cmd.Parameters.AddWithValue("@r", rollno);
            cmd.Parameters.AddWithValue("@n", name);
            cmd.Parameters.AddWithValue("@g", grade);
            cmd.ExecuteNonQuery();
        }
        return new { success = true };
    }

    private object EditStudent(HttpContext ctx)
    {
        string id = ctx.Request["student_id"];
        string rollno = ctx.Request["rollno"];
        string name = ctx.Request["name"];
        string grade = ctx.Request["grade"];
        using (var conn = new MySqlConnection(connStr))
        {
            conn.Open();
            var cmd = new MySqlCommand("UPDATE students SET rollno=@r,name=@n,grade=@g WHERE student_id=@id", conn);
            cmd.Parameters.AddWithValue("@r", rollno);
            cmd.Parameters.AddWithValue("@n", name);
            cmd.Parameters.AddWithValue("@g", grade);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
        return new { success = true };
    }

    private object DeleteStudent(HttpContext ctx)
    {
        string id = ctx.Request["student_id"];
        using (var conn = new MySqlConnection(connStr))
        {
            conn.Open();
            // First remove assignments to avoid foreign key conflict
            var cmd1 = new MySqlCommand("DELETE FROM student_courses WHERE student_id=@id", conn);
            cmd1.Parameters.AddWithValue("@id", id);
            cmd1.ExecuteNonQuery();

            var cmd2 = new MySqlCommand("DELETE FROM students WHERE student_id=@id", conn);
            cmd2.Parameters.AddWithValue("@id", id);
            cmd2.ExecuteNonQuery();
        }
        return new { success = true };
    }

    // ---------- Courses ----------
    private List<object> GetCourses()
    {
        var list = new List<object>();
        using (var conn = new MySqlConnection(connStr))
        {
            conn.Open();
            var cmd = new MySqlCommand("SELECT * FROM courses", conn);
            var rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                list.Add(new
                {
                    course_id = rdr["course_id"],
                    course_code = rdr["course_code"],
                    course_name = rdr["course_name"],
                    credits = rdr["credits"]
                });
            }
        }
        return list;
    }

    private object AddCourse(HttpContext ctx)
    {
        string code = ctx.Request["course_code"];
        string name = ctx.Request["course_name"];
        string credits = ctx.Request["credits"];
        using (var conn = new MySqlConnection(connStr))
        {
            conn.Open();
            var cmd = new MySqlCommand("INSERT INTO courses (course_code,course_name,credits) VALUES (@c,@n,@cr)", conn);
            cmd.Parameters.AddWithValue("@c", code);
            cmd.Parameters.AddWithValue("@n", name);
            cmd.Parameters.AddWithValue("@cr", credits);
            cmd.ExecuteNonQuery();
        }
        return new { success = true };
    }

    private object EditCourse(HttpContext ctx)
    {
        string id = ctx.Request["course_id"];
        string code = ctx.Request["course_code"];
        string name = ctx.Request["course_name"];
        string credits = ctx.Request["credits"];
        using (var conn = new MySqlConnection(connStr))
        {
            conn.Open();
            var cmd = new MySqlCommand("UPDATE courses SET course_code=@c,course_name=@n,credits=@cr WHERE course_id=@id", conn);
            cmd.Parameters.AddWithValue("@c", code);
            cmd.Parameters.AddWithValue("@n", name);
            cmd.Parameters.AddWithValue("@cr", credits);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
        return new { success = true };
    }

    private object DeleteCourse(HttpContext ctx)
    {
        string id = ctx.Request["course_id"];
        using (var conn = new MySqlConnection(connStr))
        {
            conn.Open();
            // First remove assignments to avoid foreign key conflict
            var cmd1 = new MySqlCommand("DELETE FROM student_courses WHERE course_id=@id", conn);
            cmd1.Parameters.AddWithValue("@id", id);
            cmd1.ExecuteNonQuery();

            var cmd2 = new MySqlCommand("DELETE FROM courses WHERE course_id=@id", conn);
            cmd2.Parameters.AddWithValue("@id", id);
            cmd2.ExecuteNonQuery();
        }
        return new { success = true };
    }

    // ---------- Assignments ----------
    private List<object> GetAssignments()
    {
        var list = new List<object>();
        using (var conn = new MySqlConnection(connStr))
        {
            conn.Open();
            var sql = @"SELECT sc.id, s.name AS student_name, c.course_name 
                        FROM student_courses sc
                        JOIN students s ON sc.student_id=s.student_id
                        JOIN courses c ON sc.course_id=c.course_id";
            var cmd = new MySqlCommand(sql, conn);
            var rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                list.Add(new
                {
                    id = rdr["id"],
                    student_name = rdr["student_name"],
                    course_name = rdr["course_name"]
                });
            }
        }
        return list;
    }

    private object AssignCourse(HttpContext ctx)
    {
        string sid = ctx.Request["student_id"];
        string cid = ctx.Request["course_id"];
        using (var conn = new MySqlConnection(connStr))
        {
            conn.Open();
            var cmd = new MySqlCommand("INSERT IGNORE INTO student_courses (student_id,course_id) VALUES (@s,@c)", conn);
            cmd.Parameters.AddWithValue("@s", sid);
            cmd.Parameters.AddWithValue("@c", cid);
            cmd.ExecuteNonQuery();
        }
        return new { success = true };
    }

    private object DeleteAssignment(HttpContext ctx)
    {
        string id = ctx.Request["id"];
        using (var conn = new MySqlConnection(connStr))
        {
            conn.Open();
            var cmd = new MySqlCommand("DELETE FROM student_courses WHERE id=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
        return new { success = true };
    }

    public bool IsReusable => false;
}

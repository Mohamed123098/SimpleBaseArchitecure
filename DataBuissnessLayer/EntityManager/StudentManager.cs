using DataAcessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBuissnessLayer.EntityManager
{
    public static class StudentManager
    {
        public static StudentList GetAll()
        {
            DataTable dt = DBManager.ExecuteSelectCommand("SELECT * FROM Student");
            StudentList students = new();
            foreach (DataRow dr in dt.Rows)
            {

                Student student = new();
                student.Id = (int)dr[0];
                student.Std_Name = (string)dr[2];
                student.Std_Age = (Byte)dr[3];

                student.Dept_Id = (int)dr[1];
                students.Add(student);
            }
            return students;
            
        }
        public static void Print(StudentList list)
        {
            foreach(var s in list)
            {
                Console.WriteLine(s);
            }
        }
       
        
    }
}

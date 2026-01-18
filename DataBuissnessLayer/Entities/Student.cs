using FsCheck;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBuissnessLayer
{
    public class Student
    {
        public int Id { get; set; }
        public int Std_Age { get; set; }
        public string? Std_Name { get; set; }
        public int Dept_Id { get; set; }
        public override string ToString()
        {
            return $"{Id} :: {Std_Name}::{Std_Age} :: {Dept_Id}";
        }
       
    }
}

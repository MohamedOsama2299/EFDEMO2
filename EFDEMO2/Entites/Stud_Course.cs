using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFDEMO2.Entites
{
public class Stud_Course
    {
        public double Grade { get; set; }
        public int StudentID { get; set; }  
        public Student Student { get; set; }
        public int CourseID { get; set; }    
        public Course Course { get; set; }
    }
}

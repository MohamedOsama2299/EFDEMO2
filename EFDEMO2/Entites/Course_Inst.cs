using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFDEMO2.Entites
{
  public class Course_Inst
    {

        public string? Evaluate { get; set; }
        public int InstructorID { get; set; }    
        public Instructor Instructor { get; set; }

        public int CourseID { get; set; }        
        public Course Course { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFDEMO2.Entites
{
 public class Course
    {
        
    public int ID { get; set; }            
        public int Duration { get; set; }        
        public string Name { get; set; }      
        public string Description { get; set; }
        public int TopicID { get; set; }
        public Topic Topic { get; set; }
        public List<Stud_Course> Stud_Courses { get; set; }
        public List<Course_Inst> Course_Insts { get; set; }

    }
}

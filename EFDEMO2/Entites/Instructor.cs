using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFDEMO2.Entites
{
  public class Instructor
    {
        public int ID { get; set; }              
        public string Name { get; set; }    
        public double Salary { get; set; }    
        public string Address { get; set; }  
        public double HourRate { get; set; }    
        public double Bonus { get; set; }
        public int DepartmentID { get; set; }
        public Department Department { get; set; }
        public List<Course_Inst> Course_Insts { get; set; }

    }
}

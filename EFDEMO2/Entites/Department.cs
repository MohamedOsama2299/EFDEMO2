using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFDEMO2.Entites
{
 public class Department
    {
        public int ID { get; set; }            
        public string Name { get; set; }        
        public DateTime HiringDate { get; set; }
        public List<Student> StudentsID { get; set; }
    }
}

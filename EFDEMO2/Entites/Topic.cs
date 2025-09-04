using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFDEMO2.Entites
{
  public class Topic  
    {

        public int ID { get; set; }    
        public string Name { get; set; }
        public List<Course> Courses { get; set; }
    }
}

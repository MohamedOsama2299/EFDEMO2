using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFDEMO2.Entites
{
    public class Department
    {
        public int Id { get; set; }
        public string DeptName { get; set; }
        [ForeignKey(nameof(Employee.Id))]
        public Employee Manger { get; set; }

    }
}

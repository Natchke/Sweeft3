using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ForSweeft.Tasks.Task7
{
    public class Teacher
    {
        public int TeacherID { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string Gender { get; set; } = null!;
        public string Subject { get; set; } = null!;

        // ნავიგაციის თვისება Many-to-Many
        public ICollection<TeacherPupil> TeacherPupil { get; set; } = new List<TeacherPupil>();
    }
}

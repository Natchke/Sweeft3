using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ForSweeft.Tasks.Task7
{
    public class TeacherPupil
    {
        public int TeacherID { get; set; }
        public Teacher Teacher { get; set; } = null!;

        public int PupilID { get; set; }
        public Pupil Pupil { get; set; } = null!;


    }
}

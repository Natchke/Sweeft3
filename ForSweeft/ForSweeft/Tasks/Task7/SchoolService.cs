using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ForSweeft.Tasks.Task7
{
    public class SchoolService
    {
        private readonly SchoolContext _context;

        public SchoolService(SchoolContext context)
        {
            _context = context;
        }

        public Teacher[] GetAllTeachersByStudent(string studentName)
        {
            return _context.Teacher
                .Where(t => t.TeacherPupil
                    .Any(tp => tp.Pupil.FirstName == studentName))
                .ToArray();
        }
    }
}
//konsolshi chveulebriv mushaobda sanam gadavawyobdi casebze chemi kompidan ver vamowmeb ramdenad sworad mushaobs gadawkobamde mushaobda 
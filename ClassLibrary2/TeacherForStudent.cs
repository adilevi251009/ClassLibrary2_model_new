using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary2
{
    public class TeacherForStudent:BaseEntity
    {
        private Teacher idTeacher;
        private Student idStudent;

        public Teacher IdTeacher { get => idTeacher; set => idTeacher = value; }
        public Student IdStudent { get => idStudent; set => idStudent = value; }
    }
}

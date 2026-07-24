
using System.ComponentModel.DataAnnotations;

namespace CodeFirstStudent
{
    public class Student
    {
        [Key]
        public int StudentId { get; set; }

        public string StudentName { get; set; }

        public string StudentAddress { get; set; }
    }
}

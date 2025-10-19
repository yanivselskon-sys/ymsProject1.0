using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class UserExam
    {
        private int id;
        private int user_id;
        private int exam_id;

        public int Id { get => id; set => id = value; }
        public int User_id { get => user_id; set => user_id = value; }
        public int Exam_id { get => exam_id; set => exam_id = value; }
    }
}

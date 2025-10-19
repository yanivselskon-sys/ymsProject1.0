using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class UserSubject
    {
        private int id;
        private int user_id;
        private int subject_id;

        public int Id { get => id; set => id = value; }
        public int User_id { get => user_id; set => user_id = value; }
        public int Subject_id { get => subject_id; set => subject_id = value; }
    }
}

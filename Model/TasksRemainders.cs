using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class TasksRemainders : BaseEntity
    {

     
        private int id;
        private int subject_id;

        public int Id { get => id; set => id = value; }
        public int Subject_id { get => subject_id; set => subject_id = value; }
        
    }
}

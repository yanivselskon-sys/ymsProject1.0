using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Tasks
    {
        private int id;
        private int subject_id;
        private string title;
        private string description;
        private DateTime DueDate;
        private bool is_done;
        private int user_id;

        public int Id { get => id; set => id = value; }
        public int Subject_id { get => subject_id; set => subject_id = value; }
        public string Title { get => title; set => title = value; }
        public string Description { get => description; set => description = value; }
        public DateTime DueDate1 { get => DueDate; set => DueDate = value; }
        public bool Is_done { get => is_done; set => is_done = value; }
        public int User_id { get => user_id; set => user_id = value; }
    }
}

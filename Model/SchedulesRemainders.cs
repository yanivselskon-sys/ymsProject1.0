using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class SchedulesRemainders : BaseEntity
    {
        private string identityCard;
        private string schedulesId;

        public string IdentityCard { get => identityCard; set => identityCard = value; }
        public string SchedulesId { get => schedulesId; set => schedulesId = value; }
    }
}

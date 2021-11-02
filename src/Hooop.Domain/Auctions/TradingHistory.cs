using Hooop.Domain.Common;
using Hooop.Domain.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Domain.Auctions
{
    public class TradingHistory
    {
        public Event Event { get; set; }
        public Money Price { get; set; }
        public User From { get; set; }
        public User To { get; set; }
        public DateTime Date { get; set; }
    }
}

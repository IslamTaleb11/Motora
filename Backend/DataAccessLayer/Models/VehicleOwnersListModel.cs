using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Models
{
    public class VehicleOwnersListModel
    {
        public int OwnerId { get; set; }
        public string FullName { get; set; } = string.Empty;
    }
}

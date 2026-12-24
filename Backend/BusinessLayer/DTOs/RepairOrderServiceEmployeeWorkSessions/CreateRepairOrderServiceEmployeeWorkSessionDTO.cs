using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shared.Enums;

namespace BusinessLayer.DTOs.RepairOrderServiceEmployeeWorkSessions
{
    public class CreateRepairOrderServiceEmployeeWorkSessionDTO
    {
        public int RepairOrderServiceEmployeeId { get; set; }

        [EnumDataType(typeof(RepairOrderServiceEmployeeWorkStatus))]
        public RepairOrderServiceEmployeeWorkStatus WorkStatus { get; set; }
    }
}

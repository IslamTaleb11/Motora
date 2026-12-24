using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Enums
{
    public class CustomerUpdateResponseEnum
    {
        public enum enResponse
        {
            NotFound = 0,
            ExistingEmail = 1,
            Success = 2,
        }
    }
}

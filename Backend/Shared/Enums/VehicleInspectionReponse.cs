using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Enums
{
    public class VehicleInspectionReponse
    {
        public enum enVehicleInspectionResponse
        {
            vehicleCheckInNotFound = 0,
            mechanicNotFound = 1,
            vehicleInspectionCreated = 2,
            vehicleInspectionNotFound = 3,
            inspectionServicesNotFound = 4,
            vehicleInspectionUpdated = 5,
            partNotFound = 6,
            badRequest = 7,
            inspectionItemNotFound = 8,
            validationSuccess = 9,
            success = 10
            ,vehicleCheckInNotCompleted = 11
            ,vehicleCheckInAlreadyHasInspection = 12
             ,partQuantityNotAvailable = 13
        }
    }
}

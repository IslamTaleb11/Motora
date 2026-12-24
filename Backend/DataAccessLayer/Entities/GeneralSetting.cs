using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class GeneralSetting
{
    public int Id { get; set; }

    public int PaymentPeriodByDays { get; set; }

    public string TimeZoneId { get; set; } = "Africa/Algiers";

    public string DateFormat { get; set; } = "dd/MM/yyyy";

    public string TimeFormat { get; set; } = "24h";

    public string CurrencyCode { get; set; } = "USD";

    public string DistanceUnit { get; set; } = "km";
}

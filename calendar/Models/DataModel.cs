using System;
using System.Collections.Generic;
using System.Text;

namespace Calendar.Models
{
    public class DateModel
    {
        public DateTime Date { get; set; }
        public string DayOfWeek => Date.DayOfWeek.ToString();
        public bool IsCurrentMonth { get; set; }
    }
}
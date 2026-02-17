using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Koenig.Web.Models
{
    public class ILORecordingModel
    {
        public int ILO_Id { get; set; }
        public int? AssignmentId { get; set; }
        public string URL { get; set; }
        public string Description { get; set; }
        public DateTime? Date { get; set; }
        public DateTime? LinkExpiryDate { get; set; }
        public DateTime? EntryDateTime { get; set; }
        public DateTime? OneDriveCreateDate { get; set; }
        public int? Sequence { get; set; }
        public string Remarks { get; set; }
        public string RecordingName { get; set; }
        public string DayNumber { get; set; }
        public bool IsExtended { get; set; }
        public DateTime? ExtendedTill { get; set; }
        public bool CaptionFileExist { get; set; }
        public int ModuleId { get; set; }
        public bool IsDateMatch { get; set; }
    }
}
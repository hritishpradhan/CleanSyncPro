//using System.ComponentModel.DataAnnotations;
//using System.ComponentModel.DataAnnotations.Schema;

//namespace CleanSyncPro.Backend.Modules.WorkerManagement.Models
//{
//    public class LocationTrack
//    {
//        [Key]
//        public int TrackId { get; set; }

//        public int WorkerId { get; set; }
//        public double Lat { get; set; }
//        public double Lng { get; set; }
//        public DateTime Timestamp { get; set; }

//        [ForeignKey("WorkerId")]
//        public Worker Worker { get; set; }
//    }

//}


using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CleanSyncPro.Backend.Modules.WorkerManagement.Models
{
    public class LocationTrack
    {
        [Key]
        public int TrackId { get; set; }

        public int WorkerId { get; set; }
        public double Lat { get; set; }
        public double Lng { get; set; }
        public DateTime Timestamp { get; set; }

        [ForeignKey("WorkerId")]
        public Worker Worker { get; set; }
    }

}

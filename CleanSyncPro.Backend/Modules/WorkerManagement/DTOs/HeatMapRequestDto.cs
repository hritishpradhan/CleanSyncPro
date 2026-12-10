namespace CleanSyncPro.Backend.Modules.WorkerManagement.DTOs
{
    public class HeatMapRequestDto
    {
        /// <summary>
        /// Optional. The start date for the location data query.
        /// </summary>
        public DateTime? StartDate { get; set; }

        /// <summary>
        /// Optional. The end date for the location data query.
        /// </summary>
        public DateTime? EndDate { get; set; }

        /// <summary>
        /// Optional. A list of specific worker IDs to include in the heatmap.
        /// </summary>
        public List<int>? WorkerId { get; set; }
    }
}

using System.Xml.Serialization;

namespace mitelapi.Messages
{
    /// <summary>
    /// With this request the client can query the summary of a minmax system statistic counter.
    /// </summary>
    public class GetSysStatisticMinMaxSummary : BaseRequest
    {
        /// <summary>
        /// Unique element id
        /// </summary>
        [XmlAttribute("elemId")]
        public int Id { get; set; }
    }

    /// <summary>
    /// The reply to GetSysStatisticMinMaxSummary.
    /// </summary>
    public class GetSysStatisticMinMaxSummaryResp : BaseResponse
    {
        /// <summary>
        /// Unique element id
        /// </summary>
        [XmlAttribute("elemId")]
        public int Id { get; set; }

        /// <summary>
        /// Minimum counter value
        /// </summary>
        [XmlAttribute("min")]
        public long Min { get; set; }

        /// <summary>
        /// Maximum counter value
        /// </summary>
        [XmlAttribute("max")]
        public long Max { get; set; }

        /// <summary>
        /// Sum counter
        /// </summary>
        [XmlAttribute("sum")]
        public long Sum { get; set; }

        /// <summary>
        /// Number of events counted
        /// </summary>
        [XmlAttribute("occurrence")]
        public long Occurrence { get; set; }
    }
}

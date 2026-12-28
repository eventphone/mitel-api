using System.Xml.Serialization;

namespace mitelapi.Types
{
    /// <summary>
    /// This type contains the IP quality data of an RFP.
    /// </summary>
    public class IpQualityType
    {
        /// <summary>
        /// RFP id
        /// </summary>
        [XmlAttribute("id")]
        public int Id { get; set; }

        /// <summary>
        /// Time the RFP is connected to the OMM in seconds.
        /// </summary>
        [XmlAttribute("connectedTime")]
        public long ConnectedTime { get; set; }

        /// <summary>
        /// Current round trip time (rtt) in µs.
        /// </summary>
        [XmlAttribute("currentRTT")]
        public long CurrentRTT { get; set; }

        /// <summary>
        /// Highest rtt measured for this RFP in µs.
        /// </summary>
        [XmlAttribute("maxRTT")]
        public long MaxRTT { get; set; }

        /// <summary>
        /// Number of rtt samples acquired so far.
        /// </summary>
        [XmlAttribute("count")]
        public long Count { get; set; }

        /// <summary>
        /// Number of rtt samples within interval 1 limits
        /// </summary>
        [XmlAttribute("interval1")]
        public long Interval1 { get; set; }

        /// <summary>
        /// Number of rtt samples within interval 2 limits
        /// </summary>
        [XmlAttribute("interval2")]
        public long Interval2 { get; set; }

        /// <summary>
        /// Number of rtt samples within interval 3 limits
        /// </summary>
        [XmlAttribute("interval3")]
        public long Interval3 { get; set; }

        /// <summary>
        /// Number of rtt samples within interval 4 limits
        /// </summary>
        [XmlAttribute("interval4")]
        public long Interval4 { get; set; }

        /// <summary>
        /// Number of rtt samples within interval 5 limits
        /// </summary>
        [XmlAttribute("interval5")]
        public long Interval5 { get; set; }
    }
}

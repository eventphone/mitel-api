using System.Xml.Serialization;
using mitelapi.Types;

namespace mitelapi.Messages
{
    /// <summary>
    /// With this request the client can query information about the system statistic counters.
    /// </summary>
    public class GetSysStatisticConfig : BaseRequest
    {
    }

    /// <summary>
    /// The reply to GetSysStatisticConfig.
    /// </summary>
    public class GetSysStatisticConfigResp : BaseResponse
    {
        /// <summary>
        /// All existing counters. Occurrence counters include their current sum.
        /// </summary>
        [XmlElement("sysStatName")]
        public SysStatNameType[] Counters { get; set; }
    }
}

using System.Xml.Serialization;
using mitelapi.Types;

namespace mitelapi.Events
{
    /// <summary>
    /// This event is sent by OM AXI each time when the set of quality data of an RFP changes.
    /// </summary>
    public class EventRFPIpQuality : BaseEvent
    {
        [XmlElement("ipQuality")]
        public IpQualityType[] IpQuality { get; set; }
    }
}

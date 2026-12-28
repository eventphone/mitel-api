using System.Xml.Serialization;

namespace mitelapi.Types
{
    /// <summary>
    /// Health state of a component of the OMM
    /// </summary>
    public class HealthType
    {
        /// <summary>
        /// Identifies the health component, e.g. sync, rfp or sip. Newer OMM versions report additional components.
        /// </summary>
        [XmlAttribute("component")]
        public string Component { get; set; }

        /// <summary>
        /// One of OK, Idle, Warning or Error
        /// </summary>
        [XmlAttribute("severity")]
        public string Severity { get; set; }

        /// <summary>
        /// Value specifying the specific health state
        /// </summary>
        [XmlAttribute("reasonCode")]
        public int ReasonCode { get; set; }

        /// <summary>
        /// Additional reason for the component
        /// </summary>
        [XmlAttribute("reason")]
        public string Reason { get; set; }
    }
}

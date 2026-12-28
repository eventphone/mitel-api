using System.ComponentModel;
using System.Xml.Serialization;

namespace mitelapi.Types
{
    /// <summary>
    /// This type contains information about a single system statistic element (counter).
    /// </summary>
    public class SysStatNameType
    {
        /// <summary>
        /// Unique element id of a statistic counter
        /// </summary>
        [XmlAttribute("elemId")]
        public int Id { get; set; }

        /// <summary>
        /// Type of element: occurrence or minmax
        /// </summary>
        [XmlAttribute("type")]
        public string Type { get; set; }

        /// <summary>
        /// Name and meaning of the current element in English
        /// </summary>
        [XmlAttribute("name")]
        public string Name { get; set; }

        /// <summary>
        /// Unit of the counted value, only for minmax counters
        /// </summary>
        [XmlAttribute("unit")]
        public string Unit { get; set; }

        /// <summary>
        /// Sum counter, only for occurrence counters
        /// </summary>
        [XmlIgnore]
        public long? Sum
        {
            get { return XmlSumSpecified ? (long?)XmlSum : null; }
            set
            {
                XmlSumSpecified = value.HasValue;
                XmlSum = value.GetValueOrDefault();
            }
        }

        [XmlAttribute("sum")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        public long XmlSum { get; set; }

        [XmlIgnore]
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool XmlSumSpecified { get; set; }
    }
}

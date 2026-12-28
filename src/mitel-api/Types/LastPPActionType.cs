using System.ComponentModel;
using System.Xml.Serialization;

namespace mitelapi.Types
{
    /// <summary>
    /// Last known action of a DECT phone
    /// </summary>
    public class LastPPActionType
    {
        /// <summary>
        /// PPN of the DECT phone
        /// </summary>
        [XmlAttribute("ppn")]
        public int Ppn { get; set; }

        /// <summary>
        /// Last known transaction or “None”
        /// </summary>
        [XmlAttribute("trType")]
        public TransactionTypeType TransactionType { get; set; }

        /// <summary>
        /// RFP which was involved in this transaction, if applicable
        /// </summary>
        [XmlIgnore]
        public int? RfpId
        {
            get { return XmlRfpIdSpecified ? (int?)XmlRfpId : null; }
            set
            {
                XmlRfpIdSpecified = value.HasValue;
                XmlRfpId = value.GetValueOrDefault();
            }
        }

        [XmlAttribute("rfpId")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int XmlRfpId { get; set; }

        [XmlIgnore]
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool XmlRfpIdSpecified { get; set; }
    }
}

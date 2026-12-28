using mitelapi.Types;
using System.ComponentModel;
using System.Xml.Serialization;

namespace mitelapi.Events
{
    /// <summary>
    /// This event is sent by OM AXI when a DECT phone transaction took place. Refer to chapter 4.1.4 on how to set up a notification session.
    /// </summary>
    public class EventPPTransaction : BaseEvent
    {
        /// <summary>
        /// One of the transaction types.
        /// </summary>
        [XmlAttribute("trType")]
        public TransactionTypeType TransactionType { get; set; }

        /// <summary>
        /// The DECT phone device related to this transaction.
        /// </summary>
        [XmlAttribute("ppn")]
        public int Ppn { get; set; }

        /// <summary>
        /// Contains the ID of the RFP the event took place on.
        /// Only sent when the transaction type provides it and the client has the permission Monitoring or Locating.
        /// The presence of this parameter indicates also an established link to the DECT phone.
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
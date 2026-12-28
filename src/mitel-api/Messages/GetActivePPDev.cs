using System.Xml.Serialization;
using mitelapi.Types;

namespace mitelapi.Messages
{
    /// <summary>
    /// With this request the client can get one or more active DECT phone devices.
    /// </summary>
    public class GetActivePPDev : BaseRequest
    {
        /// <summary>
        /// First PPN of DECT phone devices to get
        /// </summary>
        [XmlAttribute("ppn")]
        public int Ppn { get; set; }

        /// <summary>
        /// Maximal number of records to return. Not more than 20 allowed.
        /// </summary>
        [XmlAttribute("maxRecords")]
        public int MaxRecords { get; set; }
    }

    /// <summary>
    /// The reply to GetActivePPDev.
    /// </summary>
    public class GetActivePPDevResp : BaseResponse
    {
        /// <summary>
        /// All found records
        /// </summary>
        [XmlElement("pp")]
        public LastPPActionType[] Devices { get; set; }
    }
}

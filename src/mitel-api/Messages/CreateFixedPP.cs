using mitelapi.Types;
using System.Xml.Serialization;

namespace mitelapi.Messages
{
    [XmlRoot("CreateFixedPP", Namespace = "")]
    public class CreateFixedPP : BaseRequest
    {
        [XmlElement("pp")]
        public PPDevType PortablePart { get; set; }

        [XmlElement("user")]
        public PPUserType User { get; set; }
    }

    [XmlRoot("CreateFixedPPResp", Namespace = "")]
    public class CreateFixedPPResp : BaseResponse
    {
        [XmlElement("pp")]
        public PPDevType PortablePart { get; set; }

        [XmlElement("user")]
        public PPUserType User { get; set; }
    }
}
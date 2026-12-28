using System.Xml.Serialization;
using mitelapi.Types;

namespace mitelapi.Messages
{
    /// <summary>
    /// With this request the client can query the health state of the OMM.
    /// </summary>
    public class GetHealthState : BaseRequest
    {
    }

    /// <summary>
    /// The reply to GetHealthState.
    /// </summary>
    public class GetHealthStateResp : BaseResponse
    {
        /// <summary>
        /// Health data of all components
        /// </summary>
        [XmlElement("health")]
        public HealthType[] Health { get; set; }
    }
}

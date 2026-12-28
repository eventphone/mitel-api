using System.Threading;
using System.Threading.Tasks;
using mitelapi.Messages;

namespace mitelapi
{
    public partial class OmmClient
    {
        /// <summary>
        /// Query the health state of all components of the OMM
        /// </summary>
        public Task<GetHealthStateResp> GetHealthStateAsync(CancellationToken cancellationToken)
        {
            return SendAsync<GetHealthState, GetHealthStateResp>(new GetHealthState(), cancellationToken);
        }

        /// <summary>
        /// Query all system statistic counters, including the current sum of the occurrence counters
        /// </summary>
        public Task<GetSysStatisticConfigResp> GetSysStatisticConfigAsync(CancellationToken cancellationToken)
        {
            return SendAsync<GetSysStatisticConfig, GetSysStatisticConfigResp>(new GetSysStatisticConfig(), cancellationToken);
        }

        /// <summary>
        /// Query the summary of a minmax system statistic counter
        /// </summary>
        public Task<GetSysStatisticMinMaxSummaryResp> GetSysStatisticMinMaxSummaryAsync(int id, CancellationToken cancellationToken)
        {
            return SendAsync<GetSysStatisticMinMaxSummary, GetSysStatisticMinMaxSummaryResp>(new GetSysStatisticMinMaxSummary { Id = id }, cancellationToken);
        }
    }
}

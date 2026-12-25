using System.Collections.Generic;
using System.Threading.Tasks;
using PayStackDotNetSDK.Models;
using PayStackDotNetSDK.Models.VirtualTerminals;
using PayStackDotNetSDK.Models.Splits;

namespace PayStackDotNetSDK.Interfaces
{
    public interface IVirtualTerminals
    {
        Task<PaystackResponse<VirtualTerminal>> CreateVirtualTerminal(VirtualTerminalRequest request);

        Task<PaystackResponse<List<VirtualTerminal>>> ListVirtualTerminals(VirtualTerminalListRequest request = null);

        Task<PaystackResponse<VirtualTerminal>> FetchVirtualTerminal(string code);

        Task<PaystackResponse<object>> UpdateVirtualTerminal(string code, string name);

        Task<PaystackResponse<object>> DeactivateVirtualTerminal(string code);

        Task<PaystackResponse<List<VirtualTerminalContact>>> AssignDestinations(string code, IEnumerable<VirtualTerminalDestination> destinations);

        Task<PaystackResponse<object>> UnassignDestinations(string code, IEnumerable<string> targets);

        Task<PaystackResponse<Split>> AddSplitCode(string code, string split_code);

        Task<PaystackResponse<object>> RemoveSplitCode(string code, string split_code);
    }
}

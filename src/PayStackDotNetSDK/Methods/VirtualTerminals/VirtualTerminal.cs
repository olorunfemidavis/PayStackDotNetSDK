using System.Collections.Generic;
using System.Threading.Tasks;
using PayStackDotNetSDK.Helpers;
using PayStackDotNetSDK.Interfaces;
using PayStackDotNetSDK.Models;
using PayStackDotNetSDK.Models.VirtualTerminals;
using PayStackDotNetSDK.Models.Splits;

namespace PayStackDotNetSDK.Methods.VirtualTerminals
{
    /// <summary>
    /// Take payments in person without a card terminal.
    /// </summary>
    public class PaystackVirtualTerminal : PaystackApi, IVirtualTerminals
    {
        public PaystackVirtualTerminal(string secretKey) : base(secretKey) { }

        public Task<PaystackResponse<VirtualTerminal>> CreateVirtualTerminal(VirtualTerminalRequest request) => Post<VirtualTerminal>("virtual_terminal", request);

        public Task<PaystackResponse<List<VirtualTerminal>>> ListVirtualTerminals(VirtualTerminalListRequest request = null) => Get<List<VirtualTerminal>>("virtual_terminal", request);

        public Task<PaystackResponse<VirtualTerminal>> FetchVirtualTerminal(string code) => Get<VirtualTerminal>($"virtual_terminal/{Path(code)}");

        public Task<PaystackResponse<object>> UpdateVirtualTerminal(string code, string name) => Put<object>($"virtual_terminal/{Path(code)}", new { name });

        public Task<PaystackResponse<object>> DeactivateVirtualTerminal(string code) => Put<object>($"virtual_terminal/{Path(code)}/deactivate");

        public Task<PaystackResponse<List<VirtualTerminalContact>>> AssignDestinations(string code, IEnumerable<VirtualTerminalDestination> destinations) => Post<List<VirtualTerminalContact>>($"virtual_terminal/{Path(code)}/destination/assign", new { destinations });

        public Task<PaystackResponse<object>> UnassignDestinations(string code, IEnumerable<string> targets) => Post<object>($"virtual_terminal/{Path(code)}/destination/unassign", new { targets });

        public Task<PaystackResponse<Split>> AddSplitCode(string code, string split_code) => Put<Split>($"virtual_terminal/{Path(code)}/split_code", new { split_code });

        public Task<PaystackResponse<object>> RemoveSplitCode(string code, string split_code) => Delete<object>($"virtual_terminal/{Path(code)}/split_code", new { split_code });
    }
}

using System.Collections.Generic;
using System.Threading.Tasks;
using PayStackDotNetSDK.Helpers;
using PayStackDotNetSDK.Interfaces;
using PayStackDotNetSDK.Models;
using PayStackDotNetSDK.Models.Terminals;

namespace PayStackDotNetSDK.Methods.Terminals
{
    /// <summary>
    /// Paystack card terminals used in person.
    /// </summary>
    public class PaystackTerminal : PaystackApi, ITerminals
    {
        public PaystackTerminal(string secretKey) : base(secretKey) { }

        /// <summary>
        /// Send an invoice or a receipt to a terminal.
        /// </summary>
        public Task<PaystackResponse<TerminalEvent>> SendEvent(string terminal_id, TerminalEventRequest request) => Post<TerminalEvent>($"terminal/{Path(terminal_id)}/event", request);

        public Task<PaystackResponse<TerminalEventStatus>> FetchEventStatus(string terminal_id, string event_id) => Get<TerminalEventStatus>($"terminal/{Path(terminal_id)}/event/{Path(event_id)}");

        /// <summary>
        /// Check that a terminal is on and free before you send it an event.
        /// </summary>
        public Task<PaystackResponse<TerminalPresence>> FetchTerminalStatus(string terminal_id) => Get<TerminalPresence>($"terminal/{Path(terminal_id)}/presence");

        public Task<PaystackResponse<List<Terminal>>> ListTerminals(TerminalListRequest request = null) => Get<List<Terminal>>("terminal", request);

        public Task<PaystackResponse<Terminal>> FetchTerminal(string terminal_id) => Get<Terminal>($"terminal/{Path(terminal_id)}");

        public Task<PaystackResponse<object>> UpdateTerminal(string terminal_id, string name, string address) => Put<object>($"terminal/{Path(terminal_id)}", new { name, address });

        /// <summary>
        /// Activate a debug terminal by linking it to your account.
        /// </summary>
        public Task<PaystackResponse<object>> CommissionTerminal(string serial_number) => Post<object>("terminal/commission_device", new { serial_number });

        /// <summary>
        /// Unlink a debug terminal from your account.
        /// </summary>
        public Task<PaystackResponse<object>> DecommissionTerminal(string serial_number) => Post<object>("terminal/decommission_device", new { serial_number });
    }
}

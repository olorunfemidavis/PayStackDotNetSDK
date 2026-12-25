using System.Collections.Generic;
using System.Threading.Tasks;
using PayStackDotNetSDK.Models;
using PayStackDotNetSDK.Models.Terminals;

namespace PayStackDotNetSDK.Interfaces
{
    public interface ITerminals
    {
        Task<PaystackResponse<TerminalEvent>> SendEvent(string terminal_id, TerminalEventRequest request);

        Task<PaystackResponse<TerminalEventStatus>> FetchEventStatus(string terminal_id, string event_id);

        Task<PaystackResponse<TerminalPresence>> FetchTerminalStatus(string terminal_id);

        Task<PaystackResponse<List<Terminal>>> ListTerminals(TerminalListRequest request = null);

        Task<PaystackResponse<Terminal>> FetchTerminal(string terminal_id);

        Task<PaystackResponse<object>> UpdateTerminal(string terminal_id, string name, string address);

        Task<PaystackResponse<object>> CommissionTerminal(string serial_number);

        Task<PaystackResponse<object>> DecommissionTerminal(string serial_number);
    }
}

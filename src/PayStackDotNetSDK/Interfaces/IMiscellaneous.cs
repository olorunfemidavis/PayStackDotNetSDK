using System.Collections.Generic;
using System.Threading.Tasks;
using PayStackDotNetSDK.Models;
using PayStackDotNetSDK.Models.Miscellaneous;

namespace PayStackDotNetSDK.Interfaces
{
    public interface IMiscellaneous
    {
        Task<PaystackResponse<List<Country>>> ListCountries();

        Task<PaystackResponse<List<State>>> ListStates(string country);
    }
}

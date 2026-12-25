using System.Threading.Tasks;
using Newtonsoft.Json;
using PayStackDotNetSDK.Helpers;
using PayStackDotNetSDK.Interfaces;
using PayStackDotNetSDK.Models.Banks;

namespace PayStackDotNetSDK.Methods.Banks
{
    public class PaystackListedBanks : IBanks
    {
        private string _secretKey;
        public PaystackListedBanks(string secretKey)
        {
            this._secretKey = secretKey;
        }

        public async Task<BankListResponseModel> ListBanks()
        {
            var json = await BaseClient.GetEntities("bank", this._secretKey);

            return PaystackJson.Deserialize<BankListResponseModel>(json);
        }
    }
}

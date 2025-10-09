using PayStackDotNetSDK.Models;
using PayStackDotNetSDK.Models.Transactions;
using System;

namespace PayStackDotNetSDK.Builders
{
    public class InitializeTransactionBuilder
    {
        private readonly TransactionRequestModel _request = new TransactionRequestModel();

        public InitializeTransactionBuilder WithEmail(string email)
        {
            _request.email = email;
            return this;
        }

        public InitializeTransactionBuilder WithAmount(int amount)
        {
            _request.amount = amount;
            return this;
        }

        public InitializeTransactionBuilder WithReference(string reference)
        {
            _request.reference = reference;
            return this;
        }

        public InitializeTransactionBuilder WithCurrency(string currency)
        {
            _request.currency = currency;
            return this;
        }

        public InitializeTransactionBuilder WithCallbackUrl(string callbackUrl)
        {
            _request.callback_url = callbackUrl;
            return this;
        }

        public InitializeTransactionBuilder WithMetadata(Action<MetadataBuilder> metadataBuilderAction)
        {
            var builder = new MetadataBuilder();
            metadataBuilderAction(builder);
            _request.metadata = builder.Build();
            return this;
        }

        public TransactionRequestModel Build()
        {
            if (string.IsNullOrWhiteSpace(_request.email))
                throw new InvalidOperationException("Email is required for a Paystack transaction.");
            if (_request.amount <= 0)
                throw new InvalidOperationException("Amount must be greater than zero.");
            return _request;
        }
    }
}

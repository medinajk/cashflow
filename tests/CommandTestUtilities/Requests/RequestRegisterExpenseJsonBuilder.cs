using Bogus;
using CashFlow.Communication.Request;
using CommunicationPaymentType = CashFlow.Communication.Enum.PaymentType;

namespace CommandTestUtilities.Requests
{
    public class RequestRegisterExpenseJsonBuilder
    {
        // Verificar documentação do Bogus
        public static RequestExpenseJson Build()
        {
            return new Faker<RequestExpenseJson>()
                .RuleFor(r => r.Title, faker => faker.Commerce.ProductName())
                .RuleFor(r => r.Description, faker => faker.Commerce.ProductDescription())
                .RuleFor(r => r.Date, faker => faker.Date.Past())
                .RuleFor(r => r.PaymentType, faker => faker.PickRandom<CommunicationPaymentType>())
                .RuleFor(r => r.Amount, faker => faker.Random.Decimal(min: 1, max: 1000));
        }
    }
}

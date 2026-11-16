namespace CashFlow.Communication.Responses
{
    public class ResponseExpensesJson
    {
        // ResponseShortExpenseJson Permite retornar apenas campos necessários
        public List<ResponseShortExpenseJson> Expenses { get; set; } = [];
    }
}

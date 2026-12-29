namespace CashFlow.Exception.ExceptionsBase
{
    public abstract class CashFlowException : SystemException // para que a classe seja uma exception, é preciso herdar SystemException
    {
        protected CashFlowException(string message) : base(message)
        {
            
        }

        public abstract int StatusCode { get; }
        public abstract List<string> GetErrors();
    }
}

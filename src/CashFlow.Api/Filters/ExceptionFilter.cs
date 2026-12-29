using CashFlow.Communication.Response;
using CashFlow.Exception;
using CashFlow.Exception.ExceptionsBase;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace CashFlow.Api.Filters
{
    public class ExceptionFilter : IExceptionFilter // nao é uma herança, mas sim uma implementação de uma interface para criar um filtro de exceção personalizado
    {

        void IExceptionFilter.OnException(ExceptionContext context)
        {
            if (context.Exception is CashFlowException) // toda classe que herda CashFlowException vai cair aqui, ou seja, todas as exceções personalizadas do CashFlow
            {
                HandleProjectException(context);

            }
            else
            {
                ThrowUnknowError(context);
            }
        }

        // funções auxiliares para lidar com as exceções
        private void HandleProjectException(ExceptionContext context)
        {
            var cashFlowException = context.Exception as CashFlowException; // cast para a exceção personalizada do CashFlow
            var errorResponse = new ResponseErrorJson(cashFlowException!.GetErrors()); // ! -> garante que o valor não vai ser nulo

            context.HttpContext.Response.StatusCode = cashFlowException.StatusCode; // pega o status code da exceção personalizada
            context.Result = new ObjectResult(errorResponse); // retorna para o usuário uma resposta com o erro em json
        }
        private void ThrowUnknowError(ExceptionContext context)
        {
            var errorResponse = new ResponseErrorJson(ResourceErrorMessages.UNKNOWN_ERROR);
            context.HttpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
            context.Result = new ObjectResult(errorResponse); // retorna para o usuário uma resposta com o erro em json

        }

    }
}

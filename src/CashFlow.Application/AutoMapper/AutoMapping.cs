using AutoMapper;
using CashFlow.Communication.Request;
using CashFlow.Communication.Responses;
using CashFlow.Domain.Entities;

namespace CashFlow.Application.AutoMapper;

public class AutoMapping : Profile
{
    public AutoMapping()
    {
        RequestToEntity();
        EntityToResponse();
    }

    // Converte os dados recebidos pela API em uma entidade
    private void RequestToEntity()
    {
        CreateMap<RequestExpenseJson, Expense>();
    }

    private void EntityToResponse() 
    {
        // Converte a entidade em um objeto de requisição
        CreateMap<Expense, RequestExpenseJson>();
        // Converte a entidade em uma resposta resumida
        CreateMap<Expense, ResponseShortExpenseJson>();
        CreateMap<Expense, ResponseExpensesJson>();
    }
}

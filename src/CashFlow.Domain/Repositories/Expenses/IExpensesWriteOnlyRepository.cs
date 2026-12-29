using CashFlow.Domain.Entities;

namespace CashFlow.Domain.Repositories.Expenses;

/// <summary>
/// Propriedade do SOLID: Interfaces separadas e organizadas para que a classe que implemente
/// cada interface possua apenas os métodos que serão utilizados por ela.
/// </summary>
public interface IExpensesWriteOnlyRepository
{
    Task Add(Expense expense);
    Task<bool> Delete(long id);
}

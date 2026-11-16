using CashFlow.Domain.Entities;
using CashFlow.Domain.Repositories.Expenses;
using Microsoft.EntityFrameworkCore;

namespace CashFlow.Infrastructure.DataAccess.Repositories;

// Infraestrutura enxerga Domain, então temos acesso à Interface. O projeto de API também enxerga Infraestrutura, então definimos
// como Internal para garantir que esse repositório seja visível apenas aqui.
internal class ExpensesRepository : IExpensesReadOnlyRepository, IExpensesWriteOnlyRepository
{
    private readonly CashflowDbContext _dbContext;
    public ExpensesRepository(CashflowDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task Add(Expense expense)
    {
        await _dbContext.Expenses.AddAsync(expense);
    }

    public async Task<List<Expense>> GetAll()
    {
        /// AsNoTracking() quando não é necessário monitorar alterações, pois a consulta é apenas leitura.
        /// Consultas mais rápidas e economia de memória
        return await _dbContext.Expenses.AsNoTracking().ToListAsync();
    }

    public async Task<Expense?> GetById(long id)
    {
        return await _dbContext.Expenses.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id);
    }
}

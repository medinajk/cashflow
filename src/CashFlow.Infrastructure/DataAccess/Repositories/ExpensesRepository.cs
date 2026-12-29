using CashFlow.Domain.Entities;
using CashFlow.Domain.Repositories.Expenses;
using Microsoft.EntityFrameworkCore;

namespace CashFlow.Infrastructure.DataAccess.Repositories;

// Infraestrutura enxerga Domain, então temos acesso à Interface. O projeto de API também enxerga Infraestrutura, então definimos
// como Internal para garantir que esse repositório seja visível apenas aqui.
internal class ExpensesRepository : IExpensesReadOnlyRepository, IExpensesWriteOnlyRepository, IExpensesUpdateOnlyRepository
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

    public async Task<bool> Delete(long id)
    {
       var result = await _dbContext.Expenses.FirstOrDefaultAsync(e => e.Id == id);
        if (result is null)
            return false;

        _dbContext.Expenses.Remove(result);

        return true;
    }

    // AsNoTracking() quando não é necessário monitorar alterações, pois a consulta é apenas leitura.
    // Consultas mais rápidas e economia de memória 
    public async Task<List<Expense>> GetAll()
    {
        return await _dbContext.Expenses.AsNoTracking().ToListAsync();
    }

    async Task<Expense?> IExpensesReadOnlyRepository.GetById(long id)
    {
        return await _dbContext.Expenses.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id);
    }

    async Task<Expense?> IExpensesUpdateOnlyRepository.GetById(long id)
    {
        return await _dbContext.Expenses.FirstOrDefaultAsync(e => e.Id == id);
    }

    public void Update(Expense expense)
    {
        _dbContext.Expenses.Update(expense);
    }

    // Importante fazer os filtros no repository para economizar memória e processamento
    public async Task<List<Expense>> FilterByMonth(DateOnly date)
    {
        // Converte DateOnly para DateTime, definindo o primeiro dia do mês como início e o primeiro dia do próximo mês como fim
        // O .Date sempre devolve a data no horário 00:00:00.
        var startDate = new DateTime(year: date.Year, month: date.Month, day: 1).Date;

        var daysInMonth = DateTime.DaysInMonth(year: date.Year, month: date.Month);
        var endDate = new DateTime(year: date.Year, month: date.Month, day: daysInMonth, hour: 23, minute: 59, second: 59);

        return await _dbContext.Expenses
            .AsNoTracking()
            .Where(expense => expense.Date >= startDate && expense.Date <= endDate)
            .OrderBy(expense => expense.Date)
            .ToListAsync();
    }
}

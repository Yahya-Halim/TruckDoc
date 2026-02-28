using System.Collections.Generic;
using DataDomain;

namespace LogicLayerInterface
{
    public interface IExpenseManager
    {
        bool AddExpense(Expense expense);
        IEnumerable<Expense> GetAllExpenses();
        bool EditExpense(Expense expense);
        bool DeleteExpense(int expenseId);
    }
}

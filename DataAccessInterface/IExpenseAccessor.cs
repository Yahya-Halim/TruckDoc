using System.Collections.Generic;
using DataDomain;

namespace DataAccessInterface
{
    public interface IExpenseAccessor
    {
        int InsertExpense(Expense expense);
        IEnumerable<Expense> SelectAllExpenses();
        int UpdateExpense(Expense expense);
        int DeactivateExpense(int expenseId);
    }
}

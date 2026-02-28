using System;
using System.Collections.Generic;
using DataDomain;
using LogicLayerInterface;
using DataAccessInterface;
using DataAccessLayer;

namespace LogicLayer
{
    public class ExpenseManager : IExpenseManager
    {
        private readonly IExpenseAccessor _expenseAccessor;

        public ExpenseManager()
        {
            _expenseAccessor = new ExpenseAccessor();
        }

        public ExpenseManager(IExpenseAccessor expenseAccessor)
        {
            _expenseAccessor = expenseAccessor;
        }

        public bool AddExpense(Expense expense)
        {
            try
            {
                return _expenseAccessor.InsertExpense(expense) > 0;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not add expense", ex);
            }
        }

        public IEnumerable<Expense> GetAllExpenses()
        {
            try
            {
                return _expenseAccessor.SelectAllExpenses();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not retrieve expenses", ex);
            }
        }

        public bool EditExpense(Expense expense)
        {
            try
            {
                return _expenseAccessor.UpdateExpense(expense) > 0;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not update expense", ex);
            }
        }

        public bool DeleteExpense(int expenseId)
        {
            try
            {
                return _expenseAccessor.DeactivateExpense(expenseId) > 0;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not deactivate expense", ex);
            }
        }
    }
}

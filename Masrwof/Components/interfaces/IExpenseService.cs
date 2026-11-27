using Masrwof.Components.Model;
using System;
using System.Collections.Generic;

namespace Masrwof.Components.interfaces
{
    public interface IExpenseService
    {
       // Expense GetExpense(Guid id);
        void UpdateExpense(Expense expense);
        List<Expense> GetAllExpenses();
        void AddExpense(Expense expense);
        void DeleteExpense(Guid id);
        decimal GetTotalExpenses();
        Expense? GetExpenseById(Guid id);
    }
}
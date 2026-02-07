import { budgetService } from '../services/api';

const BudgetCard = ({ budget, onUpdate }) => {
  const percentage = (budget.spent / budget.amount) * 100;
  const isOverBudget = budget.spent > budget.amount;

  const handleDelete = async () => {
    if (window.confirm('Are you sure you want to delete this budget?')) {
      try {
        await budgetService.delete(budget.id);
        onUpdate();
      } catch (error) {
        alert('Failed to delete budget');
      }
    }
  };

  return (
    <div className="bg-white rounded-lg shadow p-6 hover:shadow-lg transition-shadow">
      <div className="flex justify-between items-start mb-4">
        <div className="flex items-center gap-2">
          <span className="text-2xl">{budget.categoryIcon}</span>
          <h3 className="font-semibold text-gray-900">{budget.categoryName}</h3>
        </div>
        <button
          onClick={handleDelete}
          className="text-gray-400 hover:text-red-600"
        >
          ×
        </button>
      </div>

      <div className="space-y-2 mb-4">
        <div className="flex justify-between text-sm">
          <span className="text-gray-600">Budget</span>
          <span className="font-medium">${budget.amount.toFixed(2)}</span>
        </div>
        <div className="flex justify-between text-sm">
          <span className="text-gray-600">Spent</span>
          <span className={`font-medium ${isOverBudget ? 'text-red-600' : 'text-gray-900'}`}>
            ${budget.spent.toFixed(2)}
          </span>
        </div>
        <div className="flex justify-between text-sm">
          <span className="text-gray-600">Remaining</span>
          <span className={`font-medium ${isOverBudget ? 'text-red-600' : 'text-green-600'}`}>
            ${budget.remaining.toFixed(2)}
          </span>
        </div>
      </div>

      {/* Progress Bar */}
      <div className="w-full bg-gray-200 rounded-full h-2.5 mb-2">
        <div
          className={`h-2.5 rounded-full transition-all ${
            isOverBudget ? 'bg-red-600' : 'bg-indigo-600'
          }`}
          style={{ width: `${Math.min(percentage, 100)}%` }}
        ></div>
      </div>
      <p className="text-xs text-gray-600 text-center">
        {percentage.toFixed(0)}% {isOverBudget ? 'over budget' : 'used'}
      </p>
    </div>
  );
};

export default BudgetCard;

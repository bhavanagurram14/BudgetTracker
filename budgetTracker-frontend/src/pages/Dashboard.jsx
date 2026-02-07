import { useState, useEffect } from 'react';
import { useAuth } from '../context/AuthContext';
import { budgetService, expenseService, categoryService } from '../services/api';
import BudgetCard from '../components/BudgetCard';
import ExpenseList from '../components/ExpenseList';
import Analytics from '../components/Analytics';
import AddBudgetModal from '../components/AddBudgetModal';
import AddExpenseModal from '../components/AddExpenseModal';

const Dashboard = () => {
  const { user, logout } = useAuth();
  const [currentDate, setCurrentDate] = useState(new Date());
  const [budgets, setBudgets] = useState([]);
  const [expenses, setExpenses] = useState([]);
  const [analytics, setAnalytics] = useState(null);
  const [categories, setCategories] = useState([]);
  const [showBudgetModal, setShowBudgetModal] = useState(false);
  const [showExpenseModal, setShowExpenseModal] = useState(false);
  const [loading, setLoading] = useState(true);

  const month = currentDate.getMonth() + 1;
  const year = currentDate.getFullYear();

  useEffect(() => {
    loadCategories();
  }, []);

  useEffect(() => {
    loadData();
  }, [currentDate]);

  const loadCategories = async () => {
    try {
      const response = await categoryService.getAll();
      setCategories(response.data);
    } catch (error) {
      console.error('Failed to load categories:', error);
    }
  };

  const loadData = async () => {
    setLoading(true);
    try {
      const [budgetsRes, expensesRes, analyticsRes] = await Promise.all([
        budgetService.getByMonth(month, year),
        expenseService.getByMonth(month, year),
        expenseService.getAnalytics(month, year),
      ]);
      setBudgets(budgetsRes.data);
      setExpenses(expensesRes.data);
      setAnalytics(analyticsRes.data);
    } catch (error) {
      console.error('Failed to load data:', error);
    } finally {
      setLoading(false);
    }
  };

  const changeMonth = (direction) => {
    const newDate = new Date(currentDate);
    newDate.setMonth(newDate.getMonth() + direction);
    setCurrentDate(newDate);
  };

  const monthName = currentDate.toLocaleString('default', { month: 'long', year: 'numeric' });

  return (
    <div className="min-h-screen bg-gray-50">
      {/* Header */}
      <div className="bg-white shadow-sm">
        <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-4">
          <div className="flex justify-between items-center">
            <div>
              <h1 className="text-2xl font-bold text-gray-900">💰 BudgetWise</h1>
              <p className="text-sm text-gray-600">Welcome back, {user?.fullName}!</p>
            </div>
            <button
              onClick={logout}
              className="px-4 py-2 text-sm font-medium text-gray-700 hover:text-gray-900"
            >
              Sign out
            </button>
          </div>
        </div>
      </div>

      <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
        {/* Month Selector */}
        <div className="flex justify-between items-center mb-6">
          <button
            onClick={() => changeMonth(-1)}
            className="px-4 py-2 bg-white rounded-lg shadow hover:bg-gray-50"
          >
            ← Previous
          </button>
          <h2 className="text-xl font-semibold text-gray-900">{monthName}</h2>
          <button
            onClick={() => changeMonth(1)}
            className="px-4 py-2 bg-white rounded-lg shadow hover:bg-gray-50"
          >
            Next →
          </button>
        </div>

        {/* Analytics */}
        {analytics && <Analytics analytics={analytics} />}

        {/* Action Buttons */}
        <div className="flex gap-4 mb-6 mt-6">
          <button
            onClick={() => setShowBudgetModal(true)}
            className="flex-1 px-6 py-3 bg-indigo-600 text-white rounded-lg hover:bg-indigo-700 font-medium"
          >
            + Add Budget
          </button>
          <button
            onClick={() => setShowExpenseModal(true)}
            className="flex-1 px-6 py-3 bg-green-600 text-white rounded-lg hover:bg-green-700 font-medium"
          >
            + Add Expense
          </button>
        </div>

        {/* Budgets Grid */}
        <div className="mb-8">
          <h3 className="text-lg font-semibold text-gray-900 mb-4">Budgets</h3>
          {loading ? (
            <div className="text-center py-8">Loading...</div>
          ) : budgets.length === 0 ? (
            <div className="bg-white rounded-lg shadow p-8 text-center text-gray-500">
              No budgets set for this month. Click "Add Budget" to get started!
            </div>
          ) : (
            <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
              {budgets.map((budget) => (
                <BudgetCard key={budget.id} budget={budget} onUpdate={loadData} />
              ))}
            </div>
          )}
        </div>

        {/* Expenses List */}
        <div>
          <h3 className="text-lg font-semibold text-gray-900 mb-4">Recent Expenses</h3>
          <ExpenseList expenses={expenses} categories={categories} onUpdate={loadData} />
        </div>
      </div>

      {/* Modals */}
      {showBudgetModal && (
        <AddBudgetModal
          categories={categories}
          month={month}
          year={year}
          onClose={() => setShowBudgetModal(false)}
          onSuccess={() => {
            loadData();
            setShowBudgetModal(false);
          }}
        />
      )}
      {showExpenseModal && (
        <AddExpenseModal
          categories={categories}
          onClose={() => setShowExpenseModal(false)}
          onSuccess={() => {
            loadData();
            setShowExpenseModal(false);
          }}
        />
      )}
    </div>
  );
};

export default Dashboard;

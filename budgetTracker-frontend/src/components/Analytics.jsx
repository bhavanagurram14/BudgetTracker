import { PieChart, Pie, Cell, ResponsiveContainer, Legend, Tooltip } from 'recharts';

const Analytics = ({ analytics }) => {
  const pieData = analytics.categoryBreakdown.map((cat) => ({
    name: cat.categoryName,
    value: cat.spent,
    color: cat.categoryColor,
  }));

  const totalPercentage = analytics.totalBudget > 0 
    ? (analytics.totalExpenses / analytics.totalBudget) * 100 
    : 0;

  return (
    <div className="grid grid-cols-1 lg:grid-cols-3 gap-6 mb-6">
      {/* Summary Cards */}
      <div className="bg-white rounded-lg shadow p-6">
        <h3 className="text-sm font-medium text-gray-600 mb-2">Total Budget</h3>
        <p className="text-3xl font-bold text-gray-900">${analytics.totalBudget.toFixed(2)}</p>
      </div>
      
      <div className="bg-white rounded-lg shadow p-6">
        <h3 className="text-sm font-medium text-gray-600 mb-2">Total Spent</h3>
        <p className="text-3xl font-bold text-indigo-600">${analytics.totalExpenses.toFixed(2)}</p>
        <p className="text-sm text-gray-500 mt-1">{totalPercentage.toFixed(1)}% of budget</p>
      </div>
      
      <div className="bg-white rounded-lg shadow p-6">
        <h3 className="text-sm font-medium text-gray-600 mb-2">Remaining</h3>
        <p className={`text-3xl font-bold ${analytics.remaining >= 0 ? 'text-green-600' : 'text-red-600'}`}>
          ${analytics.remaining.toFixed(2)}
        </p>
      </div>

      {/* Pie Chart */}
      {pieData.length > 0 && pieData.some(d => d.value > 0) && (
        <div className="lg:col-span-3 bg-white rounded-lg shadow p-6">
          <h3 className="text-lg font-semibold text-gray-900 mb-4">Spending by Category</h3>
          <ResponsiveContainer width="100%" height={300}>
            <PieChart>
              <Pie
                data={pieData}
                cx="50%"
                cy="50%"
                labelLine={false}
                label={({ name, percent }) => `${name} (${(percent * 100).toFixed(0)}%)`}
                outerRadius={80}
                fill="#8884d8"
                dataKey="value"
              >
                {pieData.map((entry, index) => (
                  <Cell key={`cell-${index}`} fill={entry.color} />
                ))}
              </Pie>
              <Tooltip formatter={(value) => `$${value.toFixed(2)}`} />
              <Legend />
            </PieChart>
          </ResponsiveContainer>
        </div>
      )}
    </div>
  );
};

export default Analytics;

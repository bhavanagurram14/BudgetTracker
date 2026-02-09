# BudgetWise - Personal Expense Tracker
A full-stack expense tracking application with budget management and analytics, built with ASP.NET Core, React, and MySQL.


## Features
- User authentication with JWT
- Monthly budget creation by category
- Expense tracking and categorization
- Real-time budget vs actual spending analytics
- Category-wise spending breakdown
- Responsive dashboard

- ## Quick Start
### 1. Clone the repository
```bash
git clone <your-repo-url>
cd BudgetWise
```

### 2. Database Setup
```bash
# Login to MySQL
mysql -u root -p

# Create database
CREATE DATABASE budgetwise;
exit;
```

### 3. Backend Setup
```bash
cd BudgetWise.API

# Restore packages
dotnet restore

# Update connection string in appsettings.json with your MySQL credentials

# Run migrations
dotnet ef database update

# Run the API
dotnet run
```
Swagger application will run
<img width="947" height="497" alt="image" src="https://github.com/user-attachments/assets/674ceeb8-c2b8-4401-92cc-15f1bee9399e" />


### 4. Frontend Setup
```bash
cd ../budgetwise-client

# Install dependencies
npm install

# Start development server
npm run dev
```

The React app will be available at `http://localhost:5173`
<img width="950" height="313" alt="image" src="https://github.com/user-attachments/assets/0ce28b6f-44ee-4597-8d84-a97297b4c8d3" />


## Project Structure

```
BudgetWise/
├── BudgetWise.API/              # Backend API
│   ├── Controllers/             # API endpoints
│   ├── Models/                  # Entity models
│   ├── DTOs/                    # Data transfer objects
│   ├── Services/                # Business logic
│   ├── Repositories/            # Data access layer
│   ├── Data/                    # DbContext
│   └── Helpers/                 # Utilities
├── budgetwise-client/           # Frontend React app
│   ├── src/
│   │   ├── components/          # React components
│   │   ├── services/            # API service layer
│   │   ├── pages/               # Page components
│   │   └── context/             # React context
└── README.md
```

## API Endpoints

### Authentication
- `POST /api/auth/register` - Register new user
- `POST /api/auth/login` - Login user

### Budgets
- `GET /api/budgets` - Get all budgets for user
- `POST /api/budgets` - Create new budget
- `PUT /api/budgets/{id}` - Update budget
- `DELETE /api/budgets/{id}` - Delete budget

### Expenses
- `GET /api/expenses` - Get all expenses for user
- `POST /api/expenses` - Create new expense
- `PUT /api/expenses/{id}` - Update expense
- `DELETE /api/expenses/{id}` - Delete expense
- `GET /api/expenses/analytics` - Get spending analytics

### Categories
- `GET /api/categories` - Get all categories


- JWT Authentication & Authorization
- Input validation with Data Annotations
- Error handling middleware
- LINQ for complex queries
- Async/await throughout

### Frontend (React)
- Component-based architecture
- React Context for state management
- Protected routes
- API service abstraction
- Data visualization with charts
- Responsive design


## Development Notes

- The application uses JWT tokens stored in localStorage
- CORS is configured to allow requests from localhost:5173
- Database uses EF Core migrations
- All monetary values are stored as decimals with 2 decimal places

## Future Enhancements

- Export to CSV/PDF
- Recurring expenses
- Multiple currency support
- Email notifications for budget alerts
- Monthly reports


Bhavana Bramaram Gurram - Full Stack Developer

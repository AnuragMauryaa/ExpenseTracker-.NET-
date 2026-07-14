import { useEffect, useState } from "react";
import { useAuth } from "../context/AuthContext";

import {
  createExpense,
  deleteExpense,
  getExpenseSummary,
  getExpenses,
  updateExpense,
} from "../api/expenseApi";

const emptyForm = {
  title: "",
  amount: "",
  category: "",
  expenseDate: new Date().toISOString().split("T")[0],
  notes: "",
};

function Dashboard() {
  const { user, logout } = useAuth();

  const [expenses, setExpenses] = useState([]);
  const [summary, setSummary] = useState(null);

  const [form, setForm] = useState(emptyForm);
  const [editingId, setEditingId] = useState(null);

  const [categoryFilter, setCategoryFilter] = useState("");
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState("");

  async function loadData(categoryValue = categoryFilter) {
    try {
      setLoading(true);
      setError("");

      const filters = {};

      if (categoryValue.trim() !== "") {
        filters.category = categoryValue;
      }

      const expenseData = await getExpenses(filters);
      const summaryData = await getExpenseSummary();

      setExpenses(expenseData);
      setSummary(summaryData);
    } catch (err) {
      console.error("Load data error:", err);

      const message =
        err.response?.data?.message ||
        err.response?.data?.title ||
        err.message ||
        "Something went wrong while loading expenses.";

      setError(message);
    } finally {
      setLoading(false);
    }
  }

  useEffect(() => {
    loadData("");
  }, []);

  async function handleSubmit(event) {
    event.preventDefault();

    if (!form.title.trim()) {
      setError("Please enter expense title.");
      return;
    }

    if (!form.category.trim()) {
      setError("Please enter expense category.");
      return;
    }

    if (Number(form.amount) <= 0) {
      setError("Amount must be greater than 0.");
      return;
    }

    const payload = {
      title: form.title,
      amount: Number(form.amount),
      category: form.category,
      expenseDate: form.expenseDate,
      notes: form.notes,
    };

    try {
      setError("");

      if (editingId === null) {
        await createExpense(payload);
      } else {
        await updateExpense(editingId, payload);
      }

      setForm(emptyForm);
      setEditingId(null);

      await loadData();
    } catch (err) {
      console.error("Save expense error:", err);

      const message =
        err.response?.data?.message ||
        err.response?.data?.title ||
        err.message ||
        "Something went wrong while saving expense.";

      setError(message);
    }
  }

  function handleEdit(expense) {
    setEditingId(expense.id);

    setForm({
      title: expense.title,
      amount: expense.amount,
      category: expense.category,
      expenseDate: expense.expenseDate.split("T")[0],
      notes: expense.notes || "",
    });

    window.scrollTo({
      top: 0,
      behavior: "smooth",
    });
  }

  async function handleDelete(id) {
    const confirmed = window.confirm(
      "Are you sure you want to delete this expense?"
    );

    if (!confirmed) {
      return;
    }

    try {
      setError("");
      await deleteExpense(id);
      await loadData();
    } catch (err) {
      console.error("Delete expense error:", err);

      const message =
        err.response?.data?.message ||
        err.response?.data?.title ||
        err.message ||
        "Something went wrong while deleting expense.";

      setError(message);
    }
  }

  function handleCancelEdit() {
    setEditingId(null);
    setForm(emptyForm);
  }

  function handleClearFilter() {
    setCategoryFilter("");
    loadData("");
  }

  return (
    <main className="app">
      <div className="topbar">
        <div>
          <p className="eyebrow">Logged in as</p>
          <h2>{user?.fullName}</h2>
        </div>

        <button type="button" className="secondary" onClick={logout}>
          Logout
        </button>
      </div>

      <section className="hero">
        <div>
          <p className="eyebrow">.NET Project by Anurag Maurya</p>
          <h1>Expense Tracker</h1>
          <p className="subtitle">
            Track spending, manage expenses, filter by category, and view your
            personal spending summary.
          </p>
        </div>

        <div className="summary-card">
          <p>Total Spent</p>
          <h2>₹{summary?.totalAmount ?? 0}</h2>
          <span>{summary?.totalTransactions ?? 0} transactions</span>
        </div>
      </section>

      {error && <div className="error">{error}</div>}

      <section className="grid">
        <form className="card form-card" onSubmit={handleSubmit}>
          <h2>{editingId === null ? "Add Expense" : "Edit Expense"}</h2>

          <label>
            Title
            <input
              type="text"
              placeholder="Example: Lunch"
              value={form.title}
              onChange={(event) =>
                setForm({ ...form, title: event.target.value })
              }
            />
          </label>

          <label>
            Amount
            <input
              type="number"
              placeholder="Example: 120"
              value={form.amount}
              onChange={(event) =>
                setForm({ ...form, amount: event.target.value })
              }
            />
          </label>

          <label>
            Category
            <input
              type="text"
              placeholder="Food, Travel, Gym..."
              value={form.category}
              onChange={(event) =>
                setForm({ ...form, category: event.target.value })
              }
            />
          </label>

          <label>
            Expense Date
            <input
              type="date"
              value={form.expenseDate}
              onChange={(event) =>
                setForm({ ...form, expenseDate: event.target.value })
              }
            />
          </label>

          <label>
            Notes
            <textarea
              placeholder="Optional notes"
              value={form.notes}
              onChange={(event) =>
                setForm({ ...form, notes: event.target.value })
              }
            />
          </label>

          <button type="submit">
            {editingId === null ? "Add Expense" : "Update Expense"}
          </button>

          {editingId !== null && (
            <button
              type="button"
              className="secondary"
              onClick={handleCancelEdit}
            >
              Cancel Edit
            </button>
          )}
        </form>

        <section className="card">
          <div className="section-header">
            <h2>Expenses</h2>

            <div className="filter">
              <input
                type="text"
                placeholder="Filter category"
                value={categoryFilter}
                onChange={(event) => setCategoryFilter(event.target.value)}
              />

              <button type="button" onClick={() => loadData()}>
                Filter
              </button>

              <button
                type="button"
                className="secondary"
                onClick={handleClearFilter}
              >
                Clear
              </button>
            </div>
          </div>

          {loading ? (
            <p>Loading expenses...</p>
          ) : expenses.length === 0 ? (
            <p>No expenses found. Add your first expense.</p>
          ) : (
            <div className="expense-list">
              {expenses.map((expense) => (
                <article className="expense-item" key={expense.id}>
                  <div>
                    <h3>{expense.title}</h3>
                    <p>
                      {expense.category} ·{" "}
                      {new Date(expense.expenseDate).toLocaleDateString()}
                    </p>

                    {expense.notes && <small>{expense.notes}</small>}
                  </div>

                  <div className="expense-actions">
                    <strong>₹{expense.amount}</strong>

                    <button type="button" onClick={() => handleEdit(expense)}>
                      Edit
                    </button>

                    <button
                      type="button"
                      className="danger"
                      onClick={() => handleDelete(expense.id)}
                    >
                      Delete
                    </button>
                  </div>
                </article>
              ))}
            </div>
          )}
        </section>
      </section>

      <section className="card">
        <h2>Category Breakdown</h2>

        {summary && Object.keys(summary.categoryTotals).length > 0 ? (
          <div className="category-grid">
            {Object.entries(summary.categoryTotals).map(([category, total]) => (
              <div className="category-card" key={category}>
                <p>{category}</p>
                <h3>₹{total}</h3>
              </div>
            ))}
          </div>
        ) : (
          <p>No category summary available yet.</p>
        )}
      </section>
    </main>
  );
}

export default Dashboard;
import http from "./http";

export async function getExpenses(filters = {}) {
  const response = await http.get("/expenses", {
    params: filters,
  });

  return response.data;
}

export async function getExpenseSummary() {
  const response = await http.get("/expenses/summary");

  return response.data;
}

export async function createExpense(expense) {
  const response = await http.post("/expenses", expense);

  return response.data;
}

export async function updateExpense(id, expense) {
  const response = await http.put(`/expenses/${id}`, expense);

  return response.data;
}

export async function deleteExpense(id) {
  await http.delete(`/expenses/${id}`);
}
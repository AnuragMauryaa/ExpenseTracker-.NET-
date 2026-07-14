import http from "./http";

export async function registerUser(registerData) {
  const response = await http.post("/auth/register", registerData);

  return response.data;
}

export async function loginUser(loginData) {
  const response = await http.post("/auth/login", loginData);

  return response.data;
}
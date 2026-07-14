import { createContext, useContext, useState } from "react";
import { loginUser, registerUser } from "../api/authApi";

const AuthContext = createContext(null);

export function AuthProvider({ children }) {
  const savedUser = localStorage.getItem("expense_tracker_user");
  const savedToken = localStorage.getItem("expense_tracker_token");

  const [user, setUser] = useState(savedUser ? JSON.parse(savedUser) : null);
  const [token, setToken] = useState(savedToken || null);

  const isAuthenticated = Boolean(token);

  function saveAuthData(authResponse) {
    const userData = {
      userId: authResponse.userId,
      fullName: authResponse.fullName,
      email: authResponse.email,
    };

    localStorage.setItem("expense_tracker_token", authResponse.token);
    localStorage.setItem("expense_tracker_user", JSON.stringify(userData));

    setToken(authResponse.token);
    setUser(userData);
  }

  async function register(formData) {
    const authResponse = await registerUser(formData);
    saveAuthData(authResponse);
  }

  async function login(formData) {
    const authResponse = await loginUser(formData);
    saveAuthData(authResponse);
  }

  function logout() {
    localStorage.removeItem("expense_tracker_token");
    localStorage.removeItem("expense_tracker_user");

    setToken(null);
    setUser(null);
  }

  return (
    <AuthContext.Provider
      value={{
        user,
        token,
        isAuthenticated,
        register,
        login,
        logout,
      }}
    >
      {children}
    </AuthContext.Provider>
  );
}

export function useAuth() {
  return useContext(AuthContext);
}
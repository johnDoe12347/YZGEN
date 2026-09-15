import api from "./api";

export const authService = {
  login: (credentials: any) => api("/login", "POST", credentials),
   logout: () => api("/logout", "POST"),
};
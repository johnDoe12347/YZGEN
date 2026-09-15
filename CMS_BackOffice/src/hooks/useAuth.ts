// src/hooks/useAuth.ts
import { useMutation } from "@tanstack/react-query";
import { useNavigate } from "react-router-dom";
import { authService } from "../services/auth.service";

//Login
export const useLoginMutation = () => {
  const navigate = useNavigate();
  return useMutation({
    mutationFn: (params: any) => {
      const { onError, ...loginParams } = params;
      return authService.login(loginParams);
    },
    onSuccess: (data: any) => {
      const token = data?.data?.access_token;
      const user = data?.data?.user;
      if (token) localStorage.setItem("token", token);
      if (user) localStorage.setItem("user", JSON.stringify(user));
      navigate("/dashboard");
    },
    onError: (error: any, variables: any) => {
      const errorMessage = error?.message || "Invalid credentials. Please try again.";
      if (variables?.onError) {
        variables.onError(errorMessage);
      }
    },
  });
};

// LOGOUT
export const useLogoutMutation = () => {
  const navigate = useNavigate();

  return useMutation({
    mutationFn: authService.logout,
    onSuccess: () => {
      localStorage.removeItem("token");
      localStorage.removeItem("user");
      navigate("/");
    },
    onError: () => {
      localStorage.removeItem("token");
      localStorage.removeItem("user");
    },
  });
};

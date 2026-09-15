import React, { useState, useEffect } from "react";
import { useLoginMutation } from "../hooks/useAuth";
import { FaEye, FaEyeSlash } from "react-icons/fa";

const Login = () => {
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [rememberMe, setRememberMe] = useState(false);
  const { mutate: login, isPending } = useLoginMutation();
  const [attempts, setAttempts] = useState(0);
  const [showPassword, setShowPassword] = useState(false);
  const [loginError, setLoginError] = useState(() => {
    return localStorage.getItem("loginError") || "";
  });

  const [errors, setErrors] = useState({
    email: "",
    password: "",
  });

  useEffect(() => {
    if (loginError) {
      localStorage.setItem("loginError", loginError);
      const timer = setTimeout(() => {
        setLoginError("");
        localStorage.removeItem("loginError");
      }, 15000);
      return () => clearTimeout(timer);
    } else {
      localStorage.removeItem("loginError");
    }
  }, [loginError]);

   const validate = () => {
    let valid = true;

    const err = {
      email: "",
      password: "",
    };

    if (!email.trim()) {
      err.email = "Email is required";
      valid = false;
    }

    if (!password.trim()) {
      err.password = "Password is required";
      valid = false;
    }

    setErrors(err);
    return valid;
  };

  const handleSubmit = (e: React.SubmitEvent<HTMLFormElement>) => {
    e.preventDefault();
    if (!validate()) return;
    const newAttempts = attempts + 1;
    setAttempts(newAttempts);

    login({
      email,
      password,
      is_remember_me: rememberMe,
      signin_attempts: newAttempts,
      onError: (error: string) => {
        setLoginError(error);
      },
    });
  };

  return (
    <div style={styles.container}>
      <div style={styles.card}>
        <div style={styles.header}>
          <h1 style={styles.title}>Welcome BackOffice</h1>
          <p style={styles.subtitle}>Sign in to your account</p>
        </div>

        <form onSubmit={handleSubmit} style={styles.form}>
          {loginError && (
            <div style={styles.errorAlert}>
              <span style={styles.errorAlertText}>{loginError}</span>
              <button
                type="button"
                onClick={() => setLoginError("")}
                style={styles.errorCloseBtn}
              >
                ✕
              </button>
            </div>
          )}
          <div style={styles.formGroup}>
            <label style={styles.label}>Email</label>
            <input
              type="email"
              placeholder="you@example.com"
              value={email}
              onChange={(e) => setEmail(e.target.value)}
              style={{...styles.input, ...(errors.email ? styles.inputError : {})}}
            />
            {errors.email && <span style={styles.error}>{errors.email}</span>}
          </div>

          <div style={styles.formGroup}>
            <label style={styles.label}>Password</label>
            <div style={styles.passwordWrapper}>
              <input
                type={showPassword ? "text" : "password"}
                placeholder="your password"
                value={password}
                onChange={(e) => setPassword(e.target.value)}
                style={{...styles.input, ...(errors.password ? styles.inputError : {})}}
              />
              <button
                type="button"
                style={styles.eyeButton}
                onClick={() => setShowPassword(!showPassword)}
                tabIndex={-1}
              >
                {showPassword ? <FaEye /> : <FaEyeSlash />}
              </button>
            </div>
            {errors.password && <span style={styles.error}>{errors.password}</span>}
          </div>

          <label style={styles.checkbox}>
            <input
              type="checkbox"
              checked={rememberMe}
              onChange={(e) => setRememberMe(e.target.checked)}
              style={styles.checkboxInput}
            />
            <span>Remember me</span>
          </label>

          <button type="submit" style={styles.button} disabled={isPending}>
            {isPending ? "Signing in..." : "Sign In"}
          </button>
        </form>
      </div>
    </div>
  );
};

export default Login;

const styles: any = {
  container: {
    minHeight: "100vh",
    display: "flex",
    justifyContent: "center",
    alignItems: "center",
    background: "linear-gradient(135deg, #5c2924 0%, #764ba2 100%)",
    padding: "20px",
    fontFamily: "-apple-system, BlinkMacSystemFont, 'Segoe UI', 'Roboto', sans-serif",
  },

  card: {
    width: "100%",
    maxWidth: "420px",
    background: "white",
    borderRadius: "12px",
    boxShadow: "0 20px 60px rgba(0, 0, 0, 0.15)",
    padding: "40px",
  },

  header: {
    textAlign: "center" as const,
    marginBottom: "32px",
  },

  title: {
    fontSize: "28px",
    fontWeight: "700",
    color: "#1a1a1a",
    margin: "0 0 8px 0",
  },

  subtitle: {
    fontSize: "14px",
    color: "#666",
    margin: "0",
  },

  form: {
    display: "flex",
    flexDirection: "column" as const,
    gap: "20px",
  },

  formGroup: {
    display: "flex",
    flexDirection: "column" as const,
    gap: "8px",
  },

  label: {
    fontSize: "13px",
    fontWeight: "600",
    color: "#333",
    textTransform: "uppercase" as const,
    letterSpacing: "0.5px",
  },

  input: {
    padding: "12px 14px",
    border: "2px solid #e0e0e0",
    borderRadius: "8px",
    fontSize: "14px",
    width: "100%",
    boxSizing: "border-box" as const,
    transition: "all 0.3s ease",
    outline: "none",
    background: "#f9f9f9",
  },

  inputError: {
    borderColor: "#ff4757",
    background: "#fff5f5",
  },

  passwordWrapper: {
    position: "relative" as const,
    width: "100%",
  },

  eyeButton: {
    position: "absolute" as const,
    right: "12px",
    top: "50%",
    transform: "translateY(-50%)",
    background: "none",
    border: "none",
    cursor: "pointer",
    color: "#667eea",
    fontSize: "18px",
    padding: "8px",
    display: "flex",
    alignItems: "center",
    justifyContent: "center",
    transition: "color 0.2s ease",
  },

  checkbox: {
    display: "flex",
    alignItems: "center",
    gap: "10px",
    fontSize: "14px",
    color: "#555",
    cursor: "pointer",
    userSelect: "none" as const,
  },

  checkboxInput: {
    width: "18px",
    height: "18px",
    cursor: "pointer",
    accentColor: "#667eea",
  },

  error: {
    color: "#ff4757",
    fontSize: "12px",
    fontWeight: "500",
  },

  button: {
    padding: "12px 16px",
    background: "linear-gradient(135deg, #4a0e04 0%, #764ba2 100%)",
    color: "white",
    border: "none",
    borderRadius: "8px",
    fontSize: "16px",
    fontWeight: "600",
    cursor: "pointer",
    transition: "all 0.3s ease",
    marginTop: "8px",
    letterSpacing: "0.5px",
    boxShadow: "0 4px 15px rgba(102, 126, 234, 0.4)",
  },

  errorAlert: {
    padding: "12px 14px",
    background: "#fff5f5",
    border: "2px solid #ff4757",
    borderRadius: "8px",
    marginBottom: "16px",
    display: "flex",
    justifyContent: "space-between",
    alignItems: "center",
    gap: "12px",
  },

  errorAlertText: {
    color: "#ff4757",
    fontSize: "14px",
    fontWeight: "500",
    flex: 1,
  },

  errorCloseBtn: {
    background: "none",
    border: "none",
    color: "#ff4757",
    fontSize: "18px",
    cursor: "pointer",
    padding: "0",
    display: "flex",
    alignItems: "center",
    fontWeight: "bold",
  },
};
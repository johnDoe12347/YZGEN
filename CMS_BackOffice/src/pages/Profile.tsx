import { useEffect, useState } from "react";
import { FaEye, FaEyeSlash } from "react-icons/fa";
import LeftMenu from "../components/LeftMenu";

import {
  useProfileQuery,
  useUpdateProfileMutation,
  useChangePasswordMutation,
} from "../hooks/useProfile";

export default function Profile() {
  const { data: profile, isLoading } =useProfileQuery();
  const updateMutation =useUpdateProfileMutation();
  const changePasswordMutation = useChangePasswordMutation();
  const [showPassword, setShowPassword] =useState(false);

    const [profileErrors, setProfileErrors] = useState({
    name: "",
    email: ""
  });

  const [form, setForm] = useState({
    name: "",
    email: "",
  });

  const [pwForm, setPwForm] = useState({
    current_password: "",
    password: "",
    confirm_password: "",
  });

  const [pwErrors, setPwErrors] = useState({
  current_password: "",
  password: "",
  confirm_password: "",
 });
 
   const resetForm = () => {
    setForm({
      name:"",
      email:form.email,
    });
  };

    const resetPwForm = () => {
    setPwForm({
      current_password: "",
      password: "",
      confirm_password: "",
    });
  };

  useEffect(() => {
    if (profile) {
      setForm({
        name: profile.name || "",
        email: profile.email || "",
      });
    }
  }, [profile]);

const handleProfileUpdate = (e: React.FormEvent) => {
  e.preventDefault();

  // Create a local object to track errors
  const errors = {
    name: "",
    email: ""
  };

  let valid = true;

  // Perform validation
  if (!form.name || form.name.trim() === "") {
    errors.name = "Name is required";
    valid = false;
  }

  if (!form.email || form.email.trim() === "") {
    errors.email = "Email is required";
    valid = false;
  }

  // UPDATE STATE: This triggers the UI to show the error messages
  setProfileErrors(errors);

  // Stop here if there are errors
  if (!valid) return;

  // Proceed if valid
  updateMutation.mutate({
    name: form.name.trim(),
    email: form.email.trim(),
  });
};
  const handlePasswordReset = (
  e: React.FormEvent
) => {
  e.preventDefault();

  const errors = {
    current_password: "",
    password: "",
    confirm_password: "",
  };

  let valid = true;

  if (!pwForm.current_password.trim()) {
  errors.current_password =
    "Current Password is required";
  valid = false;
}

  if (!pwForm.password.trim()) {
    errors.password = "New Password is required";
    valid = false;
  }

  if (!pwForm.confirm_password.trim()) {
    errors.confirm_password =
      "Confirm Password is required";
    valid = false;
  }

  if (
    pwForm.password &&
    pwForm.confirm_password &&
    pwForm.password !==
      pwForm.confirm_password
  ) {
    errors.confirm_password =
      "Confirm Password does not match New Password";
    valid = false;
  }

  

  setPwErrors(errors);

  if (!valid) return;

changePasswordMutation.mutate(
  {
    id: profile.id,
    email: profile.email,
    current_password: pwForm.current_password,
    new_password: pwForm.password,
    confirm_password: pwForm.confirm_password,
  },
  {
    onSuccess: () => {

      setPwForm({
        current_password: "",
        password: "",
        confirm_password: "",
      });
    },

    onError: (error: any) => {

      const msg =
        error?.response?.data?.message ||
        error?.response?.data?.error ||
        error?.message ||
        "Password change failed";

      if (msg.includes("Current password")) {
        setPwErrors((prev) => ({
          ...prev,
          current_password: "Current password is incorrect",
        }));
        return;
      }

      setPwErrors((prev) => ({
        ...prev,
        current_password: msg,
      }));
    }
  }
);
};

  return (
    <div style={styles.wrapper}>
      <LeftMenu />

      <div style={styles.page}>
        <h1 style={styles.title}>My Profile</h1>

        {/* PROFILE */}
        <div style={styles.card}>
          {isLoading ? (
            <p>Loading...</p>
          ) : (
            <form
              onSubmit={handleProfileUpdate}
              style={styles.form}
            >
              <div style={styles.formGroup}>
                <label>Name</label>

                <input
                  value={form.name}
                  onChange={(e) =>
                    setForm({
                      ...form,
                      name: e.target.value,
                    })
                  }
                  style={styles.input}
                />
                {profileErrors.name && <p style={{ color: "red" }}>{profileErrors.name}</p>}
              </div>

              <div style={styles.formGroup}>
                <label>Email</label>

                <input
                  value={form.email}
                   readOnly
                    style={{
                        ...styles.input,
                        backgroundColor: "#f3f4f6",
                        cursor: "not-allowed",
                    }}
                />
                {profileErrors.email && <p style={{ color: "red" }}>{profileErrors.email}</p>}
              </div>

              <div style={{ display: "flex", gap: "10px" }}>
              <button
                type="submit"
                style={styles.button}
              >
                Update Profile
              </button>

            <button
              type="button"
              onClick={resetForm}
              style={{
                ...styles.button,
                background: "#6b7280", // gray
              }}
            >
              Cancel
            </button>
          </div>

            </form>
          )}
        </div>

        {/* RESET PASSWORD */}
        <div style={styles.card}>
          <h1 style={styles.title}>Reset Password</h1>

          <form
            onSubmit={handlePasswordReset}
            style={styles.form}
          >

            <div style={styles.formGroup}>
            <label>
                Current Password
            <span style={{ color: "red" }}> *</span>
            </label>

            <div style={styles.passwordWrapper}>
                <input
                type={showPassword ? "text" : "password"}
                value={pwForm.current_password}
                onChange={(e) => {
                  setPwForm({
                    ...pwForm,
                    current_password: e.target.value,
                  });

                  setPwErrors({
                    ...pwErrors,
                    current_password: "",
                  });
                }}
                style={styles.input}
                />

                <span
                style={styles.eyeIcon}
                onClick={() => setShowPassword(!showPassword)}
                >
                {showPassword ? <FaEye /> : <FaEyeSlash />}
                </span>
            </div>

              {pwErrors.current_password && (
                <span style={styles.error}>
                  {pwErrors.current_password}
                </span>
              )}
            </div>

        <div style={styles.formGroup}>
        <label>
            New Password
            <span style={{ color: "red" }}>
            {" "}
            *
            </span>
        </label>

        <div style={styles.passwordWrapper}>
            <input
            type={
                showPassword
                ? "text"
                : "password"
            }
            value={pwForm.password}
            onChange={(e) =>
                setPwForm({
                ...pwForm,
                password: e.target.value,
                })
            }
            style={styles.input}
            />

            <span
            style={styles.eyeIcon}
            onClick={() =>
                setShowPassword(
                !showPassword
                )
            }
            >
            {showPassword ? (
                <FaEye />
            ) : (
                <FaEyeSlash />
            )}
            </span>
        </div>

        {pwErrors.password && (
            <span style={styles.error}>
            {pwErrors.password}
            </span>
        )}
        </div>

           <div style={styles.formGroup}>
            <label>
                Confirm Password
                <span style={{ color: "red" }}>
                {" "}
                *
                </span>
            </label>

            <div style={styles.passwordWrapper}>
                <input
                type={
                    showPassword
                    ? "text"
                    : "password"
                }
                value={
                    pwForm.confirm_password
                }
                onChange={(e) =>
                    setPwForm({
                    ...pwForm,
                    confirm_password:
                        e.target.value,
                    })
                }
                style={styles.input}
                />
            </div>

            {pwErrors.confirm_password && (
                <span style={styles.error}>
                {pwErrors.confirm_password}
                </span>
            )}
            </div>

            <div style={{ display: "flex", gap: "10px" }}>

            <button
              type="submit"
              style={styles.button}>
              Reset Password
            </button>

            <button
              type="button"
              onClick={resetPwForm}
              style={{
                ...styles.button,
                background: "#6b7280", // gray
              }}
            >
              Cancel
            </button>
          </div>
          </form>
        </div>
      </div>
    </div>
  );
}

const styles: any = {
  wrapper: {
    display: "flex",
    minHeight: "100vh",
    background: "#f1f5f9",
  },

  title: { fontSize: "24px", fontWeight: "bold", marginBottom: "20px", color: "#1f2937" },

  page: {
    flex: 1,
    padding: "30px",
  },

  card: {
    background: "#fff",
    padding: "20px",
    borderRadius: "10px",
    marginBottom: "20px",
  },

  form: {
    display: "flex",
    flexDirection: "column",
    gap: "15px",
  },

  formGroup: {
    display: "flex",
    flexDirection: "column",
    gap: "6px",
    width:"900px",
  },

  input: {
    width: "100%",
    padding: "10px",
    border: "1px solid #ccc",
    borderRadius: "6px",
  },

  passwordWrapper: {
    position: "relative",
  },

  eyeIcon: {
    position: "absolute",
    right: "12px",
    top: "50%",
    transform: "translateY(-50%)",
    cursor: "pointer",
  },

   button: {
    padding: "12px",
    background: "#2563eb",
    color: "#fff",
    border: "none",
    borderRadius: "6px",
    cursor: "pointer",
    width: "150px",
  },

  error: {
  color: "red",
  fontSize: "12px",
  marginTop: "4px",
},
};
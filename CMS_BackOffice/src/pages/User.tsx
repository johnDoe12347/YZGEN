import { useState, useMemo } from "react";
import LeftMenu from "../components/LeftMenu";
import type { UserType } from "../interfaces/UserType";
import { useGetAllDepartmentsQuery } from "../hooks/useDepartments";
import type { DepartmentType } from "../interfaces/DepartmentType";
import { FaEye, FaEyeSlash, FaSort, FaSortUp, FaSortDown } from "react-icons/fa";
import Swal from "sweetalert2";
import { useGetRBACMenuQuery } from "../hooks/useRbacMenu";
import { renderToString } from "react-dom/server";
import Select, { components } from "react-select";
import {
  useGetUsersQuery,
  useCreateUserMutation,
  useUpdateUserMutation,
  useDeleteUserMutation,
  useResetPasswordMutation,
} from "../hooks/useUser";
import { usePagination } from "../hooks/usePagination";
type SortField = "name" | "department" | "email" | "user_role";
type SortDirection = "asc" | "desc" | null;

interface SortState {
  field: SortField | null;
  direction: SortDirection;
}

export default function User() {
  const DropdownIndicator = (props: any) => {
  return (
    <components.DropdownIndicator {...props}>
      <span style={{ fontSize: "10px", color: "#6b7280" }}>▼</span>
    </components.DropdownIndicator>
  );
};
  const user = JSON.parse(localStorage.getItem("user") || "{}");
  const { data: rbacData, isLoading: rbacLoading } = useGetRBACMenuQuery(user?.id);

  const permissions = useMemo(() => {
    if (rbacLoading || !rbacData) {
      return { create: false, read: false, update: false, delete: false };
    }

    const allItems = rbacData.map((item: any) => ({
      path: item.menu_path,
      permissions: {
        create: item.enable_create === 1,
        read: item.enable_read === 1,
        update: item.enable_update === 1,
        delete: item.enable_delete === 1,
      }
    }));

    return allItems.find((i: any) => i.path === '/user')?.permissions
      || { create: false, read: false, update: false, delete: false };
  }, [rbacData, rbacLoading]);

  const [form, setForm] = useState({
    name: "",
    department_id: "",
    email: "",
    password: "",
    profile_path: "",
    is_remember_me: 0,
    signin_attempts: 0,
    otp: "",
    expired_at: "",
    created_at: "",
    updated_at: "",
  });

  const [editId, setEditId] = useState<number | null>(null);
  const [currentPage, setCurrentPage] = useState(1);
  const [showPassword, setShowPassword] = useState(false);
  const [errors, setErrors] = useState({ name: "", email: "", password: "" });

  const [searchQuery, setSearchQuery] = useState("");
  const [sort, setSort] = useState<SortState>({ field: null, direction: null });

  const { data, isLoading } = useGetUsersQuery(currentPage);
  const createMutation = useCreateUserMutation();
  const updateMutation = useUpdateUserMutation();
  const deleteMutation = useDeleteUserMutation();
  const resetPasswordMutation = useResetPasswordMutation();
  const { data: departments = [] } = useGetAllDepartmentsQuery();

  const users = Array.isArray(data) ? data : (data?.data || []);
  const PAGE_SIZE = 10;

  // Memoized department lookup map
  const departmentMap = useMemo(
    () => Object.fromEntries(departments.map((d: DepartmentType) => [d.id, d.name_en])),
    [departments]
  );

  const processedUsers = useMemo(() => {
    let list: UserType[] = [...users];

    // 1. Search — filter by name or email
    const q = searchQuery.trim().toLowerCase();
    if (q) {
      list = list.filter(
        (u) =>
          u.name.toLowerCase().includes(q) ||
          u.email.toLowerCase().includes(q)
      );
    }

    if (sort.field && sort.direction) {
      list.sort((a, b) => {
        let aVal = "";
        let bVal = "";

        if (sort.field === "name") { aVal = a.name; bVal = b.name; }
        if (sort.field === "email") { aVal = a.email; bVal = b.email; }
        if (sort.field === "department") {
          aVal = (a.department_id != null ? departmentMap[a.department_id] : "") || "";
          bVal = (b.department_id != null ? departmentMap[b.department_id] : "") || "";
        }

        if (sort.field === "user_role")      { aVal = a.user_role; bVal = b.user_role; }

        const cmp = aVal.localeCompare(bVal);
        return sort.direction === "asc" ? cmp : -cmp;
      });
    }

    return list;
  }, [users, searchQuery, sort, departmentMap]);

  const { paginatedItems: paginatedData, totalPages, from } = usePagination(
    processedUsers,
    currentPage,
    { pageSize: PAGE_SIZE, onPageChange: setCurrentPage }
  );


  // Cycle: none → asc → desc → none
  const handleSort = (field: SortField) => {
    setSort((prev) => {
      if (prev.field !== field) return { field, direction: "asc" };
      if (prev.direction === "asc") return { field, direction: "desc" };
      return { field: null, direction: null };
    });
  };

  const getSortIcon = (field: SortField) => {
    if (sort.field !== field) return <FaSort style={{ opacity: 0.35 }} />;
    if (sort.direction === "asc") return <FaSortUp />;
    return <FaSortDown />;
  };

  const resetForm = () => {
    setEditId(null);
    setErrors({ name: "", email: "", password: "" });
    setForm({
      name: "", department_id: "", email: "", password: "",
      profile_path: "", is_remember_me: 0, signin_attempts: 0,
      otp: "", expired_at: "", created_at: "", updated_at: "",
    });
  };

  const validate = () => {
    let valid = true;
    const error = { name: "", email: "", password: "" };

    if (!form.name.trim()) { error.name = "Name is required"; valid = false; }
    if (!form.email.trim()) { error.email = "Email is required"; valid = false; }
    if (!editId && !form.password.trim()) { error.password = "Password is required"; valid = false; }

    const duplicateEmail = users.some(
      (item: UserType) =>
        item.email.toLowerCase() === form.email.toLowerCase() && item.id !== editId
    );
    if (duplicateEmail) { error.email = "Email already exists"; valid = false; }

    setErrors(error);
    return valid;
  };

  const handleSubmit = (e: React.FormEvent<HTMLFormElement>) => {
    e.preventDefault();
    if (!validate()) return;

    const payload = { ...form };
    if (editId) {
      updateMutation.mutate({ id: editId, data: payload }, { onSuccess: resetForm });
    } else {
      createMutation.mutate(payload, { onSuccess: resetForm });
    }
  };

  const handleEdit = (item: UserType) => {
    setEditId(item.id);
    setErrors({ name: "", email: "", password: "" });
    setForm({
      name: item.name || "",
      department_id: String(item.department_id || ""),
      email: item.email || "",
      password: "",
      profile_path: item.profile_path || "",
      is_remember_me: item.is_remember_me || 0,
      signin_attempts: item.signin_attempts || 0,
      otp: item.otp || "",
      expired_at: item.expired_at || "",
      created_at: item.created_at || "",
      updated_at: item.updated_at || "",
    });
    window.scrollTo({ top: 0, behavior: "smooth" });
  };

  const handleDelete = (id: number) => {
    Swal.fire({
      title: "Are you sure?",
      text: "You won't be able to revert this action!",
      icon: "warning",
      showCancelButton: true,
      confirmButtonColor: "#ef4444",
      cancelButtonColor: "#6b7280",
      confirmButtonText: "Yes, delete it!",
    }).then((result) => {
      if (result.isConfirmed) {
        deleteMutation.mutate(id, {
          onSuccess: () => {
            Swal.fire({
              title: "Deleted!",
              text: "User has been deleted.",
              icon: "success",
              confirmButtonColor: "#2563eb",
            });
          },
        });
      }
    });
  };

const handleResetPassword = async (user: any) => {
  const eyeHtml = renderToString(<FaEye />);
  const eyeSlashHtml = renderToString(<FaEyeSlash />);

  const { value: formValues } = await Swal.fire({
    title: `Reset Password for ${user.name}`,
    html: `
      <input id="swal-input-email" class="swal2-input" type="email" placeholder="Email" value="${user.email}" disabled style="margin-bottom: 10px; width: 80%;">
      
      <div style="position: relative; width: 80%; margin: 0 auto;">
        <input id="swal-input-new" class="swal2-input" type="password" placeholder="New Password" style="width: 100%; margin: 0; box-sizing: border-box;">
        <span id="toggle-new" style="position: absolute; right: 15px; top: 50%; transform: translateY(-50%); cursor: pointer; color: #666; display: flex; align-items: center; height: 100%;">${eyeSlashHtml}</span>
      </div>

      <div style="position: relative; width: 80%; margin: 10px auto 0 auto;">
        <input id="swal-input-confirm" class="swal2-input" type="password" placeholder="Confirm Password" style="width: 100%; margin: 0; box-sizing: border-box;">
        <span id="toggle-confirm" style="position: absolute; right: 15px; top: 50%; transform: translateY(-50%); cursor: pointer; color: #666; display: flex; align-items: center; height: 100%;">${eyeSlashHtml}</span>
      </div>
    `,
    focusConfirm: false,
    showCancelButton: true,
    confirmButtonText: 'Reset Password',
    
    didOpen: () => {
      const setupToggle = (inputId: string, toggleId: string) => {
        const input = document.getElementById(inputId) as HTMLInputElement;
        const toggle = document.getElementById(toggleId);
        toggle?.addEventListener('click', () => {
          const isPassword = input.getAttribute('type') === 'password';
          input.setAttribute('type', isPassword ? 'text' : 'password');
          toggle.innerHTML = isPassword ? eyeHtml : eyeSlashHtml;
        });
      };
      setupToggle('swal-input-new', 'toggle-new');
      setupToggle('swal-input-confirm', 'toggle-confirm');
    },

    preConfirm: () => {
      const email = (document.getElementById('swal-input-email') as HTMLInputElement).value;
      const password = (document.getElementById('swal-input-new') as HTMLInputElement).value;
      const confirm_password = (document.getElementById('swal-input-confirm') as HTMLInputElement).value;
      
      if (!email || !password || !confirm_password) {
        Swal.showValidationMessage('Password Fields are Required');
        return false;
      }
      
      if (password !== confirm_password) {
        Swal.showValidationMessage("Password don't match");
        return false; 
      }
      
      return { id: user.id, email, password, confirm_password };
    }
  });

  if (formValues) {
    resetPasswordMutation.mutate(formValues);
  }
};
 
  return (
    <div style={styles.wrapper}>
      <LeftMenu />

      <div style={styles.page}>
        <h1 style={styles.title}>
          {editId ? "Update User Management" : "User Management"}
        </h1>

        {/* ── Form Card ── */}
        {(permissions.create || editId) && (
          <div style={styles.card}>
            <form onSubmit={handleSubmit} style={styles.form}>
              {/* Name */}
              <div style={styles.formGroup}>
                <label>Name<span style={{ color: "red" }}>*</span></label>
                <input
                  value={form.name}
                  onChange={(e) => setForm({ ...form, name: e.target.value })}
                  style={styles.input}
                />
                {errors.name && <span style={styles.error}>{errors.name}</span>}
              </div>

              {/* Department */}
              <div style={styles.formGroup}>
                <label>Department</label>
                <Select
                        options={departments.map((d: any) => ({ value: d.id, label: d.name_en }))}
                        value={departments.find((d: any) => String(d.id) === String(form.department_id)) ? { value: form.department_id, label: departments.find((d: any) => String(d.id) === String(form.department_id))?.name_en } : null}
                        onChange={(selected: any) => setForm({ ...form, department_id: selected ? String(selected.value) : "" })}
                        placeholder="search department"
                        isSearchable={true}
                        components={{
                        DropdownIndicator,
                        IndicatorSeparator: null, 
                      }}
                      styles={{
                        control: (provided) => ({
                          ...provided,
                          fontSize: "12px",
                        }),
                        option: (provided) => ({
                          ...provided,
                          fontSize: "12px",
                        }),
                        placeholder: (provided) => ({
                          ...provided,
                          fontSize: "12px",
                        }),
                        singleValue: (provided) => ({
                          ...provided,
                          fontSize: "12px",
                        }),
                        menu: (provided) => ({
                          ...provided,
                          zIndex: 9999, 
                        }),
                      }}
                    />
              </div>

              {/* Email */}
              <div style={styles.formGroup}>
                <label>Email<span style={{ color: "red" }}>*</span></label>
                <input
                  type="text"
                  name="user_email_custom"
                  autoComplete="off"
                  value={form.email}
                  disabled={editId !== null}
                  onChange={(e) => setForm({ ...form, email: e.target.value })}
                  style={styles.input}
                />
                {errors.email && <span style={styles.error}>{errors.email}</span>}
              </div>

              {/* Password */}
              {editId === null && (
              <div style={styles.formGroup}>
                <label>Password<span style={{ color: "red" }}>*</span></label>
                <div style={styles.passwordWrapper}>
                  <input
                    type={showPassword ? "text" : "password"}
                    name="user_password_custom"
                    autoComplete="new-password"
                    value={form.password}
                    onChange={(e) => setForm({ ...form, password: e.target.value })}
                    style={{
                      ...styles.input,
                      ...styles.passwordInput,
                      paddingRight: '40px', 
                    }}
                  />
                  <span style={styles.eyeIcon} onClick={() => setShowPassword(!showPassword)}>
                    {showPassword ? <FaEye /> : <FaEyeSlash />}
                  </span>
                </div>
                {errors.password && <span style={styles.error}>{errors.password}</span>}
              </div>
            )}

              {/* Buttons */}
              <div style={{ display: "flex", gap: "10px", marginTop: "10px", gridColumn: "1 / -1" }}>
                <button type="submit" style={styles.button}>
                  {editId ? "Update User" : "Create User"}
                </button>
                <button
                  type="button"
                  onClick={resetForm}
                  style={{ ...styles.button, background: "#6b7280" }}
                >
                  Cancel
                </button>
              </div>
            </form>
          </div>
        )}

        {/* ── Table Card ── */}
        {(permissions.read) && (
          <div style={styles.tableCard}>

            {/* Search bar */}
            <div style={styles.tableToolbar}>
              <input
                type="text"
                placeholder="Search by name or email..."
                value={searchQuery}
                onChange={(e) => {
                  setSearchQuery(e.target.value);
                  setCurrentPage(1);
                }}
                style={styles.searchInput}
              />
              {searchQuery && (
                <button
                  style={styles.clearBtn}
                  onClick={() => { setSearchQuery(""); setCurrentPage(1); }}
                >
                  ✕ Clear
                </button>
              )}
            </div>

            {isLoading ? (
              <p>Loading...</p>
            ) : (
              <>
                <table style={styles.table}>
                  <thead>
                    <tr>
                      <th style={styles.tableHeader}>No</th>

                      <th
                        style={{ ...styles.tableHeader, ...styles.sortableHeader }}
                        onClick={() => handleSort("name")}
                      >
                        <span style={styles.headerContent}>
                          Name {getSortIcon("name")}
                        </span>
                      </th>
                       <th
                      style={{ ...styles.tableHeader, ...styles.sortableHeader }}
                      onClick={() => handleSort("user_role")}
                    >
                      <span style={styles.headerContent}>
                        Role {getSortIcon("user_role")}
                      </span>
                    </th>
                      <th
                        style={{ ...styles.tableHeader, ...styles.sortableHeader }}
                        onClick={() => handleSort("department")}
                      >
                        <span style={styles.headerContent}>
                          Department {getSortIcon("department")}
                        </span>
                      </th>

                      <th
                        style={{ ...styles.tableHeader, ...styles.sortableHeader }}
                        onClick={() => handleSort("email")}
                      >
                        <span style={styles.headerContent}>
                          Email {getSortIcon("email")}
                        </span>
                      </th>

                      <th style={styles.tableHeader}>Action</th>
                    </tr>
                  </thead>

                  <tbody>
                    {paginatedData.length === 0 ? (
                      <tr>
                        <td colSpan={5} style={styles.emptyState}>
                          {searchQuery ? `No results for "${searchQuery}".` : "No users found."}
                        </td>
                      </tr>
                    ) : (
                      paginatedData.map((item: UserType, index: number) => (
                        <tr key={item.id} style={styles.tableRow}>
                          <td style={styles.tableCell}>{from + index}</td>
                          <td style={styles.tableCell}>{item.name}</td>
                           <td style={styles.tableCell}>{item.user_role}</td>
                          <td style={styles.tableCell}>{(item.department_id != null ? departmentMap[item.department_id] : undefined) || "-"}</td>
                          <td style={styles.tableCell}>{item.email}</td>
                          <td style={styles.tableCell}>
                             <button style={styles.editBtn} onClick={() => handleResetPassword(item)}>Reset Password</button>
                            {permissions.update && (
                              <button style={styles.editBtn} onClick={() => handleEdit(item)}>Edit</button>
                            )}
                            {permissions.delete && (
                              <button style={styles.deleteBtn} onClick={() => handleDelete(item.id)}>Delete</button>
                            )}
                          </td>
                        </tr>
                      ))
                    )}
                  </tbody>
                </table>

                {totalPages > 1 && (
                  <div style={styles.pagination}>
                    <button
                      style={styles.pageBtn}
                      disabled={currentPage === 1}
                      onClick={() => setCurrentPage((prev) => prev - 1)}
                    >
                      Prev
                    </button>
                    <span style={styles.pageInfo}>Page {currentPage} of {totalPages}</span>
                    <button
                      style={styles.pageBtn}
                      disabled={currentPage === totalPages}
                      onClick={() => setCurrentPage((prev) => prev + 1)}
                    >
                      Next
                    </button>
                  </div>
                )}
              </>
            )}
          </div>
        )}
      </div>
    </div>
  );
}

// ── Styles ─────────────────────────────────────────────────────────────────
const styles: any = {
  wrapper: { display: "flex", minHeight: "100vh", background: "#f1f5f9" },
  page: { flex: 1, padding: "30px" },
  title: { fontSize: "24px", fontWeight: "bold", marginBottom: "20px", color: "#1f2937" },

  card: { background: "#fff", padding: "15px", borderRadius: "12px", boxShadow: "0 2px 10px rgba(0,0,0,0.05)", marginBottom: "20px" },
  input: { padding: "8px 10px", border: "1px solid #cbd5e1", borderRadius: "6px", fontSize: "12px" },
  form: {
    display: "grid",
    gridTemplateColumns: "1fr 1fr",
    gap: "15px",
  },

  formGroup: { display: "flex", flexDirection: "column", gap: "6px" },

   button: { padding: "8px 16px", background: "#2563eb", color: "#fff", border: "none", borderRadius: "6px", cursor: "pointer", fontWeight: "600", fontSize: "12px" },

  // ── Table Card ──
  tableCard: { 
    background: "#fff", 
    padding: "15px", 
    borderRadius: "12px", 
    boxShadow: "0 2px 10px rgba(0,0,0,0.05)",
    overflowX: "auto",
    maxWidth: "100%",
  },

  tableToolbar: {
    display: "flex",
    alignItems: "center",
    justifyContent: "flex-end",
    gap: "10px",
    marginBottom: "16px",
  },

  searchInput: {
    width: "280px",
    padding: "9px 14px",
    border: "1px solid #d1d5db",
    borderRadius: "6px",
    fontSize: "14px",
    outline: "none",
  },

  clearBtn: {
    padding: "9px 14px",
    background: "#f3f4f6",
    border: "1px solid #d1d5db",
    borderRadius: "6px",
    cursor: "pointer",
    fontSize: "13px",
    color: "#374151",
  },

  table: {
    width: "100%",
    minWidth: "1100px", 
    borderCollapse: "collapse",
  },

  tableHeader:  { 
    position: "sticky",
    top: 0,
    background: "#f8fafc",
    zIndex: 10,
    padding: "10px 12px", 
    textAlign: "left", 
    fontWeight: "600", 
    borderBottom: "2px solid #e2e8f0",
    fontSize: "12px",
  },

  // Applied on top of tableHeader for sortable columns
  sortableHeader: {
    cursor: "pointer",
  },

  headerContent: {
    display: "inline-flex",
    alignItems: "center",
    gap: "6px",
    fontSize: "12px",
  },

  tableRow: { transition: "background 0.15s" },

  tableCell: { padding: "8px 12px", textAlign: "left", fontSize: "12px" },

  editBtn: { background: "orange", color: "#fff", border: "none", borderRadius: "4px",  padding: "4px 8px", marginRight: "5px", cursor: "pointer" },
  deleteBtn: { background: "red", color: "#fff", border: "none", borderRadius: "4px", padding: "4px 8px", cursor: "pointer" },

  emptyState: {
    textAlign: "center",
    padding: "30px",
    color: "#9ca3af",
    fontSize: "14px",
  },

  pagination: { display: "flex", justifyContent: "center", alignItems: "center", gap: "10px", marginTop: "15px" },
  pageBtn:  { padding: "4px 8px", border: "none", borderRadius: "4px", cursor: "pointer", background: "#2563eb", color: "#fff", fontWeight: "600", fontSize: "12px" },
  pageInfo: { fontWeight: "600", color: "#475569", fontSize: "12px" },

  error: { color: "red", fontSize: "12px", marginTop: "4px" },

  passwordWrapper: {
    position: 'relative',
    display: 'flex',
    alignItems: 'center',
  },

  passwordInput: {
    width: "100%",
    padding: "8px 10px",
    border: "1px solid #ccc",
    borderRadius: "6px",
  },

  eyeIcon: {
    position: 'absolute',
    right: '10px',
    cursor: 'pointer',
    display: 'flex',
    alignItems: 'center',
    color: '#6b7280',
  }
};

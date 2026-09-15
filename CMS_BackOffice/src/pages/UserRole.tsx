import { useMemo, useRef, useState } from "react";
import Swal from "sweetalert2";
import Select, { components } from "react-select";
import LeftMenu from "../components/LeftMenu";

import type { UserRoleType } from "../interfaces/UserRoleType";
import type { UserType } from "../interfaces/UserType";
import type { RoleType } from "../interfaces/RoleType";
import { useGetRBACMenuQuery } from "../hooks/useRbacMenu";
import { useGetAllUsersQuery } from "../hooks/useUser";
import { useGetAllRolesQuery } from "../hooks/useRole";
import { FaSort, FaSortUp, FaSortDown } from "react-icons/fa";
import { usePagination } from "../hooks/usePagination";
import {
  useGetUserRolesQuery,
  useCreateUserRoleMutation,
  useUpdateUserRoleMutation,
  useDeleteUserRoleMutation,
} from "../hooks/useUserRole";

type SortField = "user_name" | "role_name" | "assigned_by";
type SortDirection = "asc" | "desc" | null;

interface SortState {
  field: SortField | null;
  direction: SortDirection;
}

export default function UserRole() {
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

    return allItems.find((i: any) => i.path === '/user-role')?.permissions
      || { create: false, read: false, update: false, delete: false };
  }, [rbacData, rbacLoading]);
  const [currentPage, setCurrentPage] = useState(1);
  const [editId, setEditId] = useState<number | null>(null);
  const [searchQuery, setSearchQuery] = useState("");
  const [sort, setSort] = useState<SortState>({ field: null, direction: null });

  const currentUser =JSON.parse(localStorage.getItem("user") || "{}");

  const loginUser = JSON.parse(localStorage.getItem("user") || "{}");

  const [form, setForm] = useState({
    user_id: "",
    role_id: "",
    assigned_by: String(loginUser?.id || ""),
  });

  const { data, isLoading } = useGetUserRolesQuery(currentPage);
  const { data: usersData } = useGetAllUsersQuery();
  const { data: rolesData } = useGetAllRolesQuery();

  const users: UserType[] =
    usersData?.data || usersData || [];

  const roles: RoleType[] = rolesData?.data || rolesData || [];
  const userRoles: UserRoleType[] = Array.isArray(data) ? data : (data?.data || []);
  const PAGE_SIZE = 10

  const processedUserRoles = useMemo(() => {
    let list = [...userRoles];

    const q = searchQuery.trim().toLowerCase();

    if (q) {
      list = list.filter((p) => {
        return [
          users.find((user: any) => user.id === p.user_id)?.name,
          roles.find((role: any) => role.id === p.role_id)?.name,
        ]
          .filter(Boolean)
          .some((value) =>
            String(value).toLowerCase().includes(q)
          );
      });
    }
    if (sort.field && sort.direction) {
      list.sort((a, b) => {
        let aVal: any = "";
        let bVal: any = "";

        switch (sort.field) {
          case "assigned_by":
            aVal = a.assigned_by ?? "";
            bVal = b.assigned_by ?? "";
            break;


          case "user_name":
            aVal = users.find((user: any) => user.id === a.user_id)?.name ?? "";
            bVal = users.find((user: any) => user.id === b.user_id)?.name ?? "";
            break;
          case "role_name":
            aVal = roles.find((role: any) => role.id === a.role_id)?.name ?? "";
            bVal = roles.find((role: any) => role.id === b.role_id)?.name ?? "";
            break;
        }



        if (typeof aVal === "number") {
          return sort.direction === "asc"
            ? aVal - bVal
            : bVal - aVal;
        }

        return sort.direction === "asc"
          ? String(aVal).localeCompare(String(bVal))
          : String(bVal).localeCompare(String(aVal));
      });
    }

    return list;
  }, [roles, searchQuery, sort, userRoles, users]);

    const { totalPages, from } = usePagination(
    processedUserRoles,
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


  const createMutation = useCreateUserRoleMutation();
  const updateMutation = useUpdateUserRoleMutation();
  const deleteMutation = useDeleteUserRoleMutation();

  const resetForm = () => {
    setEditId(null);

    setForm({
      user_id: "",
      role_id: "",
      assigned_by: String(loginUser?.id || ""),
    });
  };
const handleServerError = (err: any) => {
    const rawErrors =
      err?.message ||
      err?.response?.data?.message ||
      err?.data?.message ||
      err?.response?.data?.errors ||
      err?.data?.errors ||
      err?.errors;
 
    if (rawErrors && typeof rawErrors === "object" && !Array.isArray(rawErrors)) {
      const formattedErrors: Record<string, string> = {};
 
      Object.keys(rawErrors).forEach((key) => {
        const errorVal = rawErrors[key];
        if (Array.isArray(errorVal) && errorVal.length > 0) {
          formattedErrors[key] = errorVal[0];
        } else if (typeof errorVal === "string") {
          formattedErrors[key] = errorVal;
        }
      });
 
      const alertMessage = Object.values(formattedErrors).join("<br />");
      Swal.fire({
        icon: "error",
        title: "Validation Error",
        html: alertMessage || "Validation error occurred.",
        confirmButtonColor: "#2563eb",
      });
    } else {
      const fallbackMessage =
        typeof rawErrors === "string"
          ? rawErrors
          : "Something went wrong with the server validation.";
 
      Swal.fire({
        icon: "error",
        title: "Validation Error",
        text: fallbackMessage,
        confirmButtonColor: "#2563eb",
      });
    }
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();

    if (!form.user_id || !form.role_id) {
      Swal.fire({
        icon: "error",
        title: "Missing Fields",
        text: "Please select both User and Role before submitting.",
      });
      return;
    }

    const payload = {
      user_id: Number(form.user_id),
      role_id: Number(form.role_id),
      assigned_by: loginUser.id,
    };

    try {
      if (editId) {
        await updateMutation.mutateAsync({
          id: editId,
          data: payload,
        });

        Swal.fire({
          icon: "success",
          title: "Success",
          text: "User Role updated successfully!",
          timer: 2000,
          showConfirmButton: false,
        });
      } else {
        await createMutation.mutateAsync(payload);

        Swal.fire({
          icon: "success",
          title: "Success",
          text: "User Role created successfully!",
          timer: 2000,
          showConfirmButton: false,
        });
      }

      resetForm();
    } catch (err: any) {
      handleServerError(err);
    }
  };
  const pageContainerRef = useRef<HTMLDivElement>(null);
  const handleEdit = (
    item: UserRoleType
  ) => {
    setEditId(item.id!);

    setForm({
      user_id: String(item.user_id),
      role_id: String(item.role_id),
      assigned_by: String(loginUser.id),
    });

    window.scrollTo({
      top: 0,
      behavior: "smooth",
    });
    if (pageContainerRef.current) {
      pageContainerRef.current.scrollTo({ top: 0, behavior: "smooth" });
    }
  };

  const handleDelete = (
    item: UserRoleType
  ) => {
    Swal.fire({
      title: "Are you sure?",
      text: "This record will be deleted.",
      icon: "warning",
      showCancelButton: true,
      confirmButtonColor: "#ef4444",
      cancelButtonColor: "#6b7280",
      confirmButtonText: "Delete",
    }).then(async (result) => {
      if (result.isConfirmed && item.id) {
        await deleteMutation.mutateAsync(
          item.id
        );

        Swal.fire({
          icon: "success",
          title: "Deleted",
          text: "User Role deleted successfully!",
          timer: 2000,
          showConfirmButton: false,
        });
      }
    });
  };

  return (
    <div style={styles.wrapper}>
      <LeftMenu />

      <div ref={pageContainerRef} style={styles.page}>
        <h1 style={styles.title}>
          {editId
            ? "Update User Role"
            : "User Role Management"}
        </h1>

        {/* FORM */}
        {(permissions.create || editId) && (
          <div style={styles.card}>
            <form
              onSubmit={handleSubmit}
              style={styles.form}
            >
             <div style={styles.row}>
                {/* User Select */}
                <div style={styles.formGroup}>
                  <label style={styles.label}>
                    User <span style={{ color: "red" }}>*</span>
                  </label>
                  <Select
                    options={users
                      .filter((user: any) => {
                        const currentUserStatus = parseInt(String(currentUser?.is_system_user || 0));
                        const targetUserStatus = parseInt(String(user.is_system_user || 0));

                        if (currentUserStatus === 1) {
                          return true;
                        }
                        return targetUserStatus !== 1;
                      })
                      .map((user: any) => ({
                        value: user.id,
                        label: user.name,
                      }))}
                    value={
                      users.find((user: any) => String(user.id) === String(form.user_id))
                        ? {
                            value: form.user_id,
                            label: users.find((user: any) => String(user.id) === String(form.user_id))?.name,
                          }
                        : null
                    }
                    onChange={(selected: any) =>
                      setForm({ ...form, user_id: selected ? String(selected.value) : "" })
                    }
                    placeholder="Select User"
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
                      option: (provided) => ({ ...provided, fontSize: "12px" }),
                      placeholder: (provided) => ({ ...provided, fontSize: "12px" }),
                      singleValue: (provided) => ({ ...provided, fontSize: "12px" }),
                      menu: (provided) => ({ ...provided, zIndex: 9999 }),
                    }}
                  />
                </div>

                {/* Role Select */}
                <div style={styles.formGroup}>
                  <label style={styles.label}>
                    Role<span style={{ color: "red" }}>*</span>
                  </label>
                  <Select
                    options={roles
                      .filter((role: any) => {
                        if (currentUser?.is_system_user === 1) return true;
                        return role.name !== "SysAdmin";
                      })
                      .map((role: any) => ({
                        value: role.id,
                        label: role.name,
                      }))}
                    value={
                      roles.find((role: any) => String(role.id) === String(form.role_id))
                        ? {
                            value: form.role_id,
                            label: roles.find((role: any) => String(role.id) === String(form.role_id))?.name,
                          }
                        : null
                    }
                    onChange={(selected: any) =>
                      setForm({ ...form, role_id: selected ? String(selected.value) : "" })
                    }
                    placeholder="Select Role"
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
                      option: (provided) => ({ ...provided, fontSize: "12px" }),
                      placeholder: (provided) => ({ ...provided, fontSize: "12px" }),
                      singleValue: (provided) => ({ ...provided, fontSize: "12px" }),
                      menu: (provided) => ({ ...provided, zIndex: 9999 }),
                    }}
                  />
                </div>
              </div>

              <div
                style={{
                  display: "flex",
                  gap: "10px",
                }}
              >
                <button
                  type="submit"
                  style={styles.button}
                >
                  {editId
                    ? "Update"
                    : "Create"}
                </button>

                <button
                  type="button"
                  style={{
                    ...styles.button,
                    background:
                      "#6b7280",
                  }}
                  onClick={resetForm}
                >
                  Cancel
                </button>
              </div>
            </form>
          </div>
        )}

        {/* TABLE */}
        {(permissions.read) && (
          <>
            <div style={styles.tableCard}>
              {/* Search bar */}
              <div style={styles.tableToolbar}>
                <input
                  type="text"
                  placeholder="Search by user name or role"
                  value={searchQuery}
                  onChange={(e) => { setSearchQuery(e.target.value); setCurrentPage(1); }}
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
                <table style={styles.table}>
                  <thead>
                    <tr>
                      <th style={styles.tableHeader}>No.</th>
                      <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("user_name")}>
                        <span style={styles.headerContent}>User {getSortIcon("user_name")}</span>
                      </th>
                      <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("role_name")}>
                        <span style={styles.headerContent}>Role {getSortIcon("role_name")}</span>
                      </th>
                      <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("assigned_by")}>
                        <span style={styles.headerContent}>Assigned By {getSortIcon("assigned_by")}</span>
                      </th>
                      <th style={styles.tableHeader}>Action</th>
                    </tr>
                  </thead>

                  <tbody>
                    {processedUserRoles.map(
                      (item, index) => (
                        <tr key={item.id}>
                          <td style={styles.tableCell}>{from + index}</td>
                          <td style={styles.tableCell}>{users.find((u) => u.id === item.user_id)?.name || "-"}</td>
                          <td style={styles.tableCell}>{roles.find((r) => r.id === item.role_id)?.name || "-"}</td>
                          <td style={styles.tableCell}>{users.find((u) => u.id === item.assigned_by)?.name || "-"}</td>
                          <td style={styles.tableCell}>
                            <div style={styles.actionWrapper}>
                            {permissions.update && (
                              <button
                                style={styles.editBtn}
                                onClick={() => handleEdit(item)}
                              >
                                Edit
                              </button>
                            )}
                            {permissions.delete && (
                              <button
                                style={styles.deleteBtn}
                                onClick={() => handleDelete(item)}
                              >
                                Delete
                              </button>
                            )}
                            </div>
                          </td>
                        </tr>
                      )
                    )}
                  </tbody>
                </table>
              )}
            </div>

            {/* PAGINATION */}
            <div style={styles.pagination}>
              <button
                disabled={currentPage === 1}
                onClick={() => setCurrentPage((p) => p - 1)}
                style={styles.pageButton}
              >
                Prev
              </button>

              <span style={styles.pageInfo}>
                Page {currentPage} /{" "}
                {totalPages}
              </span>

              <button
                disabled={
                  currentPage === totalPages
                }
                onClick={() => setCurrentPage((p) => p + 1)}
                style={styles.pageButton}
              >
                Next
              </button>
            </div>
          </>
        )}
      </div>
    </div>
  );
}

const styles: any = {
  wrapper: { display: "flex", height: "100vh", overflow: "hidden", background: "#f1f5f9", fontFamily: "sans-serif" },
  page: { flex: 1, padding: "20px", height: "100vh", overflowY: "auto", boxSizing: "border-box" },
  title: { marginBottom: "15px", fontSize: "22px", fontWeight: "bold", color: "#1e293b" },
  card: { background: "#fff", padding: "15px", borderRadius: "12px", boxShadow: "0 2px 10px rgba(0,0,0,0.05)", marginBottom: "20px" },
  form: { display: "flex", flexDirection: "column", gap: "10px" },
  label: { fontWeight: "600", fontSize: "12px" },
  input: { padding: "8px 10px", border: "1px solid #cbd5e1", borderRadius: "6px", fontSize: "12px" },
  error: { color: "red", fontSize: "12px", marginTop: "2px" },
  button: { padding: "8px 16px", background: "#2563eb", color: "#fff", border: "none", borderRadius: "6px", cursor: "pointer", fontWeight: "600", fontSize: "12px" },

  // Table Card container with safe horizontal scrolling if needed on smaller screens
  tableCard: { 
    background: "#fff", 
    padding: "15px", 
    borderRadius: "12px", 
    boxShadow: "0 2px 10px rgba(0,0,0,0.05)",
    overflowX: "auto",
    maxWidth: "100%",
  },

  table: {
    width: "100%",
    minWidth: "1100px", 
    borderCollapse: "collapse",
  },

  tableHeader: { 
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

   tableCell: { padding: "8px 12px", textAlign: "left", fontSize: "12px" },

  row: {
    display: "flex",
    gap: "16px",
    width: "100%",
    boxSizing: "border-box",
  },
  formGroup: {
    flex: 1,
    minWidth: 0, // Prevents flex items from overflowing past the row width
    display: "flex",
    flexDirection: "column",
  },

  pagination: { display: "flex", justifyContent: "center", alignItems: "center", gap: "10px", marginTop: "15px" },
  pageButton:  { padding: "4px 8px", border: "none", borderRadius: "4px", cursor: "pointer", background: "#2563eb", color: "#fff", fontWeight: "600", fontSize: "12px" },
  pageInfo: { fontWeight: "600", color: "#475569", fontSize: "12px" },

  contentTextarea: {
    width: "90%",
    padding: "10px",
    border: "1px solid #ccc",
    borderRadius: "6px",
    minHeight: "60px",
  },

  overlay: {
    position: "fixed",
    inset: 0,
    background: "rgba(0,0,0,0.4)",
    display: "flex",
    justifyContent: "center",
    alignItems: "center",
    zIndex: 999,
  },

  modal: {
    background: "#fff",
    padding: "25px",
    borderRadius: "10px",
    boxShadow: "0 20px 25px -5px rgba(0,0,0,0.1)",
    overflowY: "auto",
  },

  detailContent: {
    maxHeight: "70vh",
    overflowY: "auto",
  },

  detailGrid: {
    display: "grid",
    gridTemplateColumns: "1fr 1fr",
    gap: "15px",
  },

  imageGrid: {
    display: "grid",
    gridTemplateColumns: "1fr 1fr",
    gap: "15px",
  },

  detailImage: {
    width: "100%",
    height: "220px",
    objectFit: "cover",
    borderRadius: "8px",
    border: "1px solid #ddd",
  },

  textarea: {
    padding: "12px",
    borderRadius: "8px",
    border: "1px solid #ccc",
    outline: "none",
    resize: "vertical", // allow only vertical resize
    minHeight: "100px",
    fontFamily: "inherit",
    fontSize: "12px",
  },

  tableToolbar: {
    display: "flex",
    alignItems: "center",
    justifyContent: "flex-end",
    gap: "10px",
    marginBottom: "12px",
  },

  searchInput: {
    width: "280px",
    padding: "9px 14px",
    border: "1px solid #d1d5db",
    borderRadius: "6px",
    fontSize: "12px",
    outline: "none",
  },

  clearBtn: {
    padding: "7px 12px",
    background: "#f3f4f6",
    border: "1px solid #d1d5db",
    borderRadius: "6px",
    cursor: "pointer",
    fontSize: "12px",
    color: "#374151",
  },

  sortableHeader: { cursor: "pointer" },

  headerContent: {
    display: "inline-flex",
    alignItems: "center",
    gap: "6px",
  },

  tableRow: { transition: "background 0.15s" },
  emptyState: {
    textAlign: "center",
    padding: "20px",
    color: "#9ca3af",
    fontSize: "12px",
  },
  actionWrapper: {
    display: "grid",
    gridTemplateColumns: "repeat(2, auto)", // Exactly two buttons per row
    gap: "5px",                             // Space between buttons
    alignItems: "center",
  },

  editBtn: { background: "orange", color: "#fff", border: "none", borderRadius: "4px",  padding: "4px 8px", marginRight: "5px", cursor: "pointer" },
  deleteBtn: { background: "red", color: "#fff", border: "none", borderRadius: "4px", padding: "4px 8px", cursor: "pointer" },

  detailBtn: {
    background: "#2563eb",
    color: "#fff",
    border: "none",
    padding: "4px 8px",
    cursor: "pointer",
    borderRadius: "4px",
  },

  previewBtn: {
    background: "#51555c",
    color: "#fff",
    border: "none",
    padding: "4px 8px",
    cursor: "pointer",
    borderRadius: "4px",
  },

}
import { useMemo, useRef, useState } from "react";
import LeftMenu from "../components/LeftMenu";
import type { PermissionRoleType } from "../interfaces/PermissionRoleType";
import Swal from "sweetalert2";
import { useGetRBACMenuQuery } from "../hooks/useRbacMenu";
import { getMenuForPermissionRole } from "../hooks/useMenu";
import { useGetAllRolesQuery } from "../hooks/useRole";
import { usePagination } from "../hooks/usePagination";
import { FaSort, FaSortUp, FaSortDown } from "react-icons/fa";
import Select, { components } from "react-select";
import {
  useGetPermissionRolesQuery,
  useCreatePermissionRoleMutation,
  useUpdatePermissionRoleMutation,
  useDeletePermissionRoleMutation,
} from "../hooks/usepermissionRole";

type SortField = "role_name" | "menu_name";
type SortDirection = "asc" | "desc" | null;

interface SortState {
  field: SortField | null;
  direction: SortDirection;
}

export default function PermissionRole() {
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

    return allItems.find((i: any) => i.path === '/permission-role')?.permissions
      || { create: false, read: false, update: false, delete: false };
  }, [rbacData, rbacLoading]);

  const [form, setForm] = useState({
    "role_id": "",
    "menu_id": "",
    "enable_create": "0",
    "enable_update": "0",
    "enable_delete": "0",
    "enable_read": "0",
  });

  const [editId, setEditId] = useState<number | null>(null);
  const [searchQuery, setSearchQuery] = useState("");
  const [sort, setSort] = useState<SortState>({ field: null, direction: null });
  const [currentPage, setCurrentPage] = useState(1);
  const PAGE_SIZE = 10;

  const { data, isLoading } = useGetPermissionRolesQuery();

  const { data: menus = [] } = getMenuForPermissionRole();
  const { data: roles = [] } = useGetAllRolesQuery();
  const { mutateAsync: createPermissionRole } = useCreatePermissionRoleMutation();
  const { mutateAsync: updatePermissionRole } = useUpdatePermissionRoleMutation();
  const { mutateAsync: deletePermissionRole } = useDeletePermissionRoleMutation();

  const permissionroles = Array.isArray(data) ? data : (data?.data || []);

  const processedPermissionRoles = useMemo(() => {
    let list = [...permissionroles];

    const q = searchQuery.trim().toLowerCase();
    if (q) {
      list = list.filter((p) => {
        const roleName =
          roles.find((role: any) => String(role.id) === String(p.role_id))
            ?.name ?? "";

        const menuName =
          menus.find((menu: any) => String(menu.id) === String(p.menu_id))
            ?.name_en ?? "";

        return (
          roleName.toLowerCase().includes(q) ||
          menuName.toLowerCase().includes(q)
        );
      });
    }

    if (sort.field && sort.direction) {
      list.sort((a, b) => {
        let aVal: any = "";
        let bVal: any = "";

        switch (sort.field) {
          case "menu_name":
            aVal = menus.find((menu: any) => String(menu.id) === String(a.menu_id))?.name_en ?? "";
            bVal = menus.find((menu: any) => String(menu.id) === String(b.menu_id))?.name_en ?? "";
            break;

          case "role_name":
            aVal = roles.find((role: any) => String(role.id) === String(a.role_id))?.name ?? "";
            bVal = roles.find((role: any) => String(role.id) === String(b.role_id))?.name ?? "";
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
  }, [permissionroles, searchQuery, sort, menus, roles]);

  const { paginatedItems: paginatedData, totalPages, from } = usePagination(
    processedPermissionRoles,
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

  const [errors, setErrors] = useState<Record<string, string>>({
    "role_id": "",
    "menu_id": "",
    "enable_create": "0",
    "enable_update": "0",
    "enable_delete": "0",
    "enable_read": "0",
  });

  const resetForm = () => {
    setEditId(null);
    setForm({
      "role_id": "",
      "menu_id": "",
      "enable_create": "0",
      "enable_update": "0",
      "enable_delete": "0",
      "enable_read": "0",
    });

    clearErrors();
  };

  const clearErrors = () => {
    setErrors({
      "role_id": "",
      "menu_id": "",
      "enable_create": "0",
      "enable_update": "0",
      "enable_delete": "0",
      "enable_read": "0",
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

      setErrors((prev) => ({ ...prev, ...formattedErrors }));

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
    clearErrors();

    let hasClientError = false;
    const clientErrors: Record<string, string> = {};

    if (!form.role_id) { clientErrors.role_id = "Roles is required."; hasClientError = true; }
    if (!form.menu_id) { clientErrors.menu_id = "Menu is required."; hasClientError = true; }

    if (hasClientError) {
      setErrors((prev) => ({ ...prev, ...clientErrors }));
      window.scrollTo({ top: 0, behavior: "smooth" });
      return;
    }

    const payload: any = {
      role_id: Number(form.role_id),
      menu_id: Number(form.menu_id),
      enable_create: form.enable_create,
      enable_update: form.enable_update,
      enable_delete: form.enable_delete,
      enable_read: form.enable_read
    };

    try {
      if (editId) {
        await updatePermissionRole({ id: editId, ...payload });
        resetForm();
      } else {
        await createPermissionRole(payload);
        resetForm();
      }
    } catch (err: any) {
      handleServerError(err);
    }
  };
  const pageContainerRef = useRef<HTMLDivElement>(null);

  const handleEdit = (item: PermissionRoleType) => {
    setEditId(item.id);

    setForm({
      role_id: String(item.role_id),
      menu_id: String(item.menu_id),
      enable_create: String(item.enable_create),
      enable_update: String(item.enable_update),
      enable_delete: String(item.enable_delete),
      enable_read: String(item.enable_read),
    });
     if (pageContainerRef.current) {
    pageContainerRef.current.scrollTo({ top: 0, behavior: "smooth" });
  }
  };

  const handleDeleteClick = (item: PermissionRoleType) => {
    Swal.fire({
      title: "Are you sure?",
      text: `Do you really want to delete this Permission Role"?`,
      icon: "warning",
      showCancelButton: true,
      confirmButtonColor: "#ef4444",
      confirmButtonText: "Yes, delete it!",
      cancelButtonText: "Cancel"
    }).then((result) => {
      if (result.isConfirmed) {
        deletePermissionRole(item.id);
      }
    });
  };

  return (
    <div style={styles.wrapper}>
      <LeftMenu />

      <div ref={pageContainerRef} style={styles.page}>
        <h1 style={styles.title}>
          {editId ? "Update Permission Role" : "Permission Role Management"}
        </h1>
        {(permissions.create || editId) && (
          <div style={styles.card}>
            <form onSubmit={handleSubmit} style={styles.form}>
              <div style={styles.row}>
                  {/* Roles Select */}
                  <div style={styles.formGroup}>
                    <label style={styles.label}>Roles <span style={{ color: "red" }}>*</span></label>
                    <Select
                      options={roles
                        .filter((role: any) => {
                          const isCurrentUserAdmin = parseInt(String(user?.is_system_user || 0)) === 1;
                          if (isCurrentUserAdmin) {
                            return true;
                          }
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
                          borderColor: errors.role_id ? "red" : "#ccc",
                        }),
                        option: (provided) => ({ ...provided, fontSize: "12px" }),
                        placeholder: (provided) => ({ ...provided, fontSize: "12px" }),
                        singleValue: (provided) => ({ ...provided, fontSize: "12px" }),
                        menu: (provided) => ({ ...provided, zIndex: 9999 }),
                      }}
                    />
                    {errors.role_id && <span style={styles.error}>{errors.role_id}</span>}
                  </div>

                  {/* Menus Select */}
                  <div style={styles.formGroup}>
                    <label style={styles.label}>Menus <span style={{ color: "red" }}>*</span></label>
                    <Select
                      options={menus
                        .filter((d: any) => {
                          const name = String(d.name_en || d.name || "").toLowerCase();
                          const path = String(d.menu_path || d.path || "").toLowerCase();
                          return name !== "dashboard" && path !== "/dashboard";
                        })
                        .map((d: any) => ({
                          value: d.id,
                          label: d.name_en,
                        }))}
                      value={
                        menus.find((d: any) => String(d.id) === String(form.menu_id))
                          ? {
                              value: form.menu_id,
                              label: menus.find((d: any) => String(d.id) === String(form.menu_id))?.name_en,
                            }
                          : null
                      }
                      onChange={(selected: any) =>
                        setForm({ ...form, menu_id: selected ? String(selected.value) : "" })
                      }
                      placeholder="Select Menu"
                      isSearchable={true}
                      components={{
                        DropdownIndicator,
                        IndicatorSeparator: null,
                      }}
                      styles={{
                        control: (provided) => ({
                          ...provided,
                          fontSize: "12px",
                          borderColor: errors.menu_id ? "red" : "#ccc",
                        }),
                        option: (provided) => ({ ...provided, fontSize: "12px" }),
                        placeholder: (provided) => ({ ...provided, fontSize: "12px" }),
                        singleValue: (provided) => ({ ...provided, fontSize: "12px" }),
                        menu: (provided) => ({ ...provided, zIndex: 9999 }),
                      }}
                    />
                    {errors.menu_id && <span style={styles.error}>{errors.menu_id}</span>}
                  </div>
                </div>

              <div style={{ ...styles.formGroup, marginTop: "10px" }}>
                <label style={styles.label}>Permission Allow</label>
                <div style={{ display: "flex", gap: "20px", marginTop: "8px" }}>
                  {[
                    { key: "enable_create", label: "Create" },
                    { key: "enable_read", label: "Read" },
                    { key: "enable_update", label: "Update" },
                    { key: "enable_delete", label: "Delete" },
                  ].map((item) => (
                    <label key={item.key} style={{ display: "flex", alignItems: "center", gap: "6px", cursor: "pointer" }}>
                      <input
                        type="checkbox"
                        checked={form[item.key as keyof typeof form] === "1"}
                        onChange={(e) =>
                          setForm({ ...form, [item.key]: e.target.checked ? "1" : "0" })
                        }
                        style={{ width: "16px", height: "16px" }}
                      />
                      <span style={{ fontSize: "14px", color: "#374151" }}>{item.label}</span>
                    </label>
                  ))}
                </div>
              </div>

              <div style={{ display: "flex", gap: "12px", marginTop: "10px" }}>
                <button type="submit" style={styles.button}>
                  {editId ? "Update Permission Role" : "Create Permission Role"}
                </button>
                <button type="button" onClick={resetForm} style={{ ...styles.button, background: "#6b7280" }}>
                  Cancel
                </button>
              </div>
            </form>
          </div>
        )}

        {(permissions.read) && (
          <>
            <div style={styles.tableCard}>
              <div style={styles.tableToolbar}>
                <input
                  type="text"
                  placeholder="Search by menu or role..."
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
                      <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("role_name")}>
                        <span style={styles.headerContent}>Role {getSortIcon("role_name")}</span>
                      </th>
                      <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("menu_name")}>
                        <span style={styles.headerContent}>Menu {getSortIcon("menu_name")}</span>
                      </th>
                      <th style={styles.tableHeader}>Permission Allow</th>
                      <th style={styles.tableHeader}>Action</th>
                    </tr>
                  </thead>
                  <tbody>
                    {paginatedData.map((item: PermissionRoleType, index: number) => (
                      <tr key={item.id}>
                        <td style={styles.tableCell}>{from + index}</td>
                        <td style={styles.tableCell}>
                          {roles.find((role: any) => String(role.id) === String(item.role_id))?.name || "-"}
                        </td>
                        <td style={styles.tableCell}>
                          {menus.find((menu: any) => String(menu.id) === String(item.menu_id))?.name_en || "-"}
                        </td>
                        <td style={styles.tableCell}>
                          {["enable_create", "enable_read", "enable_update", "enable_delete"]
                            .filter((key) => item[key as keyof PermissionRoleType] == "1")
                            .map((key) => {
                              const label = key.replace("enable_", "");
                              return label.charAt(0).toUpperCase() + label.slice(1);
                            })
                            .join(" | ") || "-"}
                        </td>
                        <td style={styles.tableCell}>
                          <div style={styles.actionWrapper}>
                          {permissions.update && (
                            <button style={styles.editBtn} onClick={() => handleEdit(item)}>Edit</button>
                          )}
                          {permissions.delete && (
                            <button style={styles.deleteBtn} onClick={() => handleDeleteClick(item)}>Delete</button>
                          )}
                          </div>
                        </td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              )}
            </div>

            {totalPages > 1 && (
              <div style={styles.pagination}>
                <button
                  style={styles.pageButton}
                  disabled={currentPage === 1}
                  onClick={() => setCurrentPage((prev) => prev - 1)}
                >
                  Prev
                </button>
                <span style={styles.pageInfo}>Page {currentPage} of {totalPages}</span>
                <button
                  style={styles.pageButton}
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

  tableheader: { 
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
  pageButton: { padding: "4px 8px", border: "none", borderRadius: "4px", cursor: "pointer", background: "#2563eb", color: "#fff", fontWeight: "600", fontSize: "12px" },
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

  editBtn: {
    background: "orange",
    color: "#fff",
    border: "none",
    padding: "4px 8px",
    cursor: "pointer",
    borderRadius: "4px",
  },

  deleteBtn: {
    background: "red",
    color: "#fff",
    border: "none",
    padding: "4px 8px",
    cursor: "pointer",
    borderRadius: "4px",
  },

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
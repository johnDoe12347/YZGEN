import { useMemo, useState } from "react";
import LeftMenu from "../components/LeftMenu";
import Swal from "sweetalert2";
import { useGetRBACMenuQuery } from "../hooks/useRbacMenu";
import { FaSort, FaSortUp, FaSortDown } from "react-icons/fa";
interface RoleType {
  id: number;
  name: string;
  guard_name: string | null;
}
import { usePagination } from "../hooks/usePagination";
import {
  useGetRolesQuery,
  useCreateRoleMutation,
  useUpdateRoleMutation,
  useDeleteRoleMutation,
} from "../hooks/useRole";

type SortField = "role_name" | "guard_name";
type SortDirection = "asc" | "desc" | null;

interface SortState {
  field: SortField | null;
  direction: SortDirection;
}

export default function Role() {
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

    return allItems.find((i: any) => i.path === '/role')?.permissions 
           || { create: false, read: false, update: false, delete: false };
  }, [rbacData, rbacLoading]);
  const [form, setForm] = useState({
    name: "",
    guard_name: "",
  });

  const [editId, setEditId] = useState<number | null>(null);
    const [sort, setSort] = useState<SortState>({ field: null, direction: null });
  const [searchQuery, setSearchQuery] = useState("");
  const [currentPage, setCurrentPage] = useState(1);

  // Pagination hook
  const { data, isLoading } = useGetRolesQuery(currentPage);

  const { mutateAsync: createRole } = useCreateRoleMutation();
  const { mutateAsync: updateRole } = useUpdateRoleMutation();
  const { mutateAsync: deleteRole } = useDeleteRoleMutation();

  const roles = Array.isArray(data) ? data : (data?.data || []);
  const totalItems = data?.total || 0;
  const PAGE_SIZE = 10;

   const processedRoles = useMemo(() => {
      let list = [...roles];
      const q = searchQuery.trim().toLowerCase();
      if (q) {
        list = list.filter(
          (p) =>
            (p.name ?? "").toLowerCase().includes(q) ||
            (p.guard_name ?? "").toLowerCase().includes(q)
        );
      }
  
      if (sort.field && sort.direction) {
        list.sort((a, b) => {
          let aVal: any = "";
          let bVal: any = "";
          switch (sort.field) {
            case "role_name":
              aVal = a.name ?? "";
              bVal = b.name ?? "";
              break;
            case "guard_name":
              aVal = a.guard_name ?? "";
              bVal = b.guard_name ?? "";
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
    }, [roles, searchQuery, sort]);

    const { paginatedItems: paginatedData, totalPages, from } = usePagination(
    processedRoles,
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
    name: "",
    guard_name: "",
  });

  // RESET FORM
  const resetForm = () => {
    setEditId(null);
    setForm({
      name: "",
      guard_name: "",
    });
    clearErrors();
  };

  const clearErrors = () => {
    setErrors({
      name: "",
      guard_name: "",
    });
  };
  
// SERVER VALIDATION ERROR HANDLER
  const handleServerError = (err: any) => {
    const responseData = err?.response?.data || err?.data || err;
    const rawErrors = 
      (responseData?.message && typeof responseData.message === "object")
        ? responseData.message
        : responseData?.errors || responseData?.message || err?.message;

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

  // SUBMIT HANDLER
  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    clearErrors();

    let hasClientError = false;
    const clientErrors: Record<string, string> = {};

    if (!form.name?.trim()) {
      clientErrors.name = "Role Name is required.";
      hasClientError = true;
    }

    if (hasClientError) {
      setErrors((prev) => ({ ...prev, ...clientErrors }));
      window.scrollTo({ top: 0, behavior: "smooth" });
      return; 
    }

    const payload = {
      name: form.name.trim(),
      guard_name: form.guard_name?.trim() || null,
    };

    try {
      if (editId) {
        await updateRole({ id: editId, ...payload });
        resetForm();
      } else {
        await createRole(payload);
        resetForm();
      }
    } catch (err: any) {
      handleServerError(err);
    }
  };

  // EDIT OPERATION
  const handleEdit = (item: RoleType) => {
    setEditId(item.id);
    clearErrors();

    setForm({
      name: item.name || "",
      guard_name: item.guard_name || "",
    });

    window.scrollTo({ top: 0, behavior: "smooth" });
  };

  // DELETE OPERATION
  const handleDeleteClick = (item: RoleType) => {
    Swal.fire({
      title: "Are you sure?",
      text: `Do you really want to delete "${item.name || "this role"}"?`,
      icon: "warning",
      showCancelButton: true,
      confirmButtonColor: "#ef4444", 
      confirmButtonText: "Yes, delete it!",
      cancelButtonText: "Cancel"
    }).then((result) => {
      if (result.isConfirmed) {
        deleteRole(item.id).catch((err) => handleServerError(err));
      }
    });
  };

  return (
    <div style={styles.wrapper}>
      <LeftMenu />

      <div style={styles.page}>
        <h1 style={styles.title}>
          {editId ? "Update Role Management" : "Role Management"}
        </h1>
         {(permissions.create || editId) && (
        <div style={styles.card}>
          <form onSubmit={handleSubmit} style={styles.form}>

            {/* ROW: Role Name & Guard Name */}
            <div style={styles.row}>
              <div style={styles.formGroup}>
                <label style={styles.label}>Role Name <span style={{ color: "red" }}>*</span></label>
                <input
                  value={form.name}
                  onChange={(e) => setForm({ ...form, name: e.target.value })}
                  style={{ ...styles.input, borderColor: errors.name ? "red" : "#ccc" }}
                  placeholder="e.g. Admin"
                />
                {errors.name && <span style={styles.error}>{errors.name}</span>}
              </div>

              <div style={styles.formGroup}>
                <label style={styles.label}>Guard Name</label>
                <input
                  value={form.guard_name}
                  onChange={(e) => setForm({ ...form, guard_name: e.target.value })}
                  style={{ ...styles.input, borderColor: errors.guard_name ? "red" : "#ccc" }}
                  placeholder="e.g. web"
                />
                {errors.guard_name && <span style={styles.error}>{errors.guard_name}</span>}
              </div>
            </div>

            <div style={{ display: "flex", gap: "12px", marginTop: "10px" }}>
              <button type="submit" style={styles.button}>
                {editId ? "Update Role" : "Create Role"}
              </button>
              <button type="button" onClick={resetForm} style={{ ...styles.button, background: "#6b7280" }}>
                Cancel
              </button>
            </div>
          </form>
        </div>
         )}

        {/* TABLE VIEW */}
        {(permissions.read) && (
          <>
        <div style={styles.tableCard}>
           {/* Search bar */}
            <div style={styles.tableToolbar}>
              <input
                type="text"
                placeholder="Search by role name and guard name"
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
                    <span style={styles.headerContent}>Role Name {getSortIcon("role_name")}</span>
                  </th>
                  <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("guard_name")}>
                    <span style={styles.headerContent}>Guard Name {getSortIcon("guard_name")}</span>
                  </th>
                  <th style={styles.tableHeader}>Action</th>
                </tr>
              </thead>
              <tbody>
                {paginatedData.length === 0 ? (
                  <tr>
                    <td colSpan={4} style={{ ...styles.tableCell, textAlign: "center" }}>No roles found.</td>
                  </tr>
                ) : (
                  paginatedData.map((item: RoleType, index: number) => (
                    <tr key={item.id}>
                      <td style={styles.tableCell}>{from + index}</td>
                      <td style={styles.tableCell}>{item.name || "-"}</td>
                      <td style={styles.tableCell}>{item.guard_name || "-"}</td>
                      <td style={styles.tableCell}>
                        {permissions.update && (
                        <button style={styles.editBtn} onClick={() => handleEdit(item)}>Edit</button>
                        )}
                        {permissions.delete && (
                        <button style={styles.deleteBtn} onClick={() => handleDeleteClick(item)}>Delete</button>
                        )}
                      </td>
                    </tr>
                  ))
                )}
              </tbody>
            </table>
          )}
        </div>

        {/* PAGINATION SECTION */}
        {totalItems > 10 && (
          <div style={styles.pagination}>
            <button
              disabled={currentPage === 1}
              onClick={() => setCurrentPage((prev) => Math.max(prev - 1, 1))}
              style={{ ...styles.pageBtn, opacity: currentPage === 1 ? 0.5 : 1 }}
            >
              Prev
            </button>
            <span style={styles.pageInfo}>
              Page {currentPage} of {totalPages} (Total: {totalItems})
            </span>
            <button
              disabled={currentPage === totalPages}
              onClick={() => setCurrentPage((prev) => Math.min(prev + 1, totalPages))}
              style={{ ...styles.pageBtn, opacity: currentPage === totalPages ? 0.5 : 1 }}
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
  wrapper: {
    display: "flex",
    minHeight: "100vh",
    background: "#f1f5f9",
  },

  page: {
    flex: 1,
    padding: "30px",
  },

  title: { fontSize: "24px", fontWeight: "bold", marginBottom: "20px", color: "#1f2937" },

  card: { background: "#fff", padding: "15px", borderRadius: "12px", boxShadow: "0 2px 10px rgba(0,0,0,0.05)", marginBottom: "20px" },

  form: {
    display: "flex",
    flexDirection: "column",
    gap: "12px",
  },

  input: {
    padding: "12px",
    borderRadius: "8px",
    border: "1px solid #ccc",
    outline: "none",
  },

   button: { padding: "8px 16px", background: "#2563eb", color: "#fff", border: "none", borderRadius: "6px", cursor: "pointer", fontWeight: "600", fontSize: "12px" },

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

  editBtn: { background: "orange", color: "#fff", border: "none", borderRadius: "4px",  padding: "4px 8px", marginRight: "5px", cursor: "pointer" },
  deleteBtn: { background: "red", color: "#fff", border: "none", borderRadius: "4px", padding: "4px 8px", cursor: "pointer" },

  formGroup: {
    display: "flex",
    flexDirection: "column",
    gap: "6px",
  },

  label: {
    fontSize: "14px",
    fontWeight: "600",
    color: "#374151",
  },

  pagination: { display: "flex", justifyContent: "center", alignItems: "center", gap: "10px", marginTop: "15px" },
  pageBtn:  { padding: "4px 8px", border: "none", borderRadius: "4px", cursor: "pointer", background: "#2563eb", color: "#fff", fontWeight: "600", fontSize: "12px" },
  pageInfo: { fontWeight: "600", color: "#475569", fontSize: "12px" },

  error: {
    color: "red",
    fontSize: "12px",
    marginTop: "4px",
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

  sortableHeader: { cursor: "pointer" },

  headerContent: {
    display: "inline-flex",
    alignItems: "center",
    gap: "6px",
  },

  tableRow: { transition: "background 0.15s" },
  emptyState: {
    textAlign: "center",
    padding: "30px",
    color: "#9ca3af",
    fontSize: "14px",
  },
  actionWrapper: {
    display: "grid",
    gridTemplateColumns: "repeat(2, auto)", // Exactly two buttons per row
    gap: "5px",                             // Space between buttons
    alignItems: "center",
  },

};
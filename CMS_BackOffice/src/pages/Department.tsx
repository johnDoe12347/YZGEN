import { useMemo, useState } from "react";
import LeftMenu from "../components/LeftMenu";
import Swal from "sweetalert2";
import { FaSort, FaSortUp, FaSortDown } from "react-icons/fa";
import { useGetRBACMenuQuery } from "../hooks/useRbacMenu";
import { usePagination } from "../hooks/usePagination";
import type { DepartmentType } from "../interfaces/DepartmentType";
import {
  useCreateDepartmentMutation,
  useDeleteDepartmentMutation,
  useGetDepartmentsQuery,
  useUpdateDepartmentMutation,
} from "../hooks/useDepartments";

type SortField =
  | "name_en"
  | "code"
  | "extension_phone"
  | "email"
  | "is_public_contact";

type SortDirection = "asc" | "desc" | null;

interface SortState {
  field: SortField | null;
  direction: SortDirection;
}

export default function Department() {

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

    return allItems.find((i: any) => i.path === '/department')?.permissions
      || { create: false, read: false, update: false, delete: false };
  }, [rbacData, rbacLoading]);

  const [form, setForm] = useState({
    code: "",
    extension_phone: "",
    email: "",
    created_at: "",
    updated_at: "",
    name_en: "",
    name_my: "",
    is_public_contact:0,
  });

  //define error state for form validation
  const [errors, setErrors] = useState({
    name_en: "",
    name_my: "",
    code: "",
  });

  //define variable for edit process with stateChange function  
  const [editId, setEditId] = useState<number | null>(null);
  const [currentPage, setCurrentPage] = useState(1);
  const [searchQuery, setSearchQuery] = useState("");

  const [sort, setSort] = useState<SortState>({
    field: null,
    direction: null,
  });
  //define query and mutation 
  const { data, isLoading } = useGetDepartmentsQuery(currentPage);

  //pagination logic
  const departments = Array.isArray(data) ? data : data?.data || [];
 const PAGE_SIZE = 10;

const processedDepartments = useMemo(() => {
    let list = [...departments];

    const q = searchQuery.trim().toLowerCase();

    if (q) {
      list = list.filter((item) =>
        [
          item.name_en,
          item.name_my,
          item.code,
          item.extension_phone,
          item.email,
          item.is_public_contact,
        ]
          .filter(Boolean)
          .some((value) =>
            String(value).toLowerCase().includes(q)
          )
      );
    }

    if (sort.field && sort.direction) {
      list.sort((a, b) => {
        let aVal = a[sort.field!];
        let bVal = b[sort.field!];

        if (aVal == null) aVal = "";
        if (bVal == null) bVal = "";

        if (sort.field === "is_public_contact") {
          const numA = Number(aVal) || 0;
          const numB = Number(bVal) || 0;
          return sort.direction === "asc" ? numA - numB : numB - numA;
        }

        const strA = String(aVal);
        const strB = String(bVal);

        return sort.direction === "asc"
          ? strA.localeCompare(strB)
          : strB.localeCompare(strA);
      });
    }

    return list;
  }, [departments, searchQuery, sort]);

  
   const { paginatedItems: paginatedData, totalPages, from } = usePagination(
    processedDepartments,
    currentPage,
    { pageSize: PAGE_SIZE, onPageChange: setCurrentPage }
  );

  const handleSort = (field: SortField) => {
    setSort((prev) => {
      if (prev.field !== field)
        return { field, direction: "asc" };

      if (prev.direction === "asc")
        return { field, direction: "desc" };

      return {
        field: null,
        direction: null,
      };
    });
  };

  const getSortIcon = (field: SortField) => {
    if (sort.field !== field)
      return <FaSort style={{ opacity: 0.35 }} />;

    return sort.direction === "asc"
      ? <FaSortUp />
      : <FaSortDown />;
  };


  //mutations for create, update and delete
  const createMutation = useCreateDepartmentMutation();
  const updateMutation = useUpdateDepartmentMutation();
  const deleteMutation = useDeleteDepartmentMutation();

  const validate = () => {
    let valid = true;

    const error = {
      name_en: "",
      name_my: "",
      code: "",
    };

    if (!form.name_en.trim()) {
      error.name_en = "Department Name (English) is required";
      valid = false;
    }

    if (!form.code.trim()) {
      error.code = "Department Code is required";
      valid = false;
    }

    setErrors(error);
    return valid;
  };

  const handleSubmit = (e: React.SubmitEvent<HTMLFormElement>) => {
    e.preventDefault();

    if (!validate()) return;

    if (editId) {
      updateMutation.mutate(
        { id: editId, data: form },
        {
          onSuccess: () => {
            setEditId(null);
            setForm({
              code: "",
              extension_phone: "",
              email: "",
              created_at: "",
              updated_at: "",
              name_en: "",
              name_my: "",
              is_public_contact:0
            });
          },
        },
      );
    } else {
      createMutation.mutate(form, {
        onSuccess: () =>
          setForm({
            code: "",
            extension_phone: "",
            email: "",
            created_at: "",
            updated_at: "",
            name_en: "",
            name_my: "",
            is_public_contact:0
          }),
      });
    }
  };

  //edit process 
  const handleEdit = (item: DepartmentType) => {
    setEditId(item.id);
    setForm({
      code: item.code,
      extension_phone: item.extension_phone,
      email: item.email,
      created_at: item.created_at,
      updated_at: item.updated_at,
      name_en: item.name_en,
      name_my: item.name_my,
      is_public_contact: item.is_public_contact ? 1 : 0
    });
    window.scrollTo({ top: 0, behavior: "smooth" });
  };

  const resetForm = () => {
    setEditId(null);

    setForm({
      code: "",
      extension_phone: "",
      email: "",
      created_at: "",
      updated_at: "",
      name_en: "",
      name_my: "",
      is_public_contact:0
    });

    setErrors({
      name_en: "",
      name_my: "",
      code: "",
    });
  };

  const handleDelete = (id: number) => {
    Swal.fire({
      title: "Are you sure?",
      text: "You won't be able to revert this action!",
      icon: "warning",
      showCancelButton: true,
      confirmButtonColor: "#ef4444",
      cancelButtonColor: "#6b7280",
      confirmButtonText: "Yes, delete it!"
    }).then((result) => {
      if (result.isConfirmed) {
        deleteMutation.mutate(id, {
          onSuccess: () => {
            Swal.fire({
              title: "Deleted!",
              text: "The department has been deleted.",
              icon: "success",
              confirmButtonColor: "#2563eb"
            });
          }
        });
      }
    });
  };

  return (
    <div style={styles.wrapper}>
      {/* LEFT MENU */}
      <LeftMenu />

      {/* MAIN CONTENT */}
      <div style={styles.page}>
        <h1 style={styles.title}>{editId ? "Update Department" : "Department Management"}</h1>

        {/* FORM CARD */}
        {(permissions.create || editId) && (
          <div style={styles.card}>
            <form onSubmit={handleSubmit} style={styles.form}>
              <div style={styles.formGroup}>
                <label style={styles.label}>Department Name (English)<span style={{ color: "red" }}>*</span></label>
                <input
                  value={form.name_en}
                  onChange={(e) => setForm({ ...form, name_en: e.target.value })}
                  style={styles.input}
                />
                {errors.name_en && (
                  <span style={styles.error}>{errors.name_en}</span>
                )}
              </div>

              <div style={styles.formGroup}>
                <label style={styles.label}>Department Name (Myanmar)</label>
                <input
                  value={form.name_my}
                  onChange={(e) => setForm({ ...form, name_my: e.target.value })}
                  style={styles.input}
                />
                {errors.name_my && (
                  <span style={styles.error}>{errors.name_my}</span>
                )}
              </div>

              <div style={styles.formGroup}>
                <label style={styles.label}>Department Code <span style={{ color: "red" }}>*</span></label>
                <input
                  value={form.code}
                  onChange={(e) => setForm({ ...form, code: e.target.value })}
                  style={styles.input}
                />
                {errors.code && (
                  <span style={styles.error}>{errors.code}</span>
                )}
              </div>

              <div style={styles.formGroup}>
                <label style={styles.label}>Extension Phone</label>
                <input
                  value={form.extension_phone}
                  onChange={(e) =>
                    setForm({
                      ...form,
                      extension_phone: e.target.value,
                    })
                  }
                  style={styles.input}
                />
              </div>

              <div style={styles.formGroup}>
                <label style={styles.label}>Email Address</label>
                <input
                  type="email"
                  value={form.email}
                  onChange={(e) => setForm({ ...form, email: e.target.value })}
                  style={styles.input}
                />
              </div>

              <div style={styles.formGroup}>
              <label style={styles.label}>Is Public Contact</label>
              <select 
                value={form.is_public_contact} 
                onChange={(e) => setForm({ ...form, is_public_contact: Number(e.target.value) })} 
                style={styles.input}
              >
                <option value={0}>No</option>
                <option value={1}>Yes</option>
              </select>
            </div>

              <div style={{ display: "flex", gap: "10px" }}>
                <button
                  type="submit"
                  style={styles.button}
                >
                  {editId ? "Update Departmnet" : "Create Departmnet"}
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
          </div>
        )}

        {/* TABLE */}
        {(permissions.read) && (
          <div style={styles.tableCard}>
            {/* Search bar */}
            <div style={styles.tableToolbar}>
              <input
                type="text"
                placeholder="Search by nmae,code,phone,email...."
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
              <>
                <table style={styles.table}>
                  <thead>
                    <tr>
                      <th style={styles.tableheader}>No.</th>
                      <th style={{ ...styles.tableheader, ...styles.sortableHeader }} onClick={() => handleSort("name_en")}>
                        <span style={styles.headerContent}>Name{getSortIcon("name_en")}</span>
                      </th>
                      <th style={{ ...styles.tableheader, ...styles.sortableHeader }} onClick={() => handleSort("code")}>
                        <span style={styles.headerContent}>Code{getSortIcon("code")}</span>
                      </th>
                      <th style={{ ...styles.tableheader, ...styles.sortableHeader }} onClick={() => handleSort("extension_phone")}>
                        <span style={styles.headerContent}>Phone{getSortIcon("extension_phone")}</span>
                      </th>
                      <th style={{ ...styles.tableheader, ...styles.sortableHeader }} onClick={() => handleSort("email")}>
                        <span style={styles.headerContent}>Email{getSortIcon("email")}</span>
                      </th>

                      <th style={{ ...styles.tableheader, ...styles.sortableHeader }} onClick={() => handleSort("is_public_contact")}>
                        <span style={styles.headerContent}>Is Public Contact{getSortIcon("is_public_contact")}</span>
                      </th>
                      <th style={styles.tableheader}>Action</th>
                    </tr>
                  </thead>

                  <tbody>
                    {paginatedData.map((item: DepartmentType, index: number) => (
                      <tr key={item.id}>
                        <td style={styles.tableCell}>{from + index}</td>

                        <td style={styles.tableCell}>{item.name_en}</td>
                        <td style={styles.tableCell}>{item.code}</td>
                        <td style={styles.tableCell}>{item.extension_phone}</td>
                        <td style={styles.tableCell}>{item.email}</td>
                        <td style={styles.tableCell}>{item.is_public_contact ? "Yes" : "No"}</td>

                        <td style={styles.tableCell}>
                          <div style={styles.actionWrapper}>
                          {permissions.update && (
                            <button
                              onClick={() => handleEdit(item)}
                              style={styles.editBtn}
                            >
                              Edit
                            </button>
                          )}
                          {permissions.delete && (
                            <button
                              style={styles.deleteBtn}
                              onClick={() => handleDelete(item.id)}
                            >
                              Delete
                            </button>
                          )}
                          </div>
                        </td>
                      </tr>
                    ))}
                  </tbody>
                </table>

                {totalPages > 1 && (
                  <div style={styles.pagination}>
                    <button
                      style={styles.pageButton}
                      disabled={currentPage === 1}
                      onClick={() => setCurrentPage((prev) => prev - 1)}
                    >
                      Prev
                    </button>

                    <span style={styles.pageInfo}>
                      Page {currentPage} of {totalPages}
                    </span>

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
  pageButton:  { padding: "4px 8px", border: "none", borderRadius: "4px", cursor: "pointer", background: "#2563eb", color: "#fff", fontWeight: "600", fontSize: "12px" },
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

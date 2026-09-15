import { useState } from "react";
import LeftMenu from "../components/LeftMenu";
import type { PermissionType } from "../interfaces/PermissionType";
import { useGetAllMenusQuery } from "../hooks/useMenu";
import Swal from "sweetalert2";

import {
  useGetPermissionsQuery,
  useCreatePermissionMutation,
  useUpdatePermissionMutation,
  useDeletePermissionMutation,
} from "../hooks/usePermission";

export default function Permission() {
  const [form, setForm] = useState({
    name: "",
    menu_id: "",
    slug: "",
  });

  const [errors, setErrors] = useState({
    name: "",
    menu_id: "",
    slug: "",
  });

  const [editId, setEditId] = useState<number | null>(null);
  const [currentPage, setCurrentPage] = useState(1);

  const { data, isLoading } = useGetPermissionsQuery(currentPage);
  const { data: menus = [] } = useGetAllMenusQuery();

  const createMutation = useCreatePermissionMutation();
  const updateMutation = useUpdatePermissionMutation();
  const deleteMutation = useDeletePermissionMutation();

  const permissions = data?.data || [];
  const totalPages = data?.last_page || 1;
  const from = data?.from || 1;

  const validate = () => {
    let valid = true;

    const error = {
      name: "",
      slug: "",
      menu_id: "",
    };

    if (!form.name.trim()) {
      error.name = "Permission name is required";
      valid = false;
    }

    if (!form.slug.trim()) {
      error.slug = " Slug is required";
      valid = false;
    }

    if (!form.menu_id.trim()) {
      error.menu_id = " Menu is required";
      valid = false;
    }

    const isDuplicate = permissions.some(
      (item: PermissionType) =>
        item.name.toLowerCase() === form.name.toLowerCase() &&
        item.id !== editId
    );

    const isDuplicateSlug = permissions.some(
      (item: PermissionType) =>
        item.slug.toLowerCase() === form.slug.toLowerCase() &&
        item.id !== editId
    );

    if (isDuplicate) {
      error.name = "Permission name already exists";
      valid = false;
    }

    if (isDuplicateSlug) {
      error.slug = "Permission slug already exists";
      valid = false;
    }

    setErrors(error);
    return valid;
  };

  // SUBMIT 
  const handleSubmit = (e: React.FormEvent<HTMLFormElement>) => {
    e.preventDefault();

    if (!validate()) return;

    if (editId) {
      updateMutation.mutate(
        { id: editId, data: form },
        {
          onSuccess: () => {
            Swal.fire({
              icon: "success",
              title: "Updated!",
              text: "Permission updated successfully.",
              timer: 2000,
              showConfirmButton: false,
            });

            setEditId(null);
            setForm({
              name: "",
              slug: "",
              menu_id: "",
            });
          },
          onError: (error: any) => {
            Swal.fire({
              icon: "error",
              title: "Update Failed",
              text:
                error?.response?.data?.message ||
                "Something went wrong.",
            });
          },
        }
      );
    } else {
      createMutation.mutate(form, {
        onSuccess: () => {
          Swal.fire({
            icon: "success",
            title: "Created!",
            text: "Permission created successfully.",
            timer: 2000,
            showConfirmButton: false,
          });

          setForm({
            name: "",
            slug: "",
            menu_id: "",
          });
        },
        onError: (error: any) => {
          Swal.fire({
            icon: "error",
            title: "Create Failed",
            text:
              error?.response?.data?.message ||
              "Something went wrong.",
          });
        },
      });
    }
  };

  //EDIT
  const handleEdit = (item: PermissionType) => {
    setEditId(item.id);
    setForm({
      name: item.name,
      slug: item.slug,
      menu_id: item.menu_id ? String(item.menu_id) : "",
    });
  };
  const resetForm = () => {
    setEditId(null);

    setForm({
      name: "",
      slug: "",
      menu_id: "",
    });
    window.scrollTo({ top: 0, behavior: "smooth" });
  };

  const handleDelete = async (id: number) => {
    const result = await Swal.fire({
      title: "Are you sure?",
      text: "This permission will be deleted.",
      icon: "warning",
      showCancelButton: true,
      confirmButtonColor: "#d33",
      cancelButtonColor: "#6b7280",
      confirmButtonText: "Yes, delete it!",
    });

    if (result.isConfirmed) {
      deleteMutation.mutate(id, {
        onSuccess: () => {
          Swal.fire({
            icon: "success",
            title: "Deleted!",
            text: "Permission deleted successfully.",
            timer: 2000,
            showConfirmButton: false,
          });
        },
        onError: (error: any) => {
          const message =
            error?.response?.data?.message ||
            "Delete failed.";

          Swal.fire({
            icon: "error",
            title: "Delete Failed",
            text: message,
          });
        },
      });
    }
  };

  return (
    <div style={styles.wrapper}>
      <LeftMenu />

      <div style={styles.page}>
        <h1 style={styles.title}>Permission Management</h1>

        {/* FORM */}
        <div style={styles.card}>
          <form onSubmit={handleSubmit} style={styles.form}>

            {/* NAME */}
            <div style={styles.formGroup}>
              <label style={styles.label}>
                Permission Name <span style={{ color: "red" }}>*</span>
              </label>

              <input
                value={form.name}
                onChange={(e) =>
                  setForm({ ...form, name: e.target.value })
                }
                style={styles.input}
              />

              {errors.name && (
                <span style={styles.error}>{errors.name}</span>
              )}
            </div>

            <div style={styles.formGroup}>
              <label style={styles.label}>Menu <span style={{ color: "red" }}>*</span></label>

              <select
                value={form.menu_id}
                onChange={(e) =>
                  setForm({ ...form, menu_id: e.target.value })
                }
                style={styles.input}
              >
                <option value="">Select Menu</option>

                {menus.map((menu: any) => (
                  <option key={menu.id} value={menu.id}>
                    {menu.name_en}
                  </option>
                ))}
              </select>
              {errors.menu_id && (
                <span style={styles.error}>
                  {errors.menu_id}
                </span>
              )}
            </div>

            {/* SLUG */}
            <div style={styles.formGroup}>
              <label style={styles.label}>
                Slug <span style={{ color: "red" }}>*</span>
              </label>

              <input
                value={form.slug}
                onChange={(e) =>
                  setForm({ ...form, slug: e.target.value })
                }
                style={styles.input}
              />

              {errors.slug && (
                <span style={styles.error}>{errors.slug}</span>
              )}
            </div>

            {/* BUTTON */}
            <div style={{ display: "flex", gap: "10px" }}>
              <button
                type="submit"
                style={styles.button}
              >
                {editId ? "Update Permission" : "Create Permission"}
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

        {/* TABLE */}
        <div style={styles.tableCard}>
          {isLoading ? (
            <p>Loading...</p>
          ) : (
            <>
              <table style={styles.table}>
                <thead>
                  <tr>
                    <th style={styles.tableheader}>No</th>
                    <th style={styles.tableheader}>Name</th>
                    <th style={styles.tableheader}>Menu</th>
                    <th style={styles.tableheader}>Slug</th>
                    <th style={styles.tableheader}>Action</th>
                  </tr>
                </thead>

                <tbody>
                  {permissions.map(
                    (item: PermissionType, index: number) => (
                      <tr key={item.id}>
                        <td style={styles.tableCell}>{from + index}</td>
                        <td style={styles.tableCell}>{item.name}</td>
                        <td style={styles.tableCell}>{menus.find((menu: any) => menu.id === item.menu_id)?.name_en || "-"}</td>
                        <td style={styles.tableCell}>{item.slug}</td>

                        <td style={styles.tableCell}>
                          <button
                            style={styles.editBtn}
                            onClick={() => handleEdit(item)}
                          >
                            Edit
                          </button>

                          <button
                            style={styles.deleteBtn}
                            onClick={() => handleDelete(item.id)}
                          >
                            Delete
                          </button>
                        </td>
                      </tr>
                    )
                  )}
                </tbody>
              </table>

              {/* PAGINATION */}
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
      </div>
    </div>
  );
}

const styles: any = {
  wrapper: { display: "flex", minHeight: "100vh", background: "#f1f5f9" },
  page: { flex: 1, padding: "30px" },
  title: { marginBottom: "20px" },

  card: {
    background: "white",
    padding: "20px",
    borderRadius: "12px",
    maxWidth: "500px",
    boxShadow: "0 2px 10px rgba(0,0,0,0.1)",
  },

  form: {
    display: "flex",
    flexDirection: "column",
    gap: "12px",
  },

  input: {
    padding: "12px",
    borderRadius: "8px",
    border: "1px solid #ccc",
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


  tableCard: {
    marginTop: "30px",
    background: "white",
    padding: "20px",
    borderRadius: "12px",
  },

  table: {
    width: "100%",
    borderCollapse: "collapse",
  },

  tableheader: {
    padding: "12px",
    textAlign: "left",
    backgroundColor: "#f8fafc",
    fontWeight: "600",
  },

  tableCell: {
    padding: "12px",
    textAlign: "left",
  },

  editBtn: {
    background: "orange",
    color: "#fff",
    border: "none",
    padding: "6px 10px",
    marginRight: "5px",
    cursor: "pointer",
  },

  deleteBtn: {
    background: "red",
    color: "#fff",
    border: "none",
    padding: "6px 10px",
    cursor: "pointer",
  },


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

  pagination: {
    display: "flex",
    justifyContent: "center",
    gap: "10px",
    marginTop: "20px",
  },

  pageButton: {
    padding: "8px 16px",
    background: "#2563eb",
    color: "#fff",
    border: "none",
    borderRadius: "6px",
  },

  pageInfo: {
    fontWeight: "600",
  },

  error: {
    color: "red",
    fontSize: "12px",
  },
};
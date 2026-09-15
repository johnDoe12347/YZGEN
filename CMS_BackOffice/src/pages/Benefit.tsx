import { useMemo, useState,useRef } from "react";
import LeftMenu from "../components/LeftMenu";
import type { BenefitType } from "../interfaces/BenefitType";
import Swal from "sweetalert2";
import ImageInput from "../components/ImageInput";
import { useGetRBACMenuQuery } from "../hooks/useRbacMenu";
import { FaSort, FaSortUp, FaSortDown } from "react-icons/fa";
import { usePagination } from "../hooks/usePagination";

import {
  useGetBenefitsQuery,
  useCreateBenefitMutation,
  useUpdateBenefitMutation,
  useDeleteBenefitMutation,
  useRemoveFileMutation
} from "../hooks/useBenefit";

type SortField = "title" | "description";
type SortDirection = "asc" | "desc" | null;

interface SortState {
  field: SortField | null;
  direction: SortDirection;
}

export default function Benefit() {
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

    return allItems.find((i: any) => i.path === '/benefit')?.permissions
      || { create: false, read: false, update: false, delete: false };
  }, [rbacData, rbacLoading]);

  const [form, setForm] = useState({
    title: {
      en: "",
      my: "",
      ch: "",
    },
    description: {
      en: "",
      my: "",
      ch: "",
    },
    icon_path_url: null as File | null,
  });

  const [editId, setEditId] = useState<number | null>(null);
  const [searchQuery, setSearchQuery] = useState("");
  const [sort, setSort] = useState<SortState>({ field: null, direction: null });
  const [currentPage, setCurrentPage] = useState(1);
  const PAGE_SIZE = 10;

  // Fetch all benefits (matching the client-side filtering approach)
  const { data, isLoading } = useGetBenefitsQuery();

  const { mutateAsync: createBenefit } = useCreateBenefitMutation();
  const { mutateAsync: updateBenefit } = useUpdateBenefitMutation();
  const { mutateAsync: deleteBenefit } = useDeleteBenefitMutation();
  const removeFileMutation = useRemoveFileMutation();
  
  const benefits = Array.isArray(data) ? data : (data?.data || []);

  const processedBenefits = useMemo(() => {
    let list = [...benefits];

    const q = searchQuery.trim().toLowerCase();
    if (q) {
      list = list.filter((item: any) => {
        const titleEn = (item.title_en ?? "").toLowerCase();
        const descEn = (item.description_en ?? "").toLowerCase();
        return titleEn.includes(q) || descEn.includes(q);
      });
    }

    if (sort.field && sort.direction) {
      list.sort((a: any, b: any) => {
        let aVal = "";
        let bVal = "";

        switch (sort.field) {
          case "title":
            aVal = a.title_en ?? "";
            bVal = b.title_en ?? "";
            break;
          case "description":
            aVal = a.description_en ?? "";
            bVal = b.description_en ?? "";
            break;
        }

        return sort.direction === "asc"
          ? aVal.localeCompare(bVal)
          : bVal.localeCompare(aVal);
      });
    }

    return list;
  }, [benefits, searchQuery, sort]);

  const { paginatedItems: paginatedData, totalPages, from } = usePagination(
    processedBenefits,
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

  const [imagePreview, setImagePreview] = useState<string | null>(null);

  const [errors, setErrors] = useState({
    title: {
      en: "",
      my: "",
      ch: "",
    },
    description: {
      en: "",
      my: "",
      ch: "",
    },
    icon_path_url: ""
  });

  const resetForm = () => {
    setEditId(null);
    setForm({
      title: {
        en: "",
        my: "",
        ch: "",
      },
      description: {
        en: "",
        my: "",
        ch: "",
      },
      icon_path_url: null,
    });
    setImagePreview(null);
    clearErrors();
  };

  const clearErrors = () => {
    setErrors({
      title: {
        en: "",
        my: "",
        ch: "",
      },
      description: {
        en: "",
        my: "",
        ch: "",
      },
      icon_path_url: "",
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
      const newErrors = JSON.parse(JSON.stringify(errors));

      Object.keys(rawErrors).forEach((key) => {
        const errorVal = rawErrors[key];
        const message = Array.isArray(errorVal) ? errorVal[0] : errorVal;

        if (key.includes(".")) {
          const [parent, child] = key.split(".");
          if (newErrors[parent] && typeof newErrors[parent] === "object") {
            newErrors[parent][child] = message;
          }
        } else {
          newErrors[key] = message;
        }
      });

      setErrors(newErrors);
    } else {
      const fallbackMessage =
        typeof rawErrors === "string"
          ? rawErrors
          : "An unexpected error occurred. Please try again.";

      Swal.fire({
        icon: "error",
        title: "Error",
        text: fallbackMessage,
        confirmButtonColor: "#2563eb",
      });
    }
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    clearErrors();
    const formData = new FormData();
    formData.append("title[en]", form.title.en);
    if (form.title.my) formData.append("title[my]", form.title.my);
    if (form.title.ch) formData.append("title[ch]", form.title.ch);

    formData.append("description[en]", form.description.en);
    if (form.description.my) formData.append("description[my]", form.description.my);
    if (form.description.ch) formData.append("description[ch]", form.description.ch);

    if (form.icon_path_url instanceof File) {
      formData.append("icon_path_url", form.icon_path_url);
    }

    try {
      if (editId) {
        formData.append("_method", "PUT");
        await updateBenefit({ id: editId, formData });
      } else {
        await createBenefit(formData);
      }

      resetForm();
      Swal.fire("Success", "Benefit saved successfully!", "success");
    } catch (err: any) {
      handleServerError(err);
    }
  };
   const pageContainerRef = useRef<HTMLDivElement>(null);
  const handleEdit = (item: any) => {
    setEditId(item.id);

    setForm({
      title: {
        en: item.title_en ?? "",
        my: item.title_my ?? "",
        ch: item.title_ch ?? "",
      },
      description: {
        en: item.description_en ?? "",
        my: item.description_my ?? "",
        ch: item.description_ch ?? "",
      },
      icon_path_url: null,
    });

    setImagePreview(item.icon_path_url ? getImageUrl(item.icon_path_url as string) : null);

    if (pageContainerRef.current) {
      pageContainerRef.current.scrollTo({ top: 0, behavior: "smooth" });
    }
  };

  const handleDeleteClick = (item: BenefitType) => {
    Swal.fire({
      title: "Are you sure?",
      text: `Do you really want to delete "${item.title?.en || "this Benefit"}"?`,
      icon: "warning",
      showCancelButton: true,
      confirmButtonColor: "#ef4444",
      confirmButtonText: "Yes, delete it!",
      cancelButtonText: "Cancel"
    }).then((result) => {
      if (result.isConfirmed) {
        deleteBenefit(item.id);
      }
    });
  };

  const getImageUrl = (path: any) => {
    if (!path || typeof path !== "string") return "";
    if (path.startsWith("http")) return path;
    return `${import.meta.env.VITE_API_URL}/storage/${path}`;
  };

  const handleRemoveImage = (
    field: keyof typeof form,
    column: string
  ) => {
    if (!editId) {
      setForm((prev) => ({
        ...prev,
        [field]: null,
      }));
      setImagePreview(null);
      return;
    }

    Swal.fire({
      title: "Remove Image?",
      text: "This image will be removed permanently.",
      icon: "warning",
      showCancelButton: true,
      confirmButtonColor: "#ef4444",
      cancelButtonColor: "#6b7280",
      confirmButtonText: "Yes, remove it",
    }).then((result) => {
      if (!result.isConfirmed) return;

      removeFileMutation.mutate(
        {
          id: editId,
          module: "benefits",
          column,
        },
        {
          onSuccess: () => {
            setForm((prev) => ({
              ...prev,
              [field]: null,
            }));
            setImagePreview(null);
            Swal.fire({
              title: "Removed!",
              text: "Image removed successfully.",
              icon: "success",
              confirmButtonColor: "#2563eb",
            });
          },
          onError: () => {
            Swal.fire({
              title: "Error!",
              text: "Failed to remove image.",
              icon: "error",
              confirmButtonColor: "#2563eb",
            });
          },
        }
      );
    });
  };

  return (
    <div style={styles.wrapper}>
      <LeftMenu />

      <div ref={pageContainerRef} style={styles.page}>
        <h1 style={styles.title}>
          {editId ? "Update Benefit Management" : "Benefit Management"}
        </h1>

        {(permissions.create || editId) && (
          <div style={styles.card}>
            <form onSubmit={handleSubmit} style={styles.form}>
              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>
                    Benefit Title (EN) <span style={{ color: "red" }}>*</span>
                  </label>
                  <input
                    value={form.title.en}
                    onChange={(e) =>
                      setForm({
                        ...form,
                        title: { ...form.title, en: e.target.value },
                      })
                    }
                    style={styles.input}
                  />
                  {errors.title?.en && <span style={styles.error}>{errors.title.en}</span>}
                </div>

                <div style={styles.formGroup}>
                  <label style={styles.label}>Benefit Title (MY)</label>
                  <input
                    value={form.title.my}
                    onChange={(e) =>
                      setForm({
                        ...form,
                        title: { ...form.title, my: e.target.value },
                      })
                    }
                    style={styles.input}
                  />
                  {errors.title?.my && <span style={styles.error}>{errors.title.my}</span>}
                </div>
              </div>

              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>Benefit Title (CH)</label>
                  <input
                    value={form.title.ch}
                    onChange={(e) =>
                      setForm({
                        ...form,
                        title: { ...form.title, ch: e.target.value },
                      })
                    }
                    style={styles.input}
                  />
                  {errors.title?.ch && <span style={styles.error}>{errors.title.ch}</span>}
                </div>

                <div style={styles.formGroup}>
                  <label style={styles.label}>Benefit Description (EN) <span style={{ color: "red" }}>*</span></label>
                  <input
                    value={form.description.en}
                    onChange={(e) =>
                      setForm({
                        ...form,
                        description: { ...form.description, en: e.target.value },
                      })
                    }
                    style={styles.input}
                  />
                  {errors.description?.en && <span style={styles.error}>{errors.description.en}</span>}
                </div>
              </div>

              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>Benefit Description (MY)</label>
                  <input
                    value={form.description.my}
                    onChange={(e) =>
                      setForm({
                        ...form,
                        description: { ...form.description, my: e.target.value },
                      })
                    }
                    style={styles.input}
                  />
                  {errors.description?.my && <span style={styles.error}>{errors.description.my}</span>}
                </div>

                <div style={styles.formGroup}>
                  <label style={styles.label}>Benefit Description (CH)</label>
                  <input
                    value={form.description.ch}
                    onChange={(e) =>
                      setForm({
                        ...form,
                        description: { ...form.description, ch: e.target.value },
                      })
                    }
                    style={styles.input}
                  />
                  {errors.description?.ch && <span style={styles.error}>{errors.description.ch}</span>}
                </div>
              </div>

              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>
                    Icon Image  <span style={{ color: "red" }}>*</span>
                  </label>
                  <ImageInput
                    label="(jpg,jpeg,png,webp,svg)[Max:5MB]"
                    file={
                      form.icon_path_url instanceof File
                        ? form.icon_path_url
                        : null
                    }
                    preview={imagePreview || ""}
                    onChange={(file) => {
                      setForm({
                        ...form,
                        icon_path_url: file,
                      });
                      setImagePreview(
                        file ? URL.createObjectURL(file) : null
                      );
                    }}
                    onRemove={() =>
                      handleRemoveImage(
                        "icon_path_url",
                        "icon_path_url"
                      )
                    }
                  />
                  {errors.icon_path_url && <span style={styles.error}>{errors.icon_path_url}</span>}
                </div>
              </div>

              <div style={{ display: "flex", gap: "12px", marginTop: "10px" }}>
                <button type="submit" style={styles.button}>
                  {editId ? "Update Benefit" : "Create Benefit"}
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
                  placeholder="Search title and description"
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
                      <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("title")}>
                        <span style={styles.headerContent}>Title{getSortIcon("title")}</span>
                      </th>
                      <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("description")}>
                        <span style={styles.headerContent}>Description{getSortIcon("description")}</span>
                      </th>
                      <th style={styles.tableHeader}>Actions</th>
                    </tr>
                  </thead>
                  <tbody>
                    {paginatedData.map((item: any, index: number) => (
                      <tr key={item.id}>
                        <td style={styles.tableCell}>{from + index}</td>
                        <td style={styles.tableCell}>{item.title_en || "-"}</td>
                        <td style={styles.tableCell}>{item.description_en || "-"}</td>
                        <td style={styles.tableCell}>
                          {permissions.update && (
                            <button style={styles.editBtn} onClick={() => handleEdit(item)}>Edit</button>
                          )}
                          {permissions.delete && (
                            <button style={styles.deleteBtn} onClick={() => handleDeleteClick(item)}>Delete</button>
                          )}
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
                  disabled={currentPage === 1}
                  onClick={() => setCurrentPage((prev) => Math.max(prev - 1, 1))}
                  style={{ ...styles.pageButton, opacity: currentPage === 1 ? 0.5 : 1 }}
                >
                  Prev
                </button>
                <span style={styles.pageInfo}>
                  Page {currentPage} of {totalPages}
                </span>
                <button
                  disabled={currentPage === totalPages}
                  onClick={() => setCurrentPage((prev) => Math.min(prev + 1, totalPages))}
                  style={{ ...styles.pageButton, opacity: currentPage === totalPages ? 0.5 : 1 }}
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

  editBtn: {
    background: "orange",
    color: "#fff",
    border: "none",
    padding: "4px 8px",
    marginRight: "5px",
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
  pageButton: { padding: "6px 14px", border: "none", borderRadius: "6px", cursor: "pointer", background: "#2563eb", color: "#fff", fontWeight: "600", fontSize: "12px" },
  pageInfo: { fontWeight: "600", color: "#475569", fontSize: "13px" },


  contentTextarea: {
    width: "90%",
    padding: "10px",
    border: "1px solid #ccc",
    borderRadius: "6px",
    minHeight: "60px",
  },

  detailBtn: {
    background: "#2563eb",
    color: "#fff",
    border: "none",
    padding: "6px 12px",
    marginRight: "5px",
    cursor: "pointer",
    borderRadius: "4px",
  },
  previewBtn: {
    background: "#51555c",
    color: "#fff",
    border: "none",
    padding: "6px 12px",
    marginRight: "5px",
    cursor: "pointer",
    borderRadius: "4px",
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

}



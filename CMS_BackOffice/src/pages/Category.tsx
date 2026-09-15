import { useMemo, useState,useRef} from "react";
import LeftMenu from "../components/LeftMenu";
import type { CategoryType } from "../interfaces/CategoryType";
import CKEditorComponent from "../components/CKEditorComponent";
import Swal from "sweetalert2";
import { useGetRBACMenuQuery } from "../hooks/useRbacMenu";
import { FaSort, FaSortUp, FaSortDown } from "react-icons/fa";
import { usePagination } from "../hooks/usePagination";
import {
  useGetCategoriesQuery,
  useCreateCategoryMutation,
  useUpdateCategoryMutation,
  useDeleteCategoryMutation,
} from "../hooks/useCategory";

type SortField = "name_en" | "parent_name" | "show_more_label" | "slug" | "status" | "sort_order";
type SortDirection = "asc" | "desc" | null;

interface SortState {
  field: SortField | null;
  direction: SortDirection;
}


export default function Category() {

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

    return allItems.find((i: any) => i.path === '/category')?.permissions
      || { create: false, read: false, update: false, delete: false };
  }, [rbacData, rbacLoading]);

  const [editId, setEditId] = useState<number | null>(null);
  const [searchQuery, setSearchQuery] = useState("");
  const [sort, setSort] = useState<SortState>({ field: null, direction: null });
  const [currentPage, setCurrentPage] = useState(1);
  const { data, isLoading } = useGetCategoriesQuery(currentPage);
  const categories = Array.isArray(data) ? data : data?.data || [];
  const PAGE_SIZE = 10;

  const processedCategories = useMemo(() => {
    let list = [...categories];

    const q = searchQuery.trim().toLowerCase();

    if (q) {
      list = list.filter((p) => {
        const parentName =
          categories.find((cat: CategoryType) => cat.id === p.parent_id)
            ?.name_en ?? "";

        return (
          (p.name_en ?? "").toLowerCase().includes(q) ||
          parentName.toLowerCase().includes(q) ||
          String(p.sort_order ?? "").includes(q)
        );
      });
    }

    if (sort.field && sort.direction) {
      list.sort((a, b) => {
        let aVal: any = "";
        let bVal: any = "";

        switch (sort.field) {
          case "name_en":
            aVal = a.name_en ?? "";
            bVal = b.name_en ?? "";
            break;

          case "status":
            aVal = a.status ?? "";
            bVal = b.status ?? "";
            break;

          case "parent_name":
            aVal = categories.find((cat: CategoryType) => cat.id === a.parent_id)?.name_en ?? "";
            bVal = categories.find((cat: CategoryType) => cat.id === b.parent_id)?.name_en ?? "";
            break;

          case "sort_order":
            aVal = Number(a.sort_order ?? 0);
            bVal = Number(b.sort_order ?? 0);
            break;

          case "show_more_label":
            aVal = a.show_more_label ?? "";
            bVal = b.show_more_label ?? "";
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
  }, [categories, searchQuery, sort]);

  const { paginatedItems: paginatedData, totalPages, from } = usePagination(
      processedCategories,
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

  const [form, setForm] = useState({
    parent_id: "",
    name_en: "",
    name_my: "",
    name_ch: "",
    slug: "",
    sort_order: "",
    short_description: {
      en: "",
      my: "",
      ch: "",
    },
    show_more_label: "",
  });
  const [errors, setErrors] = useState({
    name_en: "",
    slug: "",
    sort_order: "",
    short_description: {
      en: "",
      my: "",
      ch: "",
    },
  });
  const createMutation = useCreateCategoryMutation();
  const updateMutation = useUpdateCategoryMutation();
  const deleteMutation = useDeleteCategoryMutation();
  const validate = () => {
    let valid = true;

    const error = {
      name_en: "",
      slug: "",
      sort_order: "",
      short_description: {
        en: "",
        my: "",
        ch: "",
      },
    };

    if (!form.name_en.trim()) {
      error.name_en = "Category Name is required";
      valid = false;
    }

    if (!form.slug.trim()) {
      error.slug = "Slug is required";
      valid = false;
    }

    if (!form.sort_order.trim()) {
      error.sort_order = "Sort Order is required";
      valid = false;
    }

    if (!form.short_description.en.trim()) {
      error.short_description.en = "Short Description (EN) is required";
      valid = false;
    }

    const duplicateSortOrder = categories.some(
      (item: CategoryType) => Number(item.sort_order) === Number(form.sort_order) && item.id !== editId
    );
    const duplicateSlug = categories.some(
      (item: CategoryType) => item.slug.toLowerCase() === form.slug.toLowerCase() && item.id !== editId
    );

    if (duplicateSortOrder) { error.sort_order = "Sort Order already exists"; valid = false; }
    if (duplicateSlug) { error.slug = "Slug already exists"; valid = false; }

    setErrors(error);

    return valid;
  };

  const resetForm = () => {
    setEditId(null);

    setForm({
      parent_id: "",
      name_en: "",
      name_my: "",
      name_ch: "",
      slug: "",
      sort_order: "",
      short_description: {
        en: "",
        my: "",
        ch: "",
      },
      show_more_label: "",
    });

    setErrors({
      name_en: "",
      slug: "",
      sort_order: "",
      short_description: {
        en: "",
        my: "",
        ch: "",
      },
    });
  };

  const handleSubmit = (e: React.FormEvent<HTMLFormElement>) => {
    e.preventDefault();
    if (!validate()) return;

    const payload = {
      parent_id: form.parent_id || null,
      name_en: form.name_en,
      name_my: form.name_my,
      name_ch: form.name_ch,
      slug: form.slug,
      sort_order: Number(form.sort_order || 0),
      short_description: {
        en: form.short_description.en,
        my: form.short_description.my,
        ch: form.short_description.ch,
      },
      show_more_label: form.show_more_label,
    };

    if (editId) {
      updateMutation.mutate(
        { id: editId, data: payload },
        {
          onSuccess: () => {
            resetForm();
            Swal.fire({
              icon: "success",
              title: "Updated",
              text: "Category updated successfully",
            })
            // .then((result => {
            //   if (result.isConfirmed) { window.location.reload(); }
            // }));
          },
        }
      );
    } else {
      createMutation.mutate(payload, {
        onSuccess: () => {
          resetForm();
          Swal.fire({
            icon: "success",
            title: "Created",
            text: "Category created successfully",
          })
          // .then((result => {
          //   if (result.isConfirmed) { window.location.reload(); }
          // }));
        },
      });
    }
  };

   const pageContainerRef = useRef<HTMLDivElement>(null);

  const handleEdit = (item: CategoryType) => {
    setEditId(item.id);

    setForm({
      parent_id: item.parent_id?.toString() || "",
      name_en: item.name_en || "",
      name_my: item.name_my || "",
      name_ch: item.name_ch || "",
      slug: item.slug || "",
      sort_order: item.sort_order?.toString() || "",
      short_description: item.short_description ?? {
        en: "",
        my: "",
        ch: "",
      },
      show_more_label: item.show_more_label || "",
    });
     if (pageContainerRef.current) {
    pageContainerRef.current.scrollTo({ top: 0, behavior: "smooth" });
  }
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
              text: "The catagory has been deleted.",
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
      <LeftMenu />

      <div ref={pageContainerRef} style={styles.page}>
        <h1 style={styles.title}>{editId ? "Update Category" : "Categories Management"}</h1>

        {(permissions.create || editId) && (
          <div style={styles.card}>
            <form onSubmit={handleSubmit} style={styles.form}>
              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>
                    Category Name (English)
                    <span style={{ color: "red" }}> *</span>
                  </label>
                  <CKEditorComponent
                    key={`name-en-${editId}`}
                    value={form.name_en}
                    onChange={(value) =>
                      setForm((prev) => ({
                        ...prev,
                        name_en: value,
                      }))
                    }
                  />
                  {errors.name_en && (
                    <span style={styles.error}>
                      {errors.name_en}
                    </span>
                  )}
                </div>
                <div style={styles.formGroup}>
                  <label style={styles.label}>Category Name (Myanmar)</label>
                  <CKEditorComponent
                    key={`name-my-${editId}`}
                    value={form.name_my}
                    onChange={(value) =>
                      setForm((prev) => ({
                        ...prev,
                        name_my: value,
                      }))
                    }
                  />
                </div>

              </div>

              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>Category Name (Chinese)</label>
                  <CKEditorComponent
                    key={`name-ch-${editId}`}
                    value={form.name_ch}
                    onChange={(value) =>
                      setForm((prev) => ({
                        ...prev,
                        name_ch: value,
                      }))
                    }
                  />
                </div>

                <div style={styles.formGroup}>
                  <label style={styles.label}>Short Description (EN) <span style={{ color: "red" }}>*</span></label>
                  <CKEditorComponent
                    key={`short-en-${editId}`}
                    value={form.short_description.en}
                    onChange={(value) =>
                      setForm((prev) => ({ ...prev, short_description: { ...prev.short_description, en: value } }))
                    }
                  />
                  {errors.short_description.en && <span style={styles.error}>{errors.short_description.en}</span>}
                </div>
              </div>

              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>Short Description (MY)</label>
                  <CKEditorComponent
                    key={`short-my-${editId}`}
                    value={form.short_description.my}
                    onChange={(value) =>
                      setForm((prev) => ({ ...prev, short_description: { ...prev.short_description, my: value } }))
                    }
                  />
                </div>

                <div style={styles.formGroup}>
                  <label style={styles.label}>Short Description (CH)</label>
                  <CKEditorComponent
                    key={`short-ch-${editId}`}
                    value={form.short_description.ch}
                    onChange={(value) =>
                      setForm((prev) => ({ ...prev, short_description: { ...prev.short_description, ch: value } }))
                    }
                  />
                </div>
              </div>

              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>Slug<span style={{ color: "red" }}> *</span></label>
                  <input
                    value={form.slug}
                    onChange={(e) =>
                      setForm({
                        ...form,
                        slug: e.target.value,
                      })
                    }
                    style={styles.input}
                  />

                  {errors.slug && (
                    <span style={styles.error}>
                      {errors.slug}
                    </span>
                  )}
                </div>

                <div style={styles.formGroup}>
                  <label style={styles.label}>Sort Order <span style={{ color: "red" }}> *</span></label>

                  <input
                    type="number"
                    value={form.sort_order}
                    onChange={(e) =>
                      setForm({
                        ...form,
                        sort_order: e.target.value,
                      })
                    }
                    style={styles.input}
                  />
                  {errors.sort_order && (
                    <span style={styles.error}>
                      {errors.sort_order}
                    </span>
                  )}
                </div>
              </div>

              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>Parent Category</label>
                  <select
                    value={form.parent_id}
                    onChange={(e) =>
                      setForm({
                        ...form,
                        parent_id: e.target.value,
                      })
                    }
                    style={styles.input}>
                    <option value="">NONE</option>
                    {categories.map((cat: CategoryType) => (
                      <option key={cat.id} value={cat.id} dangerouslySetInnerHTML={{ __html: cat.name_en }} />
                    ))}
                  </select>
                </div>

                <div style={styles.formGroup}>
                  <label style={styles.label}>Show More Label URL</label>
                  <input
                    value={form.show_more_label}
                    onChange={(e) =>
                      setForm({
                        ...form,
                        show_more_label: e.target.value,
                      })
                    }
                    style={styles.input}
                  />
                </div>
              </div>

              <div style={{ display: "flex", gap: "10px" }}>
                <button type="submit" style={styles.button}>
                  {editId
                    ? "Update Category"
                    : "Create Category"}
                </button>

                <button
                  type="button"
                  onClick={resetForm}
                  style={{
                    ...styles.button,
                    background: "#6b7280",
                  }}
                >
                  Cancel
                </button>
              </div>
            </form>
          </div>
        )}

        {(permissions.read) && (
          <div style={styles.tableCard}>
            {/* Search bar */}
            <div style={styles.tableToolbar}>
              <input
                type="text"
                placeholder="Search by category name and sort order"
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
                      <th style={styles.tableHeader}>No.</th>
                      <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("parent_name")}>
                        <span style={styles.headerContent}>Parent Category {getSortIcon("parent_name")}</span>
                      </th>
                      <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("name_en")}>
                        <span style={styles.headerContent}>Category Name{getSortIcon("name_en")}</span>
                      </th>
                      {/* <th style={{ ...styles.tableheader, ...styles.sortableHeader }} onClick={() => handleSort("slug")}>
                        <span style={styles.headerContent}>Slug{getSortIcon("slug")}</span>
                      </th> */}
                      <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("show_more_label")}>
                        <span style={styles.headerContent}>Show More Label {getSortIcon("show_more_label")}</span>
                      </th>
                      <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("sort_order")}>
                        <span style={styles.headerContent}>Sort Order {getSortIcon("sort_order")}</span>
                      </th>
                      <th style={styles.tableHeader}>Action</th>
                    </tr>
                  </thead>

                  <tbody>
                    {paginatedData.map((item: CategoryType, index: number) => {
                      const parentCategory = categories.find(
                        (cat: CategoryType) => cat.id === item.parent_id
                      );

                      return (
                        <tr key={item.id}>
                          <td style={styles.tableCell}>{from + index}</td>

                          <td style={styles.tableCell} dangerouslySetInnerHTML={{ __html: parentCategory ? parentCategory.name_en : "-" }} />

                          <td style={styles.tableCell} dangerouslySetInnerHTML={{ __html: item.name_en }} />
                          {/* <td style={styles.tableCell}>{item.slug}</td> */}
                          <td style={styles.tableCell}>{item.show_more_label}</td>
                          <td style={styles.tableCell}>{item.sort_order}</td>

                          <td style={styles.tableCell}>
                            <div style={styles.actionContainer}>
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
                      );
                    })}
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
  wrapper: { display: "flex", height: "100vh", overflow: "hidden", background: "#f1f5f9", fontFamily: "sans-serif" },
  page: { flex: 1, padding: "20px", height: "100vh", overflowY: "auto", boxSizing: "border-box" },
  title: { marginBottom: "15px", fontSize: "22px", fontWeight: "bold", color: "#1e293b" },
  card: { background: "#fff", padding: "15px", borderRadius: "12px", boxShadow: "0 2px 10px rgba(0,0,0,0.05)", marginBottom: "20px" },
  form: { display: "flex", flexDirection: "column", gap: "10px" },
  label: { fontWeight: "600", fontSize: "12px" },
  input: { padding: "8px 10px", border: "1px solid #cbd5e1", borderRadius: "6px", fontSize: "12px" },
  error: { color: "red", fontSize: "12px", marginTop: "2px" },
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

  tableCell: { padding: "8px 12px", textAlign: "left", fontSize: "12px", verticalAlign: "middle" },

  // Added container to space buttons cleanly and prevent wrapping
  actionContainer: {
    display: "flex",
    alignItems: "center",
    gap: "6px",
    whiteSpace: "nowrap",
  },

  editBtn: {
    background: "orange",
    color: "#fff",
    border: "none",
    padding: "4px 8px",
    borderRadius: "4px",
    cursor: "pointer",
    fontSize: "11px",
  },

  deleteBtn: {
    background: "red",
    color: "#fff",
    border: "none",
    padding: "4px 8px",
    borderRadius: "4px",
    cursor: "pointer",
    fontSize: "11px",
  },

  row: {
    display: "flex",
    gap: "16px",
    width: "100%",
    boxSizing: "border-box",
  },
  formGroup: {
    flex: 1,
    minWidth: 0, 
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
    resize: "vertical", 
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
};
import { useMemo, useRef, useState } from "react";
import Select, { components } from "react-select";
import Swal from "sweetalert2";
import LeftMenu from "../components/LeftMenu";
import { useGetAllCategoriesQuery } from "../hooks/useCategory";
import { useGetAllMenusQuery } from "../hooks/useMenu";
import { useGetAllMenuItemsQuery } from "../hooks/useMenuItem";
import { useGetRBACMenuQuery } from "../hooks/useRbacMenu";
import { FaSort, FaSortUp, FaSortDown } from "react-icons/fa";
import CKEditorComponent from "../components/CKEditorComponent";
import {
  useGetFaqsQuery,
  useCreateFaqMutation,
  useUpdateFaqMutation,
  useDeleteFaqMutation
} from "../hooks/useFaq";
import { usePagination } from "../hooks/usePagination";
import { marked } from "marked";
type SortField = "question" | "answer" | "menu_name" | "menu_item_name" | "category_name" | "reference_url";
type SortDirection = "asc" | "desc" | null;

interface SortState {
  field: SortField | null;
  direction: SortDirection;
}

export default function FaqPage() {
  const DropdownIndicator = (props: any) => {
    return (
      <components.DropdownIndicator {...props}>
        <span style={{ fontSize: "10px", color: "#6b7280" }}>▼</span>
      </components.DropdownIndicator>
    );
  };
  const user = JSON.parse(localStorage.getItem("user") || "{}");
  const { data: rbacData, isLoading: rbacLoading } = useGetRBACMenuQuery(user?.id);
  const [searchQuery, setSearchQuery] = useState("");
  const [sort, setSort] = useState<SortState>({ field: null, direction: null });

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

    return allItems.find((i: any) => i.path === '/faq')?.permissions
      || { create: false, read: false, update: false, delete: false };
  }, [rbacData, rbacLoading]);

  const [currentPage, setCurrentPage] = useState(1);
  const { data, isLoading } = useGetFaqsQuery(currentPage);
  const PAGE_SIZE = 10;
  const createMutation = useCreateFaqMutation();
  const updateMutation = useUpdateFaqMutation();
  const deleteMutation = useDeleteFaqMutation();

  const [editId, setEditId] = useState<number | null>(null);
  const [form, setForm] = useState({
    question: { en: "", my: "", ch: "" },
    answer: { en: "", my: "", ch: "" },
    category_id: "",
    menu_id: "",
    menu_item_id: "",
    reference_url: ""
  });

  const [errors, setErrors] = useState<any>({});

  const { data: categoriesResponse } = useGetAllCategoriesQuery();
  const { data: menus = [] } = useGetAllMenusQuery();
  const { data: menuItems = [] } = useGetAllMenuItemsQuery();
  const [detailData, setDetailData] = useState<any | null>(null);

  const categories = Array.isArray(categoriesResponse?.data) ? categoriesResponse.data : [];
  const faqs = data ?? [];

  const processedFaqs = useMemo(() => {
    let list = [...faqs];

    const q = searchQuery.trim().toLowerCase();
    if (q) {
      list = list.filter((p) => {
        return [
          p.menu?.name_en,
          p.menu?.title_en,
          p.menu?.name,
          p.menu_item?.title_en,
          p.menu_item?.name_en,
          p.category?.name_en,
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
          case "question":
            aVal = a.question?.en ?? "";
            bVal = b.question?.en ?? "";
            break;

          case "answer":
            aVal = a.answer_en ?? "";
            bVal = b.answer_en ?? "";
            break;

          case "reference_url":
            aVal = a.reference_url ?? "";
            bVal = b.reference_url ?? "";
            break;

          case "menu_name":
            aVal = a.menu?.name_en ?? "";
            bVal = b.menu?.name_en ?? "";
            break;

          case "menu_item_name":
            aVal = a.menu_item?.title_en ?? "";
            bVal = b.menu_item?.title_en ?? "";
            break;

          case "category_name":
            aVal = a.category?.name_en ?? "";
            bVal = b.category?.name_en ?? "";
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
  }, [faqs, searchQuery, sort, menus, menuItems, categories]);

  const { paginatedItems: paginatedData, totalPages, from } = usePagination(
    processedFaqs,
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

  const pageContainerRef = useRef<HTMLDivElement>(null);

  const resetForm = () => {
    setEditId(null);
    setForm({
      question: { en: "", my: "", ch: "" },
      answer: { en: "", my: "", ch: "" },
      category_id: "",
      menu_id: "",
      menu_item_id: "",
      reference_url: ""
    });
    setErrors({});
  };

  const handleEdit = (faq: any) => {
    setEditId(faq.id);
    setForm({

      question: faq.question ?? {
        en: "",
        my: "",
        ch: "",
      },
      answer: faq.answer ?? {
        en: "",
        my: "",
        ch: "",
      },
      category_id: faq.category?.id ? faq.category.id.toString() : "",
      menu_id: faq.menu?.id ? faq.menu.id.toString() : "",
      menu_item_id: faq.menu_item?.id ? faq.menu_item.id.toString() : "",
      reference_url: faq.reference_url || ""
    });
    if (pageContainerRef.current) {
      pageContainerRef.current.scrollTo({ top: 0, behavior: "smooth" });
    }
  };

  const clearErrors = () => setErrors({});

  const handleServerError = (err: any) => {
    const rawErrors = err?.response?.data?.message || err?.response?.data?.errors;

    if (rawErrors && typeof rawErrors === "object") {
      const formattedErrors: Record<string, string> = {};

      Object.keys(rawErrors).forEach((key) => {
        const errorVal = rawErrors[key];
        formattedErrors[key] = Array.isArray(errorVal) ? errorVal[0] : String(errorVal);
      });

      setErrors(formattedErrors);
    }
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    clearErrors();

    // Client-side validation
    const clientErrors: Record<string, string> = {};
    if (!form.question.en) clientErrors["question.en"] = "English question is required.";
    if (!form.answer.en) clientErrors["answer.en"] = "English answer is required.";

    if (Object.keys(clientErrors).length > 0) {
      setErrors(clientErrors);
      window.scrollTo({ top: 0, behavior: "smooth" });
      return;
    }

    try {
      if (editId) {
        await updateMutation.mutateAsync({ id: editId, data: form });
      } else {
        await createMutation.mutateAsync(form);
      }
      resetForm();
    } catch (err: any) {
      handleServerError(err);
    }
  };

  const handleDelete = (id: number) => {
    Swal.fire({
      title: "Are you sure?",
      text: "You won't be able to revert this!",
      icon: "warning",
      showCancelButton: true,
      confirmButtonColor: "#ef4444",
      confirmButtonText: "Yes, delete it!"
    }).then((result) => {
      if (result.isConfirmed) {
        deleteMutation.mutate(id, {
          onSuccess: () => Swal.fire("Deleted!", "FAQ has been removed.", "success"),
          onError: () => Swal.fire("Error", "Failed to delete FAQ.", "error")
        });
      }
    });
  };

  return (
    <div style={styles.wrapper}>
      <LeftMenu />
      <div ref={pageContainerRef} style={styles.page}>
        <h1 style={styles.title}>{editId ? "Update FAQ" : "FAQ Management"}</h1>
        {(permissions.create || editId) && (
          <div style={styles.card}>
            <form onSubmit={handleSubmit} style={styles.form}>
              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>Menu</label>
                  <Select
                    options={menus.map((m: any) => ({ value: m.id, label: m.name_en }))}
                    value={menus.find((m: any) => String(m.id) === String(form.menu_id)) ? { value: form.menu_id, label: menus.find((m: any) => String(m.id) === String(form.menu_id))?.name_en } : null}
                    onChange={(selected: any) => setForm({ ...form, menu_id: selected ? String(selected.value) : "" })}
                    placeholder="Select Menu"
                    isSearchable={true}
                    formatOptionLabel={(data: any) => (
                      <span dangerouslySetInnerHTML={{ __html: data.label }} />
                    )}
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
                <div style={styles.formGroup}>
                  <label style={styles.label}>Menu Item</label>
                  <select
                    value={form.menu_item_id}
                    onChange={(e) => setForm({ ...form, menu_item_id: e.target.value })}
                    style={styles.input}
                  >
                    <option value="">Select Menu Item</option>
                    {menuItems
                      .filter((mi: any) => !form.menu_id || String(mi.menu_id) === String(form.menu_id))
                      .map((mi: any) => (
                        <option key={mi.id} value={mi.id}>{mi.name_en || mi.title_en || mi.name}</option>
                      ))}
                  </select>
                </div>
              </div>
              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>Reference URL</label>
                  <input style={styles.input} value={form.reference_url} onChange={(e) => setForm({ ...form, reference_url: e.target.value })} />
                  {errors.reference_url && <span style={styles.error}>{errors.reference_url}</span>}
                </div>
                <div style={styles.formGroup}>
                  <label style={styles.label}>Category</label>
                  <Select
                    options={categories.map((c: any) => ({ value: c.id, label: c.name_en }))}
                    value={categories.find((c: any) => String(c.id) === String(form.category_id)) ? { value: form.category_id, label: categories.find((c: any) => String(c.id) === String(form.category_id))?.name_en } : null}
                    onChange={(selected: any) => setForm({ ...form, category_id: selected ? String(selected.value) : "" })}
                    placeholder="search category"
                    isSearchable={true}
                    formatOptionLabel={(data: any) => (
                      <span dangerouslySetInnerHTML={{ __html: data.label }} />
                    )}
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
                  {errors.category_id && <span style={styles.error}>{errors.category_id}</span>}
                </div>

              </div>
              <div style={styles.row}>
                {/* Faq Title (EN) */}
                <div style={styles.formGroup}>
                  <label style={styles.label}>
                    Faq Question (EN) <span style={{ color: "red" }}>*</span>
                  </label>
                  <CKEditorComponent
                    value={form.question.en ?? ""}
                    onChange={(value: string) =>
                      setForm((prev) => ({
                        ...prev,
                        question: {
                          ...prev.question,
                          en: value,
                        },
                      }))
                    }
                  />
                  {errors["question.en"] && (<span style={styles.error}>{errors["question.en"]}</span>)}
                </div>

                {/* Faq Title (MY) */}
                <div style={styles.formGroup}>
                  <label style={styles.label}>Faq Question (MY)</label>
                  <CKEditorComponent
                    value={form.question.ch ?? ""}
                    onChange={(value: string) =>
                      setForm((prev) => ({
                        ...prev,
                        question: {
                          ...prev.question,
                          ch: value,
                        },
                      }))
                    }
                  />

                  {errors.question?.my && <span style={styles.error}>{errors.question.my}</span>}
                </div>
              </div>


              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>Faq Question (CH)</label>
                  <CKEditorComponent
                    value={form.question.ch ?? ""}
                    onChange={(value: string) =>
                      setForm((prev) => ({
                        ...prev,
                        question: {
                          ...prev.question,
                          ch: value,
                        },
                      }))
                    }
                  />
                  {errors.question?.ch && <span style={styles.error}>{errors.question.ch}</span>}
                </div>
                <div style={styles.formGroup}>
                  <label style={styles.label}>
                    Faq Answer (EN) <span style={{ color: "red" }}>*</span>
                  </label>

                  <CKEditorComponent
                    value={form.answer.en ?? ""}
                    onChange={(value: string) =>
                      setForm((prev) => ({
                        ...prev,
                        answer: {
                          ...prev.answer,
                          en: value,
                        },
                      }))
                    }
                  />

                  {errors["answer.en"] && (
                    <span style={styles.error}>{errors["answer.en"]}</span>
                  )}
                </div>
              </div>

              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>Faq Answer (MY)</label>
                  <CKEditorComponent
                    value={form.answer.my ?? ""}
                    onChange={(value: string) =>
                      setForm((prev) => ({
                        ...prev,
                        answer: {
                          ...prev.answer,
                          my: value,
                        },
                      }))
                    }
                  />
                  {errors.answer?.my && <span style={styles.error}>{errors.answer.my}</span>}
                </div>
                <div style={styles.formGroup}>
                  <label style={styles.label}>Faq Answer (CH)</label>
                  <CKEditorComponent
                    value={form.answer.ch ?? ""}
                    onChange={(value: string) =>
                      setForm((prev) => ({
                        ...prev,
                        answer: {
                          ...prev.answer,
                          ch: value,
                        },
                      }))
                    }
                  />
                  {errors.answer?.ch && <span style={styles.error}>{errors.answer.ch}</span>}
                </div>
              </div>

              <div style={{ display: "flex", gap: "12px" }}>
                <button type="submit" style={styles.button}>{editId ? "Update FAQ" : "Create FAQ"}</button>
                <button type="button" onClick={resetForm} style={{ ...styles.button, background: "#6b7280" }}>Cancel</button>
              </div>
            </form>
          </div>
        )}
        {detailData && (
          <div style={styles.overlay}>
            <div style={{ ...styles.modal, width: "900px", maxHeight: "90vh" }}>
              <h2>FAQ Details</h2>

              <hr style={{ margin: "15px 0" }} />

              <div style={styles.detailContent}>
                <div style={styles.detailGrid}>

                  <div>
                    <strong>Menu</strong>
                    <p>{detailData.menu?.name_en || "-"}</p>
                  </div>

                  <div>
                    <strong>Menu Item</strong>
                    <p>{detailData.menu_item?.title_en || "-"}</p>
                  </div>

                  <div>
                    <strong>Category</strong>
                    <div
                      dangerouslySetInnerHTML={{
                        __html: detailData.category?.name_en || "-",
                      }}
                    />
                  </div>

                  <div>
                    <strong>Reference URL</strong>
                    <p>{detailData.reference_url || "-"}</p>
                  </div>

                </div>

                <hr />

                <h3>Question (English)</h3>
                <div
                  className="detail-rich-content"
                  dangerouslySetInnerHTML={{
                    __html: marked.parse(detailData.question?.en || "") as string,
                  }}
                />

                <hr />

                <h3>Question (Myanmar)</h3>
                <div
                  className="detail-rich-content"
                  dangerouslySetInnerHTML={{
                    __html: marked.parse(detailData.question?.my || "") as string,
                  }}
                />

                <hr />

                <h3>Question (Chinese)</h3>
                <div
                  className="detail-rich-content"
                  dangerouslySetInnerHTML={{
                    __html: marked.parse(detailData.question?.ch || "") as string,
                  }}
                />

                <hr />

                <h3>Answer (English)</h3>
                <div
                  className="detail-rich-content"
                  dangerouslySetInnerHTML={{
                    __html: marked.parse(detailData.answer?.en || "") as string,
                  }}
                />

                <hr />

                <h3>Answer (Myanmar)</h3>
                <div
                  className="detail-rich-content"
                  dangerouslySetInnerHTML={{
                    __html: marked.parse(detailData.answer?.my || "") as string,
                  }}
                />

                <hr />

                <h3>Answer (Chinese)</h3>
                <div
                  className="detail-rich-content"
                  dangerouslySetInnerHTML={{
                    __html: marked.parse(detailData.answer?.ch || "") as string,
                  }}
                />

              </div>

              <div style={{ marginTop: "20px", textAlign: "right" }}>
                <button
                  style={styles.cancelBtn}
                  onClick={() => setDetailData(null)}
                >
                  Close
                </button>
              </div>
            </div>
          </div>
        )}
        {(permissions.read) && (
          <>
            <div style={styles.tableCard}>
              {/* Search bar */}
              <div style={styles.tableToolbar}>
                <input
                  type="text"
                  placeholder="Search by menu, menu item, category..."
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
              {isLoading ? <p style={{ padding: "20px" }}>Loading...</p> : (
                <table style={styles.table}>
                  <thead>
                    <tr>
                      <th style={styles.tableHeader}>No.</th>
                      <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("question")}>
                        <span style={styles.headerContent}>Question {getSortIcon("question")}</span>
                      </th>
                      {/* <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("answer")}>
                        <span style={styles.headerContent}>Answer EN {getSortIcon("answer")}</span>
                      </th> */}
                      <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("reference_url")}>
                        <span style={styles.headerContent}>Reference URL {getSortIcon("reference_url")}</span>
                      </th>
                      <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("category_name")}>
                        <span style={styles.headerContent}>Category {getSortIcon("category_name")}</span>
                      </th>
                      <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("menu_name")}>
                        <span style={styles.headerContent}>Menu {getSortIcon("menu_name")}</span>
                      </th>
                      <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("menu_item_name")}>
                        <span style={styles.headerContent}>Menu Item {getSortIcon("menu_item_name")}</span>
                      </th>
                      <th style={styles.tableHeader}>Actions</th>
                    </tr>
                  </thead>
                  <tbody>
                    {paginatedData.map((faq: any, index: number) => (
                      <tr key={faq.id}>
                        <td style={styles.tableCell}>{from + index}</td>
                        <td style={styles.tableCell} dangerouslySetInnerHTML={{ __html: faq.question?.en || "-" }} />
                        {/* <td style={styles.tableCell}>{faq.answer.en}</td> */}
                        <td style={styles.tableCell}>{faq.reference_url || "-"}</td>
                        <td style={styles.tableCell} dangerouslySetInnerHTML={{ __html: faq.category?.name_en || "-" }} />
                        <td style={styles.tableCell}>{faq.menu?.name_en || "-"}</td>
                        <td style={styles.tableCell}>{faq.menu_item?.title_en || "-"}</td>

                        <td style={styles.tableCell}>
                          <div style={styles.actionWrapper}>
                            <button
                              style={styles.detailBtn}
                              onClick={() => setDetailData(faq)}
                            >
                              Detail
                            </button>
                            {permissions.update && (
                              <button style={styles.editBtn} onClick={() => handleEdit(faq)}>Edit</button>
                            )}
                            {permissions.delete && (
                              <button style={styles.deleteBtn} onClick={() => handleDelete(faq.id)}>Delete</button>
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
                <button disabled={currentPage === 1} onClick={() => setCurrentPage(prev => prev - 1)} style={styles.pageBtn}>Prev</button>
                <span style={styles.pageInfo}>Page {currentPage} of {totalPages} </span>
                <button disabled={currentPage === totalPages} onClick={() => setCurrentPage(prev => prev + 1)} style={styles.pageBtn}>Next</button>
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
  pageBtn: { padding: "4px 8px", border: "none", borderRadius: "4px", cursor: "pointer", background: "#2563eb", color: "#fff", fontWeight: "600", fontSize: "12px" },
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

  editBtn: { background: "orange", color: "#fff", border: "none", borderRadius: "4px", padding: "4px 8px", marginRight: "5px", cursor: "pointer" },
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

  cancelBtn: {
    padding: "8px 16px",
    backgroundColor: "#2563eb",
    color: "#fff",
    border: "none",
    borderRadius: "6px",
    cursor: "pointer",
    fontWeight: "600",
  }

}
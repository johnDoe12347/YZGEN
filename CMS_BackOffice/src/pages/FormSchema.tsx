import { useMemo, useState,useRef } from "react";
import Select, { components } from "react-select";
import LeftMenu from "../components/LeftMenu";
import type { FormSchemaType } from "../interfaces/FormSchemaType";
import { useGetAllCategoriesQuery } from "../hooks/useCategory";
import { useGetAllPagesQuery } from "../hooks/usePage";
import Swal from "sweetalert2";
import { useGetRBACMenuQuery } from "../hooks/useRbacMenu";
import { FaSort, FaSortUp, FaSortDown } from "react-icons/fa";
import { usePagination } from "../hooks/usePagination";
import {
  useCreateFormSchemaMutation,
  useDeleteFormSchemaMutation,
  useGetFormSchemasQuery,
  useUpdateFormSchemaMutation,
} from "../hooks/useFormSchema";

type SortField = "product_type" | "form_title" | "page_name" | "category_name" | "version" | "is_required_login";
type SortDirection = "asc" | "desc" | null;

interface SortState {
  field: SortField | null;
  direction: SortDirection;
}

const emptyForm = {
  product_type: "",
  version: "",
  is_required_login: false,
  form_title: {
    en: "",
    my: "",
    ch: "",
  },
  form_description: {
    en: "",
    my: "",
    ch: "",
  },
  success_msg: {
    en: "",
    my: "",
    ch: "",
  },
  category_id: "",
  page_id: "",
};

export default function FormSchema() {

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

    return allItems.find((i: any) => i.path === '/formschema')?.permissions
      || { create: false, read: false, update: false, delete: false };
  }, [rbacData, rbacLoading]);

  const [form, setForm] = useState(emptyForm);
  const [errors, setErrors] = useState<Record<string, string>>({});
  const [editId, setEditId] = useState<number | null>(null);
  const [searchQuery, setSearchQuery] = useState("");
  const [sort, setSort] = useState<SortState>({ field: null, direction: null });
  const [currentPage, setCurrentPage] = useState(1);

  const { data, isLoading } = useGetFormSchemasQuery(currentPage);
  const categoryRes = useGetAllCategoriesQuery();
  const { data: pages = [] } = useGetAllPagesQuery();


  const categories = Array.isArray(categoryRes.data)
    ? categoryRes.data
    : categoryRes.data?.data ?? [];

  const createMutation = useCreateFormSchemaMutation();
  const updateMutation = useUpdateFormSchemaMutation();
  const deleteMutation = useDeleteFormSchemaMutation();

  const schemas: FormSchemaType[] = Array.isArray(data) ? data : data?.data || [];
  const PAGE_SIZE = 10;

  const processedSchemas = useMemo(() => {
    let list = [...schemas];

    const q = searchQuery.trim().toLowerCase();

    if (q) {
      list = list.filter((p) => {
        const pageName =
          pages.find((x: any) => Number(x.id) === Number(p.page_id))?.title_en ?? "";

        const categoryName =
          categories.find((x: any) => Number(x.id) === Number(p.category_id))
            ?.name_en ?? "";

        return (
          (p.product_type ?? "").toLowerCase().includes(q) ||
          (p.form_title?.en ?? "").toLowerCase().includes(q) ||
          (p.version ?? "").toLowerCase().includes(q) ||
          pageName.toLowerCase().includes(q) ||
          categoryName.toLowerCase().includes(q) ||
          (p.is_required_login ? "yes" : "no").includes(q)
        );
      });
    }

    if (sort.field && sort.direction) {
      list.sort((a, b) => {
        let aVal: any = "";
        let bVal: any = "";

        switch (sort.field) {
          case "product_type":
            aVal = a.product_type ?? "";
            bVal = b.product_type ?? "";
            break;

          case "form_title":
            aVal = a.form_title?.en ?? "";
            bVal = b.form_title?.en ?? "";
            break;

          case "version":
            aVal = a.version ?? "";
            bVal = b.version ?? "";
            break;

          case "is_required_login":
            aVal = a.is_required_login ? 1 : 0;
            bVal = b.is_required_login ? 1 : 0;
            break;

          case "page_name":
            aVal =
              pages.find((p: any) => Number(p.id) === Number(a.page_id))?.title_en ?? "";
            bVal =
              pages.find((p: any) => Number(p.id) === Number(b.page_id))?.title_en ?? "";
            break;

          case "category_name":
            aVal =
              categories.find((c: any) => Number(c.id) === Number(a.category_id))
                ?.name_en ?? "";
            bVal =
              categories.find((c: any) => Number(c.id) === Number(b.category_id))
                ?.name_en ?? "";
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
  }, [schemas, searchQuery, sort, categories, pages]);

  const { paginatedItems: paginatedData, totalPages, from } = usePagination(
    processedSchemas,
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


  const updateField = (key: keyof typeof form, value: any) => {
    setForm((prev) => ({ ...prev, [key]: value }));
  };

  const validate = () => {
    const error: Record<string, string> = {};
    let valid = true;

    if (!form.product_type.trim()) {
      error.product_type = "Product type is required";
      valid = false;
    }

    if (!form.version.trim()) {
      error.version = "Version is required";
      valid = false;
    }

    if (!form.form_title.en.trim()) {
      error.form_title = "Form title is required";
      valid = false;
    }

    if (!form.success_msg.en.trim()) {
      error.success_msg = "SuccessMessage is required";
      valid = false;
    }

    if (!form.category_id) {
      error.category_id = "Category is required";
      valid = false;
    }

    if (!form.page_id) {
      error.page_id = "Page is required";
      valid = false;
    }

    setErrors(error);

    return valid;
  };

  const resetForm = () => {
    setForm(emptyForm);
    setEditId(null);
    setErrors({});
  };

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();

    if (!validate()) return;

    const payload = {
      ...form,
      is_required_login: form.is_required_login ? 1 : 0,
      category_id: Number(form.category_id),
      page_id: Number(form.page_id),
    };

    if (editId) {
      updateMutation.mutate(
        { id: editId, data: payload },
        {
          onSuccess: () => {
            Swal.fire({
              icon: "success",
              title: "Updated!",
              text: "Form Schema updated successfully.",
              timer: 2000,
              showConfirmButton: false,
            });

            resetForm();
          },
          onError: (error: any) => {
            Swal.fire({
              icon: "error",
              title: "Update Failed",
              text: error?.message || "Something went wrong.",
            });
          },
        }
      );
    } else {
      createMutation.mutate(payload, {
        onSuccess: () => {
          Swal.fire({
            icon: "success",
            title: "Created!",
            text: "Form Schema created successfully.",
            timer: 2000,
            showConfirmButton: false,
          });

          resetForm();
        },
        onError: (error: any) => {
          Swal.fire({
            icon: "error",
            title: "Create Failed",
            text: error?.message || "Something went wrong.",
          });
        },
      });
    }
  };
  const pageContainerRef = useRef<HTMLDivElement>(null);
  const handleEdit = (item: FormSchemaType) => {
    setEditId(item.id);

    setForm({
      product_type: item.product_type ?? "",
      version: item.version ?? "",
      is_required_login: item.is_required_login ?? false,
      form_title: item.form_title ?? {
        en: "",
        my: "",
        ch: "",
      },
      form_description: item.form_description ?? {
        en: "",
        my: "",
        ch: "",
      },
      success_msg: item.success_msg ?? {
        en: "",
        my: "",
        ch: "",
      },
      category_id: item.category_id?.toString() ?? "",
      page_id: item.page_id?.toString() ?? "",
    });
     if (pageContainerRef.current) {
    pageContainerRef.current.scrollTo({ top: 0, behavior: "smooth" });
  }

  };

  const handleDelete = async (id: number) => {
    const result = await Swal.fire({
      title: "Are you sure?",
      text: "This record will be permanently deleted.",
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
            text: "Form Schema deleted successfully.",
            timer: 2000,
            showConfirmButton: false,
          });
        },
        onError: (error: any) => {
          Swal.fire({
            icon: "error",
            title: "Delete Failed",
            text: error?.message || "Something went wrong.",
          });
        },
      });
    }
  };

  return (
    <div style={styles.wrapper}>
      <LeftMenu />

      <div ref={pageContainerRef} style={styles.page}>
        <h1 style={styles.title}>{editId ? "Update Form Schema" : "Form Schema Management"}</h1>

        {/* FORM CARD */}
        {(permissions.create || editId) && (
          <div style={styles.card}>
            <form onSubmit={handleSubmit} style={styles.form}>

              {/* Product Type */}
              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>Product Type<span style={{ color: "red" }}>*</span></label>
                  <input
                    style={styles.input}
                    value={form.product_type}
                    onChange={(e) =>
                      updateField("product_type", e.target.value)
                    }
                  />
                  {errors.product_type && (
                    <span style={styles.error}>{errors.product_type}</span>
                  )}
                </div>

                {/* Version */}
                <div style={styles.formGroup}>
                  <label style={styles.label}>Version<span style={{ color: "red" }}>*</span></label>
                  <input
                    style={styles.input}
                    value={form.version}
                    onChange={(e) =>
                      updateField("version", e.target.value)
                    }
                  />

                  {errors.version && (
                    <span style={styles.error}>{errors.version}</span>
                  )}
                </div>
              </div>

              <div style={styles.row}>
                <div style={styles.formGroup}>
                  {/* Category & Page */}
                  <label style={styles.label}>Category<span style={{ color: "red" }}> *</span></label>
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
                  {errors.category_id && (
                    <span style={styles.error}>{errors.category_id}</span>
                  )}
                </div>

                <div style={styles.formGroup}>
                  <label style={styles.label}>Page<span style={{ color: "red" }}>*</span></label>
                  <Select
                        options={pages.map((c: any) => ({ value: c.id, label: c.title_en }))}
                        value={pages.find((c: any) => String(c.id) === String(form.page_id)) ? { value: form.page_id, label: pages.find((c: any) => String(c.id) === String(form.page_id))?.title_en } : null}
                        onChange={(selected: any) => setForm({ ...form, page_id: selected ? String(selected.value) : "" })}
                        placeholder="search page"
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
                  {errors.page_id && (
                    <span style={styles.error}>{errors.page_id}</span>
                  )}
                </div>
              </div>

              {/* Login */}
              <label style={styles.checkboxLabel}>
              <input
                type="checkbox"
                checked={form.is_required_login}
                onChange={(e) =>
                  updateField("is_required_login", e.target.checked)
                }
              />
              <span style={{ ...styles.label, marginLeft: "8px" }}>Require Login</span>
            </label>

              {/* Form Title */}
              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>Form Title(EN)<span style={{ color: "red" }}>*</span></label>
                  <input
                    style={styles.input}
                    value={form.form_title.en}
                    onChange={(e) =>
                      setForm({
                        ...form,
                        form_title: {
                          ...form.form_title,
                          en: e.target.value,
                        },
                      })
                    }
                  />
                  {errors.form_title && (
                    <span style={styles.error}>{errors.form_title}</span>
                  )}
                </div>

                <div style={styles.formGroup}>
                  <label style={styles.label}>Form Title(MY)<span style={{ color: "red" }}>*</span></label>
                  <input
                    style={styles.input}
                    value={form.form_title.my}
                    onChange={(e) =>
                      setForm({
                        ...form,
                        form_title: {
                          ...form.form_title,
                          my: e.target.value,
                        },
                      })
                    }
                  />
                  {errors.form_title && (
                    <span style={styles.error}>{errors.form_title}</span>
                  )}
                </div>
              </div>

              <div style={styles.row}>
                <div style={styles.formGroup}>

                  <label style={styles.label}>Form Title(CH)<span style={{ color: "red" }}>*</span></label>
                  <input
                    style={styles.input}
                    value={form.form_title.ch}
                    onChange={(e) =>
                      setForm({
                        ...form,
                        form_title: {
                          ...form.form_title,
                          ch: e.target.value,
                        },
                      })
                    }
                  />
                  {errors.form_title && (
                    <span style={styles.error}>{errors.form_title}</span>
                  )}
                </div>


                {/* Success Message */}
                <div style={styles.formGroup}>
                  <label style={styles.label}>Success Message(EN)<span style={{ color: "red" }}>*</span></label>
                  <input
                    style={styles.input}
                    value={form.success_msg.en}
                    onChange={(e) =>
                      setForm({
                        ...form,
                        success_msg: {
                          ...form.success_msg,
                          en: e.target.value,
                        },
                      })
                    }
                  />
                  {errors.success_msg && (
                    <span style={styles.error}>{errors.success_msg}</span>
                  )}
                </div>
              </div>

              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>Success Message(MY)<span style={{ color: "red" }}>*</span></label>
                  <input
                    style={styles.input}
                    value={form.success_msg.my}
                    onChange={(e) =>
                      setForm({
                        ...form,
                        success_msg: {
                          ...form.success_msg,
                          my: e.target.value,
                        },
                      })
                    }
                  />
                  {errors.success_msg && (
                    <span style={styles.error}>{errors.success_msg}</span>
                  )}
                </div>

                <div style={styles.formGroup}>
                  <label style={styles.label}>Success Message(CH)<span style={{ color: "red" }}>*</span></label>
                  <input
                    style={styles.input}
                    value={form.success_msg.ch}
                    onChange={(e) =>
                      setForm({
                        ...form,
                        success_msg: {
                          ...form.success_msg,
                          ch: e.target.value,
                        },
                      })
                    }
                  />
                  {errors.success_msg && (
                    <span style={styles.error}>{errors.success_msg}</span>
                  )}
                </div>
              </div>

              {/* Description */}
              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>Form Description(EN)</label>
                  <textarea
                    style={styles.textarea}
                    value={form.form_description.en}
                    onChange={(e) =>
                      setForm({
                        ...form,
                        form_description: {
                          ...form.form_description,
                          en: e.target.value,
                        },
                      })
                    }
                  />
                </div>

                <div style={styles.formGroup}>
                  <label style={styles.label}>Form Description(MY)</label>
                  <textarea
                    style={styles.textarea}
                    value={form.form_description.my}
                    onChange={(e) =>
                      setForm({
                        ...form,
                        form_description: {
                          ...form.form_description,
                          my: e.target.value,
                        },
                      })
                    }
                  />
                </div>
              </div>

              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>Form Description(CH)</label>
                  <textarea
                    style={styles.textarea}
                    value={form.form_description.ch}
                    onChange={(e) =>
                      setForm({
                        ...form,
                        form_description: {
                          ...form.form_description,
                          ch: e.target.value,
                        },
                      })
                    }
                  />
                </div>
              </div>


              {/* Buttons */}
              <div style={{ display: "flex", gap: "10px", marginTop: "10px" }}>
                <button style={styles.button} type="submit" >
                  {editId ? "Update FormSchema" : "Create FormSchema"}
                </button>

                <button
                 style={{ ...styles.button, background: "#6b7280" }}
                  type="button"
                  onClick={resetForm}
                >
                  Cancel
                </button>
              </div>
            </form>
          </div>
        )}

        {/* TABLE CARD */}
        {(permissions.read) && (
          <>
            <div style={styles.tableCard}>
              {/* Search bar */}
              <div style={styles.tableToolbar}>
                <input
                  type="text"
                  placeholder="Search by title,page,category..."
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
                      <th style={styles.tableheader}>No</th>
                      <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("product_type")}>
                        <span style={styles.headerContent}>Product Type {getSortIcon("product_type")}</span>
                      </th>
                      <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("form_title")}>
                        <span style={styles.headerContent}>Form Title {getSortIcon("form_title")}</span>
                      </th>
                      <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("page_name")}>
                        <span style={styles.headerContent}>Page {getSortIcon("page_name")}</span>
                      </th>
                      <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("category_name")}>
                        <span style={styles.headerContent}>Category {getSortIcon("category_name")}</span>
                      </th>
                      <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("version")}>
                        <span style={styles.headerContent}>Version {getSortIcon("version")}</span>
                      </th>
                      <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("is_required_login")}>
                        <span style={styles.headerContent}>Require Login {getSortIcon("is_required_login")}</span>
                      </th>
                      <th style={styles.tableHeader}>Action</th>
                    </tr>
                  </thead>

                  <tbody>
                    {paginatedData.map((item, index) => (
                      <tr key={item.id}>
                        <td style={styles.tableCell}>{from + index}</td>
                        <td style={styles.tableCell}>{item.product_type}</td>
                        <td style={styles.tableCell}>{item.form_title.en}</td>
                        <td style={styles.tableCell} dangerouslySetInnerHTML={{ __html: pages.find((p: any) => String(p.id) === String(item.page_id))?.title_en || "-" }} />
                        <td style={styles.tableCell} dangerouslySetInnerHTML={{ __html: categories.find((c: any) => Number(c.id) === Number(item.category_id))?.name_en || "-", }} />
                        <td style={styles.tableCell}>{item.version}</td>
                        <td style={styles.tableCell}>{item.is_required_login ? "Yes" : "No"}</td>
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
              )}
            </div>

            {/* PAGINATION */}
            <div style={styles.pagination}>
              <button
                style={styles.pageButton}
                disabled={currentPage === 1}
                onClick={() =>
                  setCurrentPage((p) => Math.max(p - 1, 1))
                }
              >
                Prev
              </button>

              <span style={styles.pageInfo}>
                Page {currentPage} / {totalPages}
              </span>

              <button
                style={styles.pageButton}
                disabled={currentPage === totalPages}
                onClick={() => setCurrentPage((p) => p + 1)}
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
  formGroup: { display: "flex", flexDirection: "column", gap: "4px" },
  label: { fontWeight: "600", fontSize: "12px" },
  input: { padding: "8px 10px", border: "1px solid #cbd5e1", borderRadius: "6px", fontSize: "12px" },
  error: { color: "red", fontSize: "12px", marginTop: "2px" },
  button: { padding: "8px 16px", background: "#2563eb", color: "#fff", border: "none", borderRadius: "6px", cursor: "pointer", fontWeight: "600", fontSize: "12px" },
  textarea: {
    padding: "10px",
    border: "1px solid #ccc",
    borderRadius: "6px",
    minHeight: "80px",
  },
  // Table Card container with safe horizontal scrolling if needed on smaller screens
  tableCard: { 
    background: "#fff", 
    padding: "15px", 
    borderRadius: "12px", 
    boxShadow: "0 2px 10px rgba(0,0,0,0.05)",
    overflowX: "auto",
    maxWidth: "100%",
  },
  
  // Adjusted table width to prevent excessive horizontal scrolling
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
  actionWrapper: {
    display: "flex",
    alignItems: "center",
    gap: "6px", // Space between Edit and Delete buttons
  },

  // Update editBtn to remove marginRight since we are using gap
  editBtn: { background: "orange", color: "#fff", border: "none", padding: "2px 6px", borderRadius: "4px", cursor: "pointer", fontSize: "12px" },
  deleteBtn: { background: "red", color: "#fff", border: "none", padding: "2px 6px", borderRadius: "4px", cursor: "pointer", fontSize: "12px" },
  pagination: { display: "flex", justifyContent: "center", alignItems: "center", gap: "10px", marginTop: "15px" },
  pageButton: { padding: "6px 14px", border: "none", borderRadius: "6px", cursor: "pointer", background: "#2563eb", color: "#fff", fontWeight: "600", fontSize: "12px" },
  pageInfo: { fontWeight: "600", color: "#475569", fontSize: "12px" },
  
  tableToolbar: {
    display: "flex",
    alignItems: "center",
    justifyContent: "flex-end",
    gap: "10px",
    marginBottom: "12px",
  },

  searchInput: {
    width: "250px",
    padding: "7px 12px",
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

  row: {
    display: "grid",
    gridTemplateColumns: "1fr 1fr",
    gap: "15px",
  },
};

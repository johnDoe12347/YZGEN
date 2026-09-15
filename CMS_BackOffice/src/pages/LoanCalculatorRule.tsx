import { useMemo, useState,useRef } from "react";
import LeftMenu from "../components/LeftMenu";
import type { LoanCalculatorRuleType } from "../interfaces/LoanCalculatorRuleType";
import Swal from "sweetalert2";
import { useGetRBACMenuQuery } from "../hooks/useRbacMenu";
import { useGetAllCategoriesQuery } from "../hooks/useCategory";
import { useGetAllMenusQuery } from "../hooks/useMenu";
import { useGetAllMenuItemsQuery } from "../hooks/useMenuItem";
import { FaSort, FaSortUp, FaSortDown } from "react-icons/fa";
import { usePagination } from "../hooks/usePagination";
import Select, { components } from "react-select";
import {
  useGetLoanCalculatorRule,
  createLoanCalculatorRule,
  updateLoanCalculatorRule,
  deleteLoanCalculatorRule,
  getLoanCalculatorRuleTypeMutale,
} from "../hooks/useLoanCalculatorRule";

type SortField = "rule_type" | "menu_name" | "menu_item_name" | "category_name" | "is_show_on_home";
type SortDirection = "asc" | "desc" | null;

interface SortState {
  field: SortField | null;
  direction: SortDirection;
}

export default function LoanCalculatorRule() {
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

    return allItems.find((i: any) => i.path === '/loan-calculator-rule')?.permissions
      || { create: false, read: false, update: false, delete: false };
  }, [rbacData, rbacLoading]);

  const [form, setForm] = useState({
    rule_type: "",
    rules: "",
    category_id: "",
    menu_id: "",
    menu_item_id: "",
    is_show_on_home: "0",
  });

  const [editId, setEditId] = useState<number | null>(null);
  const [searchQuery, setSearchQuery] = useState("");
  const [sort, setSort] = useState<SortState>({ field: null, direction: null });
  const [currentPage, setCurrentPage] = useState(1);

  const { data, isLoading } = useGetLoanCalculatorRule(currentPage);

  const { data: categoriesResponse } = useGetAllCategoriesQuery();
  const categories = Array.isArray(categoriesResponse?.data) ? categoriesResponse.data : [];
  const { data: menus = [] } = useGetAllMenusQuery();
  const { data: menuItem = [] } = useGetAllMenuItemsQuery();
  const { data: ruletypes = [] } = getLoanCalculatorRuleTypeMutale();
  const { mutateAsync: createLoanCalulatorRule } = createLoanCalculatorRule();
  const { mutateAsync: updateLoanCalulatorRule } = updateLoanCalculatorRule();
  const { mutateAsync: deleteLoanCalulatorRule } = deleteLoanCalculatorRule();

  const loancalaterule = data ?? [];
  const PAGE_SIZE = 10;

  const processedRules = useMemo(() => {
    let list = [...loancalaterule];
    const q = searchQuery.trim().toLowerCase();
    if (q) {
      list = list.filter(
        (p) =>
          (p.rule_type ?? "").toLowerCase().includes(q)
      );
    }

    if (sort.field && sort.direction) {
      list.sort((a, b) => {
        let aVal: any = "";
        let bVal: any = "";
        switch (sort.field) {
          case "rule_type":
            aVal = a.rule_type ?? "";
            bVal = b.rule_type ?? "";
            break;

          case "is_show_on_home":
            aVal = a.is_show_on_home ?? "";
            bVal = b.is_show_on_home ?? "";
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
  }, [loancalaterule, searchQuery, sort, menus, menuItem, categories]);

  const { paginatedItems: paginatedData, totalPages, from } = usePagination(
    processedRules,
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

  const totalItems = data?.total || 0;

  const [errors, setErrors] = useState<Record<string, string>>({
    rule_type: "",
    rules: "",
    category_id: "",
    menu_id: "",
    menu_item_id: "",
    is_show_on_home: "0",
  });

  //RESET 
  const resetForm = () => {
    setEditId(null);
    setForm({
      rule_type: "",
      rules: "",
      category_id: "",
      menu_id: "",
      menu_item_id: "",
      is_show_on_home: "0",
    });

    clearErrors();
  };

  const clearErrors = () => {
    setErrors({
      rule_type: "",
      rules: "",
      category_id: "",
      menu_id: "",
      menu_item_id: "",
      is_show_on_home: "",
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

    if (!form.rule_type || !form.rules) {
      const newErrors: Record<string, string> = {};

      if (!form.rule_type) newErrors.rule_type = "Rule Type required";
      if (!form.rules) newErrors.rules = "Rules required";

      setErrors(newErrors);
      return;
    }

    let parsedRules: any = null;

    try {
      // convert string to json
      const rawParsed = JSON.parse(form.rules);
      parsedRules = Array.isArray(rawParsed) ? rawParsed : [rawParsed];
    } catch {
      setErrors({ rules: "Rules must be valid JSON" });
      return;
    }

    const payload = {
      rule_type: form.rule_type,
      rules: parsedRules[0],
      category_id: form.category_id ? Number(form.category_id) : null,
      menu_id: form.menu_id ? Number(form.menu_id) : null,
      menu_item_id: form.menu_item_id ? Number(form.menu_item_id) : null,
      is_show_on_home: form.is_show_on_home,
    };

    try {
      if (editId) {
        await updateLoanCalulatorRule({ id: editId, payload });
      } else {
        await createLoanCalulatorRule(payload);
      }

      resetForm();
    } catch (err) {
      handleServerError(err);
    }
  };

   const pageContainerRef = useRef<HTMLDivElement>(null);

  const handleEdit = (item: any) => {
    setEditId(item.id);
    clearErrors();

    setForm({
      rule_type: item.rule_type,
      rules: item.rules ? JSON.stringify(item.rules, null, 2) : "",
      category_id: item.category ? String(item.category.id) : "",
      menu_id: item.menu ? String(item.menu.id) : "",
      menu_item_id: item.menu_item ? String(item.menu_item.id) : "",
      is_show_on_home: item.is_show_on_home ? "1" : "0",
    });

     if (pageContainerRef.current) {
    pageContainerRef.current.scrollTo({ top: 0, behavior: "smooth" });
  }
  };

  const handleDeleteClick = (item: LoanCalculatorRuleType) => {
    Swal.fire({
      title: "Are you sure?",
      text: `Do you really want to delete this Loan Calculator Rule"?`,
      icon: "warning",
      showCancelButton: true,
      confirmButtonColor: "#ef4444",
      confirmButtonText: "Yes, delete it!",
      cancelButtonText: "Cancel"
    }).then((result) => {
      if (result.isConfirmed) {
        deleteLoanCalulatorRule(item.id);
      }
    });
  };

  return (
    <div style={styles.wrapper}>
      <LeftMenu />

      <div ref={pageContainerRef} style={styles.page}>
        <h1 style={styles.title}>
          {editId ? "Update Loan Rule" : "Loan Calculator Rule Management"}
        </h1>

        {/* FORM CARD */}
        {(permissions.create || editId) && (
          <div style={styles.card}>
            <form onSubmit={handleSubmit} style={styles.form}>

              {/* ROW 1: Rule Type & Category */}
              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>Rule Type <span style={{ color: "red" }}>*</span></label>

                  <select
                    value={form.rule_type}
                    onChange={(e) =>
                      setForm({ ...form, rule_type: e.target.value })
                    }
                    style={{
                      ...styles.input,
                      borderColor: errors.rule_type ? "red" : "#ccc",
                    }}
                  >
                    <option value="">Select Rule Type</option>

                    {ruletypes?.map((type: string, index: number) => (
                      <option key={index} value={type}>
                        {type}
                      </option>
                    ))}
                  </select>

                  {errors.rule_type && <span style={styles.error}>{errors.rule_type}</span>}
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

                  {errors.category_id && (
                    <span style={styles.error}>{errors.category_id}</span>
                  )}
                </div>
              </div>

              {/* ROW 2: Menu & Menu Item */}
              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>Menu</label>
                  <Select
                    options={menus.map((m: any) => ({ value: m.id, label: m.name_en }))}
                    value={menus.find((m: any) => String(m.id) === String(form.menu_id)) ? { value: form.menu_id, label: menus.find((m: any) => String(m.id) === String(form.menu_id))?.name_en } : null}
                    onChange={(selected: any) => setForm({ ...form, menu_id: selected ? String(selected.value) : "" })}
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

                  {errors.menu_id && (
                    <span style={styles.error}>{errors.menu_id}</span>
                  )}
                </div>

                <div style={styles.formGroup}>
                  <label style={styles.label}>Menu Item</label>

                  <select
                    value={form.menu_item_id}
                    onChange={(e) =>
                      setForm({ ...form, menu_item_id: e.target.value })
                    }
                    style={{
                      ...styles.input,
                      borderColor: errors.menu_item_id ? "red" : "#ccc",
                    }}
                  >
                    <option value="">Select Menu Item</option>
                    {menuItem
                      .filter(
                        (i: any) =>
                          String(i.menu_id) === String(form.menu_id)
                      )
                      .map((i: any) => (
                        <option key={i.id} value={i.id}>
                          {i.title_en}
                        </option>
                      ))}
                  </select>

                  {errors.menu_item_id && (
                    <span style={styles.error}>{errors.menu_item_id}</span>
                  )}
                </div>
              </div>

              <div style={styles.formGroup}>
                <label style={styles.label}>Show On Home</label>
                <select
                  value={form.is_show_on_home}
                  onChange={(e) => setForm({ ...form, is_show_on_home: e.target.value })}
                  style={styles.input}
                >
                  <option value="0">No</option>
                  <option value="1">Yes</option>
                </select>
              </div>

              <div style={styles.formGroup}>
                <label style={styles.label}>Rules <span style={{ color: "red" }}>*</span></label>

                <textarea
                  value={form.rules}
                  onChange={(e) =>
                    setForm({ ...form, rules: e.target.value })
                  }
                  style={{
                    ...styles.input,
                    height: "120px",
                    fontFamily: "monospace",
                    borderColor: errors.rules ? "red" : "#ccc",
                  }}

                  placeholder={`{
  "InterestRate": 3,
  "Period": 3
}`}

                />

                {errors.rules && (
                  <span style={styles.error}>{errors.rules}</span>
                )}
              </div>

              {/* BUTTONS */}
              <div style={{ display: "flex", gap: "12px", marginTop: "10px" }}>
                <button type="submit" style={styles.button}>
                  {editId ? "Update Rule" : "Create Rule"}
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

        {/* TABLE */}
        {(permissions.read) && (
          <>
            <div style={styles.tableCard}>
              {/* Search bar */}
              <div style={styles.tableToolbar}>
                <input
                  type="text"
                  placeholder="Search by rule type..."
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
                      <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("rule_type")}>
                        <span style={styles.headerContent}>Rule Type {getSortIcon("rule_type")}</span>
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
                      <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("is_show_on_home")}>
                        <span style={styles.headerContent}>Show On Home {getSortIcon("is_show_on_home")}</span>
                      </th>
                      <th style={styles.tableHeader}>Action</th>
                    </tr>
                  </thead>

                  <tbody>
                    {paginatedData.map(
                      (item: LoanCalculatorRuleType, index: number) => {
                        const categoryName = item.category?.name_en || "-";
                        const menuName = item.menu?.name_en || "-";
                        const itemName = item.menu_item?.title_en || "-";

                        return (
                          <tr key={item.id}>
                            <td style={styles.tableCell}>
                              {from + index}
                            </td>

                            <td style={styles.tableCell}>
                              {item.rule_type}
                            </td>

                            <td style={styles.tableCell} dangerouslySetInnerHTML={{ __html: categoryName }} />
                            <td style={styles.tableCell}>
                              {menuName}
                            </td>

                            <td style={styles.tableCell}>
                              {itemName}
                            </td>

                            <td style={styles.tableCell}>
                              {item.is_show_on_home ? "Yes" : "No"}
                            </td>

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
                                  onClick={() =>
                                    handleDeleteClick(item)
                                  }
                                >
                                  Delete
                                </button>
                              )}
                              </div>
                            </td>
                          </tr>
                        );
                      }
                    )}
                  </tbody>
                </table>
              )}
            </div>

            {/* PAGINATION */}
            {totalItems > 10 && (
              <div style={styles.pagination}>
                <button
                  disabled={currentPage === 1}
                  onClick={() =>
                    setCurrentPage((prev) => Math.max(prev - 1, 1))
                  }
                  style={{
                    ...styles.pageBtn,
                    opacity: currentPage === 1 ? 0.5 : 1,
                  }}
                >
                  Prev
                </button>

                <span style={styles.pageInfo}>
                  Page {currentPage} of {totalPages} (Total:{" "}
                  {totalItems})
                </span>

                <button
                  disabled={currentPage === totalPages}
                  onClick={() =>
                    setCurrentPage((prev) =>
                      Math.min(prev + 1, totalPages)
                    )
                  }
                  style={{
                    ...styles.pageBtn,
                    opacity: currentPage === totalPages ? 0.5 : 1,
                  }}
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
  pageBtn:  { padding: "4px 8px", border: "none", borderRadius: "4px", cursor: "pointer", background: "#2563eb", color: "#fff", fontWeight: "600", fontSize: "12px" },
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
    padding: "6px 12px",
    cursor: "pointer",
    borderRadius: "4px",
  },

  previewBtn: {
    background: "#51555c",
    color: "#fff",
    border: "none",
    padding: "6px 12px",
    cursor: "pointer",
    borderRadius: "4px",
  },

}
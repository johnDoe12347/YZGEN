import { useMemo, useState } from "react";
import LeftMenu from "../components/LeftMenu";
import Swal from "sweetalert2";
import Select, { components } from "react-select";
import { useGetRBACMenuQuery } from "../hooks/useRbacMenu";
import type { TownshipType } from "../interfaces/TownshipType";
import { usePagination } from "../hooks/usePagination";
import {
    useGetTownshipQuery,
    useCreateTownshipMutation,
    useUpdateTownshipMutation,
    useDeleteTownshipMutation,
} from "../hooks/useTownship";
import { useGetAllDistinctQuery } from "../hooks/useDistinct";
import { FaSort, FaSortUp, FaSortDown } from "react-icons/fa";

export default function Township(){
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

    return allItems.find((i: any) => i.path === '/township')?.permissions 
           || { create: false, read: false, update: false, delete: false };
  }, [rbacData, rbacLoading]);
    const[form,setForm] = useState({
        name_en:"",
        name_my:"",
        distinct_id:"",
    });

    const [errors, setErrors] = useState({
        name_en:"",
        name_my:"",
        distinct_id:"",
    });
    const [searchQuery, setSearchQuery] = useState("");
    const[editId,setEditId] = useState<number | null>(null);
    const [currentPage, setCurrentPage] = useState(1);
    const { data, isLoading } = useGetTownshipQuery(currentPage);

    const township = Array.isArray(data) ? data : (data?.data || []);
    const PAGE_SIZE = 10;
    // if API returns nested array
    const townshipFixed = Array.isArray(township) ? township.flat() : township;

    const { data: distinctRaw = [] } = useGetAllDistinctQuery();
    const distinct = distinctRaw.flat();

    type SortField = "name_en" | "name_my" | "distinct_name";
    type SortDirection = "asc" | "desc" | null;

    interface SortState {
      field: SortField | null;
      direction: SortDirection;
    }

    const [sort, setSort] = useState<SortState>({ field: null, direction: null });

    const handleSort = (field: SortField) => {
      setSort((prev) => {
        if (prev.field !== field) return { field, direction: "asc" };
        if (prev.direction === "asc") return { field, direction: "desc" };
        return { field: null, direction: null };
      });
    };

    const getSortIcon = (field: SortField) => {
      if (sort.field !== field) return <FaSort style={{ opacity: 0.35 }} />;
      return sort.direction === "asc" ? <FaSortUp /> : <FaSortDown />;
    };

    const processedTownship = useMemo(() => {
      let list = [...townshipFixed];

      const q = searchQuery.trim().toLowerCase();
      if (q) {
        list = list.filter((item: any) => {
          const code = (item.code ?? "").toLowerCase();
          const nameEn = (item.name_en ?? "").toLowerCase();
          const nameMy = (item.name_my ?? "").toLowerCase();
          return code.includes(q) || nameEn.includes(q) || nameMy.includes(q);
        });
      }

      if (sort.field && sort.direction) {
        list.sort((a: any, b: any) => {
          let aVal: any = "";
          let bVal: any = "";

          switch (sort.field) {
            case "name_en":
              aVal = a.name_en ?? "";
              bVal = b.name_en ?? "";
              break;
            case "name_my":
              aVal = a.name_my ?? "";
              bVal = b.name_my ?? "";
              break;
            case "distinct_name":
              aVal = distinct.find((d: any) => d.id === a.distinct_id)?.name_en ?? "";
              bVal = distinct.find((d: any) => d.id === b.distinct_id)?.name_en ?? "";
              break;
          }

          return sort.direction === "asc"
            ? String(aVal).localeCompare(String(bVal))
            : String(bVal).localeCompare(String(aVal));
        });
      }

      return list;
    }, [townshipFixed, searchQuery, sort, distinct]);
    const { paginatedItems: paginatedTownship, totalPages, from } = usePagination(
          processedTownship,
          currentPage,
          { pageSize: PAGE_SIZE, onPageChange: setCurrentPage }
        );
        const updateMutation = useUpdateTownshipMutation();
        const deleteMutation = useDeleteTownshipMutation();
        const createMutation = useCreateTownshipMutation();

        const validate = () => {
            let valid = true;

            const error = {
                name_en:"",
                name_my:"",
                distinct_id:"",
            };

            const isDuplicateEn = townshipFixed.some(
                (item: TownshipType) => 
                (item.name_en ?? "").toLowerCase() === (form.name_en ?? "").toLowerCase() &&
                item.id !== editId &&
                String(item.distinct_id) === String(form.distinct_id)
            );

            const isDuplicateMy = townshipFixed.some(
                (item: TownshipType) =>
                (item.name_my ?? "").toLowerCase() === (form.name_my ?? "").toLowerCase() &&
                 item.id !== editId &&
                String(item.distinct_id) === String(form.distinct_id)
            );

            if (isDuplicateEn) {
                error.name_en = "Name (English) already exists";
                valid = false;
            }

            if (isDuplicateMy) {
                error.name_my = "Name (Myanmar) already exists";
                valid = false;
            }

            if (!form.name_en.trim()) {
                error.name_en = "English name is required";
                valid = false;
            }

            if (!form.name_my.trim()) {
                error.name_my = "Myanmar name is required";
                valid = false;
            }

            setErrors(error);
            return valid;
        };

        const handleSubmit = (e: React.FormEvent<HTMLFormElement>) => {
        e.preventDefault();

        if (!validate()) return;

        if (editId) {
            updateMutation.mutate(
                {
                    id: editId,
                    data: form,
                },
                        {
                        onSuccess: () => {
                            setEditId(null);

                            setForm({
                                name_en: "",
                                name_my: "",
                                distinct_id: "",
                            });

                            setErrors({
                                name_en: "",
                                name_my: "",
                                distinct_id: "",
                            });
                        },
                    }
                );
            } else {
                createMutation.mutate(form, {
                    onSuccess: () => {
                        setForm({
                            name_en: "",
                            name_my: "",
                            distinct_id: "",
                        });

                        setErrors({
                            name_en: "",
                            name_my: "",
                            distinct_id: "",
                        });
                    },
                });
            }
        };
        const handleEdit = (item: TownshipType) => {
            setEditId(item.id);
        
            setForm({
                name_en: item.name_en ?? "",
                name_my: item.name_my ?? "",
                distinct_id: item.distinct_id ? String(item.distinct_id) : "", 
            });
        
            setErrors({
                name_en: "",
                name_my: "",
                distinct_id: "",
            });
            window.scrollTo({ top: 0, behavior: "smooth" });
        };

        const resetForm = () => {
        setEditId(null);

        setForm({
            name_en: "",
            name_my: "",
            distinct_id:""
        });

        setErrors({
            name_en: "",
            name_my: "",
            distinct_id: "",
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
          confirmButtonText: "Yes, delete it!",
        }).then((result) => {
          if (result.isConfirmed) {
            deleteMutation.mutate(id, {
              onSuccess: () => {
                Swal.fire({
                  title: "Deleted!",
                  text: "Township has been deleted.",
                  icon: "success",
                  confirmButtonColor: "#2563eb",
                });
              },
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
      <h1 style={styles.title}>{editId ? "Update Township" : "Township Management"}</h1>

      {/* FORM CARD */}
      {(permissions.create || editId) && (
      <div style={styles.card}>
        <form onSubmit={handleSubmit} style={styles.form}>
          
          <div style={styles.formGroup}>
            <label style={styles.label}>District <span style={{ color: "red" }}>*</span></label>
            <Select
              options={distinct.map((item: any) => ({ 
                value: item.id, 
                label: item.name_en 
              }))}
              value={
                distinct.find((item: any) => String(item.id) === String(form.distinct_id))
                  ? {
                      value: form.distinct_id,
                      label: distinct.find((item: any) => String(item.id) === String(form.distinct_id))?.name_en,
                    }
                  : null
              }
              onChange={(selected: any) =>
                setForm({ ...form, distinct_id: selected ? String(selected.value) : "" })
              }
              placeholder="Select District"
              isSearchable={true}
              components={{
                DropdownIndicator,
                IndicatorSeparator: null,
              }}
              styles={{
                control: (provided) => ({
                  ...provided,
                  fontSize: "12px",
                  borderColor: errors.distinct_id ? "red" : "#ccc",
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
            {errors.distinct_id && <span style={styles.error}>{errors.distinct_id}</span>}
          </div>
          {/* NAME EN */}
          <div style={styles.formGroup}>
            <label style={styles.label}>
              Township Name (English) <span style={{ color: "red" }}>*</span>
            </label>
            <input
              value={form.name_en}
              onChange={(e) =>
                setForm({ ...form, name_en: e.target.value })
              }
              style={styles.input}
            />
            {errors.name_en && (
              <span style={styles.error}>{errors.name_en}</span>
            )}
          </div>

          {/* NAME MY */}
          <div style={styles.formGroup}>
            <label style={styles.label}>
              Township Name (မြန်မာ) <span style={{ color: "red" }}>*</span>
            </label>
            <input
              value={form.name_my}
              onChange={(e) =>
                setForm({ ...form, name_my: e.target.value })
              }
              style={styles.input}
            />
            {errors.name_my && (
              <span style={styles.error}>{errors.name_my}</span>
            )}
          </div>

          {/* BUTTONS */}
          <div style={{ display: "flex", gap: "10px" }}>
            <button type="submit" style={styles.button}>
              {editId ? "Update Township" : "Create Township"}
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

      {/* TABLE */}
      {(permissions.read) && (
      <div style={styles.tableCard}>
        {/* Search bar */}
            <div style={styles.tableToolbar}>
              <input
                type="text"
                placeholder="Search by name..."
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
                  <th style={{ ...styles.tableheader, ...styles.sortableHeader }}>No.</th>
                  <th style={{ ...styles.tableheader, ...styles.sortableHeader }} onClick={() => handleSort("name_en")}>
                    <span style={styles.headerContent}>Name (English){getSortIcon("name_en")}</span>
                  </th>
                  <th style={{ ...styles.tableheader, ...styles.sortableHeader }} onClick={() => handleSort("name_my")}>
                    <span style={styles.headerContent}>Name (Myanmar){getSortIcon("name_my")}</span>
                  </th>
                   <th style={{ ...styles.tableheader, ...styles.sortableHeader }} onClick={() => handleSort("distinct_name")}>
                    <span style={styles.headerContent}>District{getSortIcon("distinct_name")}</span>
                  </th>
                  <th style={styles.tableheader}>Action</th>
                </tr>
              </thead>
 
              <tbody>

                {Array.isArray(distinct) && distinct.length > 0 ? (
                  paginatedTownship.map((item: TownshipType, index: number) => (
                    <tr key={item.id ?? index}>
                      <td style={styles.tableCell}>{from + index}</td>
                      <td style={styles.tableCell}>{item.name_en}</td>
                      <td style={styles.tableCell}>{item.name_my}</td>
                      <td style={styles.tableCell}>{distinct.find((distinct: any) => distinct.id === item.distinct_id)?.name_en || "-"}</td>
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
                  ))
                ) : (
                  <tr>
                    <td colSpan={5} style={{ textAlign: "center" }}>
                      No data found
                    </td>
                  </tr>
                )}
              </tbody>
            </table>

            {/* PAGINATION */}
            {totalPages > 1 && (
              <div style={styles.pagination}>
                <button
                  style={styles.pageBtn}
                  disabled={currentPage === 1}
                  onClick={() =>
                    setCurrentPage((prev) => prev - 1)
                  }
                >
                  Prev
                </button>

                <span style={styles.pageInfo}>
                  Page {currentPage} of {totalPages}
                </span>

                <button
                  style={styles.pageBtn}
                  disabled={currentPage === totalPages}
                  onClick={() =>
                    setCurrentPage((prev) => prev + 1)
                  }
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
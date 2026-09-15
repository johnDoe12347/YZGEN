import { useMemo, useState } from "react";
import LeftMenu from "../components/LeftMenu";
import Swal from "sweetalert2";
import { FaSort, FaSortUp, FaSortDown } from "react-icons/fa";
import type { RegionStateType } from "../interfaces/RegionStateType";
import {
  useCreateRegionStateMutation,
  useGetRegionStateQuery,
  useUpdateRegionStateMutation,
  useDeleteRegionStateMutation,
} from "../hooks/useRegionState";
import { useGetRBACMenuQuery } from "../hooks/useRbacMenu";
import { usePagination } from "../hooks/usePagination";
type SortField = "name_en"|"name_my" | "order_no";

type SortDirection = "asc" | "desc" | null;

interface SortState {
  field: SortField | null;
  direction: SortDirection;
}

export default function RegionState() {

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

    return allItems.find((i: any) => i.path === '/regionstate')?.permissions
      || { create: false, read: false, update: false, delete: false };
  }, [rbacData, rbacLoading]);

  const [form, setForm] = useState({
    name_en: "",
    name_my: "",
    order_no: 0,
  });

  const [errors, setErrors] = useState({
    name_en: "",
    name_my: "",
    order_no: "",
  });

  const [apiError, setApiError] = useState("");
  const [editId, setEditId] = useState<number | null>(null);
  const [searchQuery, setSearchQuery] = useState("");

  const [sort, setSort] = useState<SortState>({
    field: null,
    direction: null,
  });
  const [currentPage, setCurrentPage] = useState(1);

  const { data, isLoading } = useGetRegionStateQuery(currentPage);
  const regionstate: RegionStateType[] =  Array.isArray(data) ? data : data?.data || [];
  const regionstateFixed: RegionStateType[] = Array.isArray(regionstate)
    ? regionstate.flat()
    : [];

  const PAGE_SIZE = 10;

  const processedRegionStates = useMemo(() => {
    let list = [...regionstateFixed];

    const q = searchQuery.trim().toLowerCase();

    if (q) {
      list = list.filter((item) =>
        [
          item.name_en,
          item.name_my,
          item.order_no,
        ]
          .filter(Boolean)
          .some((value) =>
            String(value).toLowerCase().includes(q)
          )
      );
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

            case "name_my":
            aVal = a.name_my ?? "";
            bVal = b.name_my ?? "";
            break;

          case "order_no":
            aVal = Number(a.order_no ?? 0);
            bVal = Number(b.order_no ?? 0);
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
  }, [regionstateFixed, searchQuery, sort]);

  const { paginatedItems: paginatedData, totalPages, from } = usePagination(
    processedRegionStates,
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

  const createMutation = useCreateRegionStateMutation();
  const updateMutation = useUpdateRegionStateMutation();
  const deleteMutation = useDeleteRegionStateMutation();

  // =========================
  // VALIDATION
  // =========================
  const validate = () => {
    let valid = true;

    const error = {
      name_en: "",
      name_my: "",
      order_no: "",
    };

    const isDuplicateEn = regionstateFixed.some(
      (item) =>
        (item.name_en ?? "").toLowerCase() ===
        (form.name_en ?? "").toLowerCase() &&
        item.id !== editId
    );

    const isDuplicateMy = regionstateFixed.some(
      (item) =>
        (item.name_my ?? "").toLowerCase() ===
        (form.name_my ?? "").toLowerCase() &&
        item.id !== editId
    );

    const isDuplicateOrderNo = regionstateFixed.some(
      (item) =>
        item.order_no === form.order_no && item.id !== editId
    );

    // REQUIRED CHECK
    if (!form.name_en.trim()) {
      error.name_en = "Region/State Name (English) is required";
      valid = false;
    } else if (isDuplicateEn) {
      error.name_en = "Region/State Name (English) already exists";
      valid = false;
    }

    if (!form.name_my.trim()) {
      error.name_my = "Region/State Name (Myanmar) is required";
      valid = false;
    } else if (isDuplicateMy) {
      error.name_my = "Region/State Name (Myanmar) already exists";
      valid = false;
    }

    if (!form.order_no || form.order_no <= 0) {
      error.order_no = "Order No is required";
      valid = false;
    } else if (isDuplicateOrderNo) {
      error.order_no = "Order No already exists";
      valid = false;
    }

    setErrors(error);
    return valid;
  };

  // =========================
  // SUBMIT
  // =========================
  const handleSubmit = (e: React.FormEvent<HTMLFormElement>) => {
    e.preventDefault();

    setApiError("");

    if (!validate()) return;

    const payload = {
      name_en: form.name_en,
      name_my: form.name_my,
      order_no: form.order_no,
    };

    if (editId) {
      updateMutation.mutate(
        { id: editId, data: payload },
        {
          onSuccess: () => {
            resetForm();
          },
          onError: (error: any) => {
            setApiError(
              error?.response?.data?.message ||
              "Something went wrong"
            );
          },
        }
      );
    } else {
      createMutation.mutate(payload, {
        onSuccess: () => {
          resetForm();
        },
        onError: (error: any) => {
          setApiError(
            error?.response?.data?.message ||
            "Something went wrong"
          );
        },
      });
    }
  };

  // =========================
  // EDIT
  // =========================
  const handleEdit = (item: RegionStateType) => {
    setEditId(item.id);

    setForm({
      name_en: item.name_en,
      name_my: item.name_my,
      order_no: item.order_no,
    });

    setErrors({
      name_en: "",
      name_my: "",
      order_no: "",
    });

    setApiError("");
    window.scrollTo({ top: 0, behavior: "smooth" });
  };

  // =========================
  // RESET
  // =========================
  const resetForm = () => {
    setEditId(null);

    setForm({
      name_en: "",
      name_my: "",
      order_no: 0,
    });

    setErrors({
      name_en: "",
      name_my: "",
      order_no: "",
    });

    setApiError("");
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
            Swal.fire({ title: "Deleted!", text: "The RegionState has been deleted.", icon: "success", confirmButtonColor: "#2563eb" });
          },
        });
      }
    });
  };

  // =========================
  // UI
  // =========================
  return (
    <div style={styles.wrapper}>
      <LeftMenu />

      <div style={styles.page}>
        <h1 style={styles.title}>{editId ? "Update Region/State" : "Region/States Management"}</h1>

        {/* API ERROR */}
        {apiError && (
          <div style={{ color: "red", marginBottom: "10px" }}>
            {apiError}
          </div>
        )}

        {/* FORM */}
        {(permissions.create || editId) && (
          <div style={styles.card}>
            <form onSubmit={handleSubmit} style={styles.form}>
              {/* EN */}
              <div style={styles.formGroup}>
                <label style={styles.label}>
                  Region/State Name (English) <span style={{ color: "red" }}>*</span>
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

              {/* MY */}
              <div style={styles.formGroup}>
                <label style={styles.label}>
                  Region/State Name (Myanmar) <span style={{ color: "red" }}>*</span>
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

              {/* ORDER */}
              <div style={styles.formGroup}>
                <label style={styles.label}>Order No <span style={{ color: "red" }}>*</span></label>
                <input
                  type="number"
                  value={form.order_no}
                  onChange={(e) =>
                    setForm({
                      ...form,
                      order_no: Number(e.target.value),
                    })
                  }
                  style={styles.input}
                />
                {errors.order_no && (
                  <span style={styles.error}>{errors.order_no}</span>
                )}
              </div>

              {/* BUTTONS */}
              <div style={{ display: "flex", gap: "10px" }}>
                <button type="submit" style={styles.button}>
                  {editId
                    ? "Update Region/State"
                    : "Create Region/State"}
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
                placeholder="Search by name,order no..."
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
                        <span style={styles.headerContent}>Name(EN){getSortIcon("name_en")}</span>
                      </th>
                      <th style={{ ...styles.tableheader, ...styles.sortableHeader }} onClick={() => handleSort("name_my")}>
                        <span style={styles.headerContent}>Name(MY){getSortIcon("name_my")}</span>
                      </th>
                      <th style={{ ...styles.tableheader, ...styles.sortableHeader }} onClick={() => handleSort("order_no")}>
                        <span style={styles.headerContent}>Order No.{getSortIcon("order_no")}</span>
                      </th>
                      <th style={styles.tableheader}>Action</th>
                    </tr>
                  </thead>

                  <tbody>
                    {regionstateFixed.length > 0 ? (
                      paginatedData.map((item, index) => (
                        <tr key={item.id ?? index}>
                          <td style={styles.tableCell}>{from + index}</td>
                          <td style={styles.tableCell}>{item.name_en}</td>
                          <td style={styles.tableCell}>{item.name_my}</td>
                          <td style={styles.tableCell}>{item.order_no}</td>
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
                    <button  style={styles.pageButton}
                      disabled={currentPage === 1}
                      onClick={() =>
                        setCurrentPage((p) => p - 1)
                      }
                    >
                      Prev
                    </button>

                    <span style={styles.pageInfo}>
                      Page {currentPage} of {totalPages}
                    </span>
                    <button  style={styles.pageButton}
                      disabled={currentPage === totalPages}
                      onClick={() =>
                        setCurrentPage((p) => p + 1)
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
  deleteBtn: { background: "red", color: "#fff", border: "none", borderRadius: "4px",  padding: "4px 8px", cursor: "pointer" },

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
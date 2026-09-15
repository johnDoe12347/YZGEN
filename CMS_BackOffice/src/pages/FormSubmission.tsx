import { useMemo, useState } from "react";
import Swal from "sweetalert2";
import LeftMenu from "../components/LeftMenu";
import type { FormSubmission as FormSubmissionType } from "../interfaces/FormSubmissionType";
import { useGetFormSubmissionStatusQuery } from "../hooks/useLookup";
import { useGetRBACMenuQuery } from "../hooks/useRbacMenu";
import { FaSort, FaSortUp, FaSortDown } from "react-icons/fa";
import { usePagination } from "../hooks/usePagination";
import { useGetFormSchemasQuery } from "../hooks/useFormSchema";
import type { FormSchemaType } from "../interfaces/FormSchemaType";
import {
  useGetFormSubmissionsQuery,
  useUpdateFormSubmissionMutation,
} from "../hooks/useFormSubmission";

type SortField = "full_name" | "reference_no" | "phone" | "email" | "nrc_number" | "gender" | "status";
type SortDirection = "asc" | "desc" | null;

interface SortState {
  field: SortField | null;
  direction: SortDirection;
}

// Tailored explicitly to match your repository update parameters
type EditFormType = {
  id: number;
  status: string;
  internal_note: string;
};

export default function FormSubmission() {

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

    return allItems.find((i: any) => i.path === '/formsubmission')?.permissions
      || { create: false, read: false, update: false, delete: false };
  }, [rbacData, rbacLoading]);

  const [currentPage, setCurrentPage] = useState(1);
  const [editData, setEditData] = useState<EditFormType | null>(null);
  const [detailData, setDetailData] = useState<FormSubmissionType | null>(null);
  const [searchQuery, setSearchQuery] = useState("");
  const [sort, setSort] = useState<SortState>({ field: null, direction: null });
  const { data: formSchemaData } = useGetFormSchemasQuery(1);
  const { data: statusList = [] } = useGetFormSubmissionStatusQuery();
  const formSchemaMap = useMemo(() => {
    const schemas: FormSchemaType[] = Array.isArray(formSchemaData)
      ? formSchemaData
      : formSchemaData?.data || [];

    return new Map(
      schemas.map((schema) => [
        Number(schema.id),
        schema.form_title?.en || `Schema #${schema.id}`,
      ])
    );
  }, [formSchemaData]);

  const { data, isLoading } = useGetFormSubmissionsQuery(currentPage);
  const updateMutation = useUpdateFormSubmissionMutation();
  //   const deleteMutation = useDeleteFormSubmissionMutation();

  // Parse Laravel's length-aware pagination wrapper response
  const submissions: FormSubmissionType[] = Array.isArray(data) ? data : data?.data || [];
  const PAGE_SIZE = 10;

  const processedSubmissions = useMemo(() => {
    let list = [...submissions];

    const q = searchQuery.trim().toLowerCase();

    if (q) {
      list = list.filter((p) => {
        return [
          p.reference_no,
          p.full_name,
          p.email,
          p.phone,
          p.nrc_number,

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
          case "full_name":
            aVal = a.full_name ?? "";
            bVal = b.full_name ?? "";
            break;

          case "reference_no":
            aVal = a.reference_no ?? "";
            bVal = b.reference_no ?? "";
            break;

          case "phone":
            aVal = a.phone ?? "";
            bVal = b.phone ?? "";
            break;

          case "email":
            aVal = a.email ?? "";
            bVal = b.email ?? "";
            break;

          case "nrc_number":
            aVal = a.nrc_number ?? "";
            bVal = b.nrc_number ?? "";
            break;

          case "gender":
            aVal = a.gender ?? "";
            bVal = b.gender ?? "";
            break;

          case "status":
            aVal = a.status ?? "";
            bVal = b.status ?? "";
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
  }, [submissions, searchQuery, sort]);

  const { paginatedItems: paginatedData, totalPages, from } = usePagination(
    processedSubmissions,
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


  // Hydrate modal edit data state with existing status and fresh placeholder log string
  const handleEdit = (item: FormSubmissionType) => {
    setEditData({
      id: item.id,
      status: item.status || "pending",
      internal_note: "",
    });
  };

  const handleUpdate = async () => {
    if (!editData) return;

    // Validation to protect database constraint tracking requirements
    if (!editData.internal_note.trim()) {
      Swal.fire({
        icon: "warning",
        title: "Validation Error",
        text: "Please provide an internal note explaining the status change.",
      });
      return;
    }

    const result = await Swal.fire({
      title: "Are you sure?",
      text: "Do you want to update this submission status?",
      icon: "question",
      showCancelButton: true,
      confirmButtonText: "Yes, Update",
      cancelButtonText: "Cancel",
    });

    if (!result.isConfirmed) return;

    try {
      // Sends exactly status and internal_note payload matching your repository
      await updateMutation.mutateAsync({
        id: editData.id,
        data: {
          status: editData.status,
          internal_note: editData.internal_note,
        },
      });

      Swal.fire({
        icon: "success",
        title: "Updated",
        text: "Status and internal log note updated successfully",
        timer: 1500,
        showConfirmButton: false,
      });

      setEditData(null);
    } catch {
      Swal.fire({
        icon: "error",
        title: "Error",
        text: "Status modification failed",
      });
    }
  };


  return (
    <div style={styles.wrapper}>
      <LeftMenu />

      <div style={styles.page}>
        <h1 style={styles.title}>Form Submission Management</h1>
        {(permissions.update || permissions.read) && (
          <div style={styles.card}>
            {/* Search bar */}
            <div style={styles.tableToolbar}>
              <input
                type="text"
                placeholder="Search by reference no, name, email, phone..."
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
                      <th style={styles.header}>No.</th>
                      <th style={{ ...styles.header, ...styles.sortableHeader }} onClick={() => handleSort("reference_no")}>
                        <span style={styles.headerContent}>Reference No.{getSortIcon("reference_no")}</span>
                      </th>
                      <th style={{ ...styles.header, ...styles.sortableHeader }} onClick={() => handleSort("full_name")}>
                        <span style={styles.headerContent}>Full Name {getSortIcon("full_name")}</span>
                      </th>
                      <th style={{ ...styles.header, ...styles.sortableHeader }} onClick={() => handleSort("email")}>
                        <span style={styles.headerContent}>Email {getSortIcon("email")}</span>
                      </th>
                      <th style={{ ...styles.header, ...styles.sortableHeader }} onClick={() => handleSort("phone")}>
                        <span style={styles.headerContent}>Phone {getSortIcon("phone")}</span>
                      </th>
                      <th style={{ ...styles.header, ...styles.sortableHeader }} onClick={() => handleSort("gender")}>
                        <span style={styles.headerContent}>Gender {getSortIcon("gender")}</span>
                      </th>
                      <th style={{ ...styles.header, ...styles.sortableHeader }} onClick={() => handleSort("status")}>
                        <span style={styles.headerContent}>Status {getSortIcon("status")}</span>
                      </th>
                      <th style={styles.header}>Action</th>
                    </tr>
                  </thead>

                  <tbody>
                    {paginatedData.map((item, index) => (
                      <tr key={item.id}>
                        <td style={styles.cell}>{from + index}</td>
                        <td style={styles.cell}><strong>{item.reference_no}</strong></td>
                        <td style={styles.cell}>{item.full_name}</td>
                        <td style={styles.cell}>{item.email}</td>
                        <td style={styles.cell}>{item.phone}</td>
                        <td style={styles.cell}>{item.gender}</td>
                        <td style={styles.cell}>
                          <span style={{
                            padding: "4px 8px",
                            borderRadius: "4px",
                            fontSize: "13px",
                            fontWeight: "500",
                            background: item.status === "approved" ? "#d4edda" : item.status === "rejected" ? "#f8d7da" : "#fff3cd",
                            color: item.status === "approved" ? "#155724" : item.status === "rejected" ? "#721c24" : "#856404"
                          }}>
                            {item.status}
                          </span>
                        </td>
                        <td style={styles.cell}>
                          <button
                            style={styles.detailBtn}
                            onClick={() => setDetailData(item)}
                          >
                            Detail
                          </button>
                          {permissions.update && (
                            <button
                              style={styles.editBtn}
                              onClick={() => handleEdit(item)}
                            >
                              Edit
                            </button>
                          )}
                          {/* <button
                          style={styles.deleteBtn}
                          onClick={() => handleDelete(item.id)}
                        >
                          Delete
                        </button> */}
                        </td>
                      </tr>
                    ))}
                  </tbody>
                </table>

                {/* Standard Pagination Mechanics */}
                <div style={styles.pagination}>
                  <button
                    style={styles.pageBtn}
                    disabled={currentPage === 1}
                    onClick={() => setCurrentPage((p) => Math.max(p - 1, 1))}
                  >
                    Prev
                  </button>

                  <span style={styles.pageInfo}>
                    Page {currentPage} / {totalPages}
                  </span>

                  <button
                    style={styles.pageBtn}
                    disabled={currentPage === totalPages}
                    onClick={() => setCurrentPage((p) => p + 1)}
                  >
                    Next
                  </button>
                </div>

              </>

            )}
          </div>
        )}
      </div>

      {/* ==================== 2. DETAIL MODAL VIEW ==================== */}
      {detailData && (
        <div style={styles.overlay}>
          <div style={{ ...styles.modal, width: "700px" }}>
            <h3>Form Submission Details</h3>

            <hr style={{ border: "0.5px solid #eee", margin: "15px 0" }} />

            <div style={styles.detailContent}>

              {/* Submission Information */}
              <h4 style={styles.sectionTitle}>Submission Information</h4>

              <div style={styles.detailGrid}>
                <div style={styles.detailItem}>
                  <strong>Form Schema :</strong>{" "}
                  {formSchemaMap.get(Number(detailData.form_schema_id)) ||
                    `Schema #${detailData.form_schema_id}`}
                </div>

                <div style={styles.detailItem}>
                  <strong>Reference Number :</strong>
                  <span>{detailData.reference_no || "N/A"}</span>
                </div>

                <div style={styles.detailItem}>
                  <strong>User ID :</strong>
                  <span>{detailData.user_id ?? "Guest / N/A"}</span>
                </div>

                <div style={styles.detailItem}>
                  <strong>Submitted At :</strong>
                  <span>
                    {detailData.submitted_at
                      ? new Date(detailData.submitted_at).toLocaleString()
                      : "N/A"}
                  </span>
                </div>

                <div style={styles.detailItem}>
                  <strong>IP Address :</strong>
                  <span>{detailData.ip_address || "N/A"}</span>
                </div>
              </div>


              {/* Personal Information */}
              <h4 style={styles.sectionTitle}>Personal Information</h4>

              <div style={styles.detailGrid}>
                <div style={styles.detailItem}>
                  <strong>Full Name :</strong>
                  <span>{detailData.full_name || "N/A"}</span>
                </div>

                <div style={styles.detailItem}>
                  <strong>Phone Number :</strong>
                  <span>{detailData.phone || "N/A"}</span>
                </div>

                <div style={styles.detailItem}>
                  <strong>Email Address :</strong>
                  <span>{detailData.email || "N/A"}</span>
                </div>

                <div style={styles.detailItem}>
                  <strong>NRC Number :</strong>
                  <span>{detailData.nrc_number || "N/A"}</span>
                </div>

                <div style={styles.detailItem}>
                  <strong>Date of Birth :</strong>
                  <span>
                    {detailData.date_of_birth
                      ? detailData.date_of_birth.split("T")[0]
                      : "N/A"}
                  </span>
                </div>

                <div style={styles.detailItem}>
                  <strong>Gender :</strong>
                  <span>{detailData.gender || "N/A"}</span>
                </div>
              </div>


              {/* Status Information */}
              <h4 style={styles.sectionTitle}>Status Information</h4>

              <div style={styles.detailGrid}>
                <div style={styles.detailItem}>
                  <strong>Status :</strong>

                  <span>
                    <span
                      style={{
                        display: "inline-block",
                        padding: "4px 10px",
                        borderRadius: "5px",
                        fontSize: "13px",
                        fontWeight: 600,
                        background:
                          detailData.status === "approved"
                            ? "#d4edda"
                            : detailData.status === "rejected"
                              ? "#f8d7da"
                              : "#fff3cd",
                        color:
                          detailData.status === "approved"
                            ? "#155724"
                            : detailData.status === "rejected"
                              ? "#721c24"
                              : "#856404",
                      }}
                    >
                      {detailData.status || "N/A"}
                    </span>
                  </span>
                </div>

                <div style={styles.detailItem}>
                  <strong>Reviewed By :</strong>
                  <span>{detailData.reviewed_by || "N/A"}</span>
                </div>
              </div>


              {/* Dynamic Form Data */}
              <h4 style={styles.sectionTitle}>Dynamic Form Data :</h4>

              {detailData.dynamic_data &&
                Object.keys(detailData.dynamic_data).length > 0 ? (
                <div style={styles.dynamicDataContainer}>
                  {Array.isArray(detailData.dynamic_data) ? (
                    <pre style={styles.jsonPreview}>
                      {JSON.stringify(detailData.dynamic_data, null, 2)}
                    </pre>
                  ) : (
                    Object.entries(detailData.dynamic_data).map(
                      ([key, value]) => (
                        <div key={key} style={styles.dynamicRow}>
                          <strong style={styles.dynamicKey}>
                            {key}
                          </strong> :
                          <span style={styles.dynamicValue}>
                            {typeof value === "object"
                              ? JSON.stringify(value)
                              : String(value ?? "N/A")}
                          </span>
                        </div>
                      )
                    )
                  )}
                </div>
              ) : (
                <p style={{ color: "#9ca3af" }}>
                  No dynamic form data available.
                </p>
              )}

            </div>

            <div style={{ marginTop: "20px", textAlign: "right" }}>
              <button
                style={styles.cancelBtn}
                onClick={() => setDetailData(null)}
              >
                Close Details
              </button>
            </div>
          </div>
        </div>
      )}

      {/* ==================== 3. EDIT STATUS MODAL VIEW ==================== */}
      {editData && (
        <div style={styles.overlay}>
          <div style={styles.modal}>
            <h3>Update Status & History Log</h3>
            <hr style={{ border: "0.5px solid #eee", margin: "15px 0" }} />

            <label style={styles.label}>Process Status</label>
            <select
              value={editData.status}
              onChange={(e) =>
                setEditData((prev) => (prev ? { ...prev, status: e.target.value } : null))
              }
              style={styles.input}
            >
              {(statusList && statusList.length > 0
                ? statusList
                : ["pending", "reviewed", "approved", "rejected"]
              ).map((item: any) => {
                const value = typeof item === "object" ? item.slug || item.name || item.id : item;
                const label = typeof item === "object" ? item.name || item.title : item;

                return (
                  <option key={value} value={value}>
                    {String(label).charAt(0).toUpperCase() + String(label).slice(1)}
                  </option>
                );
              })}
            </select>

            <label style={styles.label}>Internal Status Log Note</label>
            <textarea
              placeholder="Provide context note regarding this status alteration..."
              value={editData.internal_note}
              onChange={(e) => setEditData({ ...editData, internal_note: e.target.value })}
              style={styles.textarea}
            />

            <div style={{ display: "flex", gap: "10px", marginTop: "20px" }}>
              <button style={styles.saveBtn} onClick={handleUpdate}>
                Update
              </button>
              <button style={styles.cancelBtn} onClick={() => setEditData(null)}>
                Cancel
              </button>
            </div>
          </div>
        </div>
      )}
    </div>
  );
}

// Inline Shared Layout Tokens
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
  card: {
    background: "#fff",
    padding: "20px",
    borderRadius: "10px",
    boxShadow: "0 1px 3px rgba(0,0,0,0.05)",
  },
  table: {
    width: "100%",
    minWidth: "1100px",
    borderCollapse: "collapse",
  },
  header: {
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
  cell: { padding: "8px 12px", textAlign: "left", fontSize: "12px" },
  detailBtn: {
    background: "#2563eb",
    color: "#fff",
    border: "none",
    padding: "4px 8px",
    marginRight: "5px",
    cursor: "pointer",
    borderRadius: "4px",
  },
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
  pageInfo: { fontWeight: "600", color: "#475569", fontSize: "12px" },
  pagination: { display: "flex", justifyContent: "center", alignItems: "center", gap: "10px", marginTop: "15px" },
  pageBtn: { padding: "6px 14px", border: "none", borderRadius: "6px", cursor: "pointer", background: "#2563eb", color: "#fff", fontWeight: "600", fontSize: "12px" },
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
    width: "450px",
    boxShadow: "0 20px 25px -5px rgba(0,0,0,0.1)",
  },
  label: {
    display: "block",
    fontWeight: "600",
    marginBottom: "5px",
    marginTop: "12px",
    fontSize: "14px",
  },
  input: {
    width: "100%",
    padding: "10px",
    boxSizing: "border-box",
    borderRadius: "4px",
    border: "1px solid #cbd5e1",
    fontSize: "14px",
  },
  textarea: {
    width: "100%",
    minHeight: "100px",
    padding: "10px",
    boxSizing: "border-box",
    borderRadius: "4px",
    border: "1px solid #cbd5e1",
    fontSize: "14px",
    fontFamily: "inherit",
    resize: "vertical",
  },
  detailContent: {
    maxHeight: "400px",
    overflowY: "auto",
    fontSize: "14px",
    lineHeight: "1.6",
  },
  jsonPreview: {
    background: "#1e293b",
    color: "#38bdf8",
    padding: "12px",
    borderRadius: "6px",
    overflowX: "auto",
    fontFamily: "monospace",
    fontSize: "12px",
    marginTop: "5px",
  },
  saveBtn: {
    background: "green",
    color: "#fff",
    border: "none",
    padding: "8px 16px",
    borderRadius: "4px",
    cursor: "pointer",
    fontWeight: "500",
  },
  cancelBtn: {
    background: "gray",
    color: "#fff",
    border: "none",
    padding: "8px 16px",
    borderRadius: "4px",
    cursor: "pointer",
    fontWeight: "500",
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
};
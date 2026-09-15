import { useMemo, useState } from "react";
import Swal from "sweetalert2";
import LeftMenu from "../components/LeftMenu";
import type { JobApplicantType } from "../interfaces/JobApplicantType";
import { useGetJobApplicantStatusQuery } from "../hooks/useLookup";
import { useGetRBACMenuQuery } from "../hooks/useRbacMenu";
import { FaSort, FaSortUp, FaSortDown } from "react-icons/fa";
import {
  useGetJobApplicantsQuery,
  useUpdateJobApplicantMutation,
  useDeleteJobApplicantMutation,
} from "../hooks/useJobApplicant";
import { usePagination } from "../hooks/usePagination";
type SortField = "applicant_name" | "applicant_email" | "contact_phone" | "subject" | "cover_letter" | "job_career_name" | "status";
type SortDirection = "asc" | "desc" | null;

interface SortState {
  field: SortField | null;
  direction: SortDirection;
}


type EditFormType = {
  id: number;
  status: string;
  internal_notes: string;
};

export default function JobApplicant() {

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

    return allItems.find((i: any) => i.path === '/job-applicant')?.permissions
      || { create: false, read: false, update: false, delete: false };
  }, [rbacData, rbacLoading]);

  const [currentPage, setCurrentPage] = useState(1);
  const [editData, setEditData] = useState<EditFormType | null>(null);
  const [detailData, setDetailData] = useState<JobApplicantType | null>(null);
  const [searchQuery, setSearchQuery] = useState("");
  const [sort, setSort] = useState<SortState>({ field: null, direction: null }); ``

  const { data, isLoading } = useGetJobApplicantsQuery(currentPage);
  const { data: statusList = [] } = useGetJobApplicantStatusQuery();

  const updateMutation = useUpdateJobApplicantMutation();
  const deleteMutation = useDeleteJobApplicantMutation();

  const applicants: JobApplicantType[] = Array.isArray(data) ? data : data?.data || [];

  const PAGE_SIZE = 10;

  const processedApplicants = useMemo(() => {
    let list = [...applicants];

    const q = searchQuery.trim().toLowerCase();

    if (q) {
      list = list.filter((item) =>
        [
          item.applicant_name,
          item.applicant_email,
          item.contact_phone,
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
          case "applicant_name":
            aVal = a.applicant_name ?? "";
            bVal = b.applicant_name ?? "";
            break;

          case "applicant_email":
            aVal = a.applicant_email ?? "";
            bVal = b.applicant_email ?? "";
            break;

          case "contact_phone":
            aVal = a.contact_phone ?? "";
            bVal = b.contact_phone ?? "";
            break;

          case "subject":
            aVal = a.subject ?? "";
            bVal = b.subject ?? "";
            break;

          case "cover_letter":
            aVal = a.cover_letter ?? "";
            bVal = b.cover_letter ?? "";
            break;


          case "status":
            aVal = a.status ?? "";
            bVal = b.status ?? "";
            break;
        }

        if (typeof aVal === "number" && typeof bVal === "number") {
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
  }, [applicants, searchQuery, sort]);

  const { paginatedItems: paginatedData, totalPages, from } = usePagination(
    processedApplicants,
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


  const handleEdit = (
    item: JobApplicantType
  ) => {
    setEditData({
      id: item.id,
      status: item.status || "pending",
      internal_notes:
        item.internal_notes || "",
    });
  };

  const handleUpdate = async () => {
    if (!editData) return;

    const result = await Swal.fire({
      title: "Are you sure?",
      text: "Do you want to update this applicant?",
      icon: "question",
      showCancelButton: true,
      confirmButtonText: "Yes, Update",
      cancelButtonText: "Cancel",
    });

    if (!result.isConfirmed) return;

    try {
      await updateMutation.mutateAsync({
        id: editData.id,
        data: {
          status: editData.status,
          internal_notes: editData.internal_notes,
        },
      });

      Swal.fire({
        icon: "success",
        title: "Updated",
        text: "Applicant updated successfully",
        timer: 1500,
        showConfirmButton: false,
      });

      setEditData(null);
    } catch {
      Swal.fire({
        icon: "error",
        title: "Error",
        text: "Update failed",
      });
    }
  };

  const handleDelete = (
    id: number
  ) => {
    Swal.fire({
      title: "Are you sure?",
      text: "This applicant will be deleted.",
      icon: "warning",
      showCancelButton: true,
      confirmButtonColor: "#ef4444",
      cancelButtonColor: "#6b7280",
      confirmButtonText: "Yes, delete it!",
    }).then(async (result) => {
      if (result.isConfirmed) {
        try {
          await deleteMutation.mutateAsync(
            id
          );

          Swal.fire({
            icon: "success",
            title: "Deleted",
            text: "Applicant deleted successfully",
            timer: 1500,
            showConfirmButton: false,
          });
        } catch {
          Swal.fire({
            icon: "error",
            title: "Error",
            text: "Delete failed",
          });
        }
      }
    });
  };

  return (
    <div style={styles.wrapper}>
      <LeftMenu />

      <div style={styles.page}>
        <h1 style={styles.title}>
          Job Applicant Management
        </h1>
        {(permissions.read) && (
          <div style={styles.card}>
            {/* Search bar */}
            <div style={styles.tableToolbar}>
              <input
                type="text"
                placeholder="Search by name, email, phone or status..."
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
                    <th style={{ ...styles.header, ...styles.sortableHeader }} onClick={() => handleSort("applicant_name")}>
                      <span style={styles.headerContent}>Name {getSortIcon("applicant_name")}</span>
                    </th>
                    <th style={{ ...styles.header, ...styles.sortableHeader }} onClick={() => handleSort("applicant_email")}>
                      <span style={styles.headerContent}>Email {getSortIcon("applicant_email")}</span>
                    </th>
                    <th style={{ ...styles.header, ...styles.sortableHeader }} onClick={() => handleSort("contact_phone")}>
                      <span style={styles.headerContent}>Phone {getSortIcon("contact_phone")}</span>
                    </th>
                    <th style={{ ...styles.header, ...styles.sortableHeader }} onClick={() => handleSort("subject")}>
                      <span style={styles.headerContent}>Subject {getSortIcon("subject")}</span>
                    </th>
                    <th style={{ ...styles.header, ...styles.sortableHeader }} onClick={() => handleSort("cover_letter")}>
                      <span style={styles.headerContent}>Cover Letter {getSortIcon("cover_letter")}</span>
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
                      <td style={styles.cell}>{item.applicant_name}</td>
                      <td style={styles.cell}>{item.applicant_email}</td>
                      <td style={styles.cell}>{item.contact_phone}</td>
                      <td style={styles.cell}>{item.subject}</td>
                      <td style={styles.cell}>{item.cover_letter}</td>
                      <td style={styles.cell}>{item.status}</td>
                      <td style={styles.cell}>
                        <div style={styles.actionWrapper}>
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

                <div
                  style={
                    styles.pagination
                  }
                >
                  <button
                    style={
                      styles.pageBtn
                    }
                    disabled={
                      currentPage === 1
                    }
                    onClick={() =>
                      setCurrentPage(
                        (p) => p - 1
                      )
                    }
                  >
                    Prev
                  </button>

                  <span>
                    Page {currentPage} of{" "}
                    {totalPages}
                  </span>

                  <button
                    style={
                      styles.pageBtn
                    }
                    disabled={
                      currentPage ===
                      totalPages
                    }
                    onClick={() =>
                      setCurrentPage(
                        (p) => p + 1
                      )
                    }
                  >
                    Next
                  </button>
                </div>
              </>
            )}
          </div>
        )}
      </div>

      {detailData && (
        <div style={styles.overlay}>
          <div
            style={{
              ...styles.modal,
              width: "800px",
              maxHeight: "85vh",
              overflowY: "auto",
            }}
          >
            <h2>Job Applicant Details</h2>

            <hr style={{ margin: "15px 0" }} />

            <div style={styles.detailGrid}>
              <div style={styles.detailRow}>
                <strong>ID</strong>
                <span>{detailData.id}</span>
              </div>

              <div style={styles.detailRow}>
                <strong>Applicant Name</strong>
                <span>{detailData.applicant_name || "-"}</span>
              </div>

              <div style={styles.detailRow}>
                <strong>Email</strong>
                <span>{detailData.applicant_email || "-"}</span>
              </div>

              <div style={styles.detailRow}>
                <strong>Phone</strong>
                <span>{detailData.contact_phone || "-"}</span>
              </div>

              <div style={styles.detailRow}>
                <strong>Subject</strong>
                <span>{detailData.subject || "-"}</span>
              </div>

              <div style={styles.detailRow}>
                <strong>Status</strong>
                <span>{detailData.status || "-"}</span>
              </div>

              <div style={styles.detailRow}>
                <strong>CV File</strong>
                <span>
                  {detailData.attached_file_cv_url ? (
                    <a
                      href={detailData.attached_file_cv_url}
                      target="_blank"
                      rel="noreferrer"
                    >
                      View CV
                    </a>
                  ) : (
                    "-"
                  )}
                </span>
              </div>
            </div>

            <div style={{ marginTop: "20px" }}>
              <strong>Cover Letter</strong>

              <div
                style={{
                  marginTop: "8px",
                  padding: "12px",
                  background: "#f8fafc",
                  borderRadius: "6px",
                  whiteSpace: "pre-wrap",
                }}
              >
                {detailData.cover_letter || "-"}
              </div>
            </div>

            <div style={{ marginTop: "20px" }}>
              <strong>Internal Notes</strong>

              <div
                style={{
                  marginTop: "8px",
                  padding: "12px",
                  background: "#f8fafc",
                  borderRadius: "6px",
                  whiteSpace: "pre-wrap",
                }}
              >
                {detailData.internal_notes || "-"}
              </div>
            </div>

            <div
              style={{
                display: "flex",
                justifyContent: "flex-end",
                marginTop: "20px",
              }}
            >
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

      {editData && (
        <div style={styles.overlay}>
          <div style={styles.modal}>
            <h3>Edit Applicant</h3>

            <label>
              Internal Notes
            </label>

            <textarea
              value={
                editData.internal_notes
              }
              onChange={(e) =>
                setEditData({
                  ...editData,
                  internal_notes:
                    e.target.value,
                })
              }
              style={styles.textarea}
            />

            <label>Status</label>

            <select
              value={editData.status || "pending"}
              onChange={(e) =>
                setEditData({
                  ...editData,
                  status: e.target.value,
                })
              }
              style={styles.input}
            >
              {statusList.map((status: string) => (
                <option key={status} value={status}>
                  {status.charAt(0).toUpperCase() + status.slice(1)}
                </option>
              ))}
            </select>

            <div
              style={{
                display: "flex",
                gap: "10px",
                marginTop: "10px",
              }}
            >
              <button
                style={
                  styles.saveBtn
                }
                onClick={
                  handleUpdate
                }
              >
                Update
              </button>

              <button
                style={
                  styles.cancelBtn
                }
                onClick={() =>
                  setEditData(
                    null
                  )
                }
              >
                Cancel
              </button>
            </div>
          </div>
        </div>
      )}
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
  card: {
    background: "#fff",
    padding: "20px",
    borderRadius: "10px",
  },
  table: {
    width: "100%",
    minWidth: "1100px", 
    borderCollapse: "collapse",
  },
  header: {
    padding: "12px",
    background: "#f8fafc",
    textAlign: "left",
    fontSize: "12px",
  },
  cell: { padding: "12px", textAlign: "left", fontSize: "12px", verticalAlign: "middle" },
  
  // Added a clean wrapper to space out action buttons nicely
  actionWrapper: {
    display: "flex",
    flexWrap: "wrap",
    gap: "6px",
    alignItems: "center",
  },

  editBtn: {
    background: "orange",
    color: "#fff",
    border: "none",
     padding: "4px 8px",
    borderRadius: "4px",
    cursor: "pointer",
  },
  deleteBtn: {
    background: "red",
    color: "#fff",
    border: "none",
     padding: "4px 8px",
    borderRadius: "4px",
    cursor: "pointer",
  },
  pagination: { display: "flex", justifyContent: "center", alignItems: "center", gap: "10px", marginTop: "15px" },
  pageBtn:  { padding: "4px 8px", border: "none", borderRadius: "4px", cursor: "pointer", background: "#2563eb", color: "#fff", fontWeight: "600", fontSize: "12px" },
  pageInfo: { fontWeight: "600", color: "#475569", fontSize: "12px" },
  overlay: {
    position: "fixed",
    inset: 0,
    background: "rgba(0,0,0,0.4)",
    display: "flex",
    justifyContent: "center",
    alignItems: "center",
  },
  modal: {
    background: "#fff",
    padding: "20px",
    borderRadius: "10px",
    width: "450px",
  },
  input: {
    width: "100%",
    padding: "10px",
    marginBottom: "10px",
  },
  textarea: {
    width: "95%",
    minHeight: "120px",
    padding: "10px",
  },
  saveBtn: {
    background: "green",
    color: "#fff",
    border: "none",
    padding: "8px 12px",
  },
  cancelBtn: {
    background: "gray",
    color: "#fff",
    border: "none",
    padding: "8px 12px",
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
    fontSize: "12px",
    outline: "none",
  },

  clearBtn: {
    padding: "9px 14px",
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

  detailBtn: {
    background: "#3b82f6",
    color: "#fff",
    border: "none",
     padding: "4px 8px",
    borderRadius: "4px",
    cursor: "pointer",
  },

  detailGrid: {
    display: "flex",
    flexDirection: "column",
    gap: "12px",
  },

  detailRow: {
    display: "flex",
    justifyContent: "space-between",
    paddingBottom: "8px",
    borderBottom: "1px solid #e5e7eb",
  },
};
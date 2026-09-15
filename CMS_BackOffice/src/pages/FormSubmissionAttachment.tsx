import { useMemo, useState } from "react";
import Swal from "sweetalert2";
import LeftMenu from "../components/LeftMenu";
// import { useGetAllFormSubmissionAttachmentsQuery } from "../hooks/useFormSubmissionAttachment";
import { useGetRBACMenuQuery } from "../hooks/useRbacMenu";
import { FaSort, FaSortUp, FaSortDown } from "react-icons/fa";
import {
  useGetFormSubmissionAttachmentsQuery,
  useUpdateFormSubmissionAttachmentMutation,
  useDeleteFormSubmissionAttachmentMutation,
} from "../hooks/useFormSubmissionAttachment";
import { usePagination } from "../hooks/usePagination";
type SortField ="reference_no" | "full_name" | "form_title" | "field_key" | "file_path" | "original_name" | "mime_type" | "file_size" | "is_verified";
type SortDirection = "asc" | "desc" | null;

interface SortState {
  field: SortField | null;
  direction: SortDirection;
}

import type { FormSubmissionAttachmentType } from "../interfaces/FormSubmissionAttachmentType";

export default function FormSubmissionAttachment() {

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

    return allItems.find((i: any) => i.path === '/formsubmissionattachment')?.permissions
      || { create: false, read: false, update: false, delete: false };
  }, [rbacData, rbacLoading]);
  const [currentPage, setCurrentPage] = useState(1);
  const [editId, setEditId] = useState<number | null>(null);

  const [detailItem, setDetailItem] = useState<FormSubmissionAttachmentType | null>(null);
  const [searchQuery, setSearchQuery] = useState("");
  const [sort, setSort] = useState<SortState>({ field: null, direction: null });

  //   const { data: listdata = [] } = useGetAllFormSubmissionAttachmentsQuery();


  const [form, setForm] = useState({
    form_submission_id: "",
    field_key: "",
    is_verified: false,
    file_path: null as File | null,
  });

  const { data, isLoading } = useGetFormSubmissionAttachmentsQuery(currentPage);
  const updateMutation = useUpdateFormSubmissionAttachmentMutation();
  const deleteMutation = useDeleteFormSubmissionAttachmentMutation();

  const attachments = Array.isArray(data) ? data : data?.data || [];
  const PAGE_SIZE = 10;
  const processedAttachments = useMemo(() => {
    let list = [...attachments];

    // Search
    const q = searchQuery.trim().toLowerCase();

    if (q) {
      list = list.filter((item) =>
        [
          item.form_title?.en,
          item.field_key,
          item.original_name,
          item.reference_no,
          item.full_name
        ]
          .filter(Boolean)
          .some((value) =>
            String(value).toLowerCase().includes(q)
          )
      );
    }

    // Sort
    if (sort.field && sort.direction) {
      list.sort((a, b) => {
        let aVal: any = "";
        let bVal: any = "";

        switch (sort.field) {
          case "reference_no":
            aVal = a.reference_no ?? "";
            bVal = b.reference_no ?? "";
            break;
          case "full_name":
            aVal = a.full_name ?? "";
            bVal = b.full_name ?? "";
            break;
          case "form_title":
            aVal = a.form_title?.en ?? "";
            bVal = b.form_title?.en ?? "";
            break;

          case "field_key":
            aVal = a.field_key ?? "";
            bVal = b.field_key ?? "";
            break;

          case "file_path":
            aVal = a.file_path ?? "";
            bVal = b.file_path ?? "";
            break;

          case "original_name":
            aVal = a.original_name ?? "";
            bVal = b.original_name ?? "";
            break;

          case "mime_type":
            aVal = a.mime_type ?? "";
            bVal = b.mime_type ?? "";
            break;

          case "file_size":
            aVal = a.file_size ?? 0;
            bVal = b.file_size ?? 0;
            break;

          case "is_verified":
            aVal = a.is_verified ? 1 : 0;
            bVal = b.is_verified ? 1 : 0;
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
  }, [attachments, searchQuery, sort]);

  const { paginatedItems: paginatedData, totalPages, from } = usePagination(
    processedAttachments,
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

  const handleEdit = (item: FormSubmissionAttachmentType) => {
    setEditId(item.id);

    setForm({
      form_submission_id: String(item.form_submission_id),
      field_key: item.field_key,
      is_verified: item.is_verified,
      file_path: null,
    });
  };

  const handleUpdate = () => {
    if (!editId) return;

    const formData = new FormData();
    formData.append("form_submission_id", form.form_submission_id);
    formData.append("field_key", form.field_key);
    formData.append("is_verified", form.is_verified ? "1" : "0");

    if (form.file_path) {
      formData.append("file_path", form.file_path);
    }

    updateMutation.mutate(
      { id: editId, data: formData },
      {
        onSuccess: () => {
          Swal.fire("Success", "Updated Successfully", "success");
          setEditId(null);
        },
        onError: (error: any) => {
          const msg = error?.response?.data?.message;
          Swal.fire(
            "Error",
            typeof msg === "object" ? JSON.stringify(msg) : msg || "Update Failed",
            "error"
          );
        },
      }
    );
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
            Swal.fire({ title: "Deleted!", text: "The FormSubmissionAttachment has been deleted.", icon: "success", confirmButtonColor: "#2563eb" });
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
        <h2 style={styles.title}>Form Submission Attachments</h2>

        {/* Search bar */}
        <div style={styles.tableToolbar}>
          <input
            type="text"
            placeholder="Search by form title, field key, original name..."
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

        {/* TABLE */}
        {isLoading ? (
          <p>Loading...</p>
        ) : (

          <div style={styles.card}>
            <table style={styles.table}>
              <thead>
                <tr>
                  <th style={styles.th}>No.</th>
                  <th style={{ ...styles.th, ...styles.sortableHeader }} onClick={() => handleSort("reference_no")}>
                    <span style={styles.headerContent}>Reference No {getSortIcon("reference_no")}</span>
                  </th>
                  <th style={{ ...styles.th, ...styles.sortableHeader }} onClick={() => handleSort("full_name")}>
                    <span style={styles.headerContent}>Full Name {getSortIcon("full_name")}</span>
                  </th>
                  <th style={{ ...styles.th, ...styles.sortableHeader }} onClick={() => handleSort("form_title")}>
                    <span style={styles.headerContent}>Form Title {getSortIcon("form_title")}</span>
                  </th>
                  <th style={{ ...styles.th, ...styles.sortableHeader }} onClick={() => handleSort("field_key")}>
                    <span style={styles.headerContent}>Field Key {getSortIcon("field_key")}</span>
                  </th>
                  <th style={{ ...styles.th, ...styles.sortableHeader }} onClick={() => handleSort("file_path")}>
                    <span style={styles.headerContent}>File {getSortIcon("file_path")}</span>
                  </th>
                  <th style={{ ...styles.th, ...styles.sortableHeader }} onClick={() => handleSort("original_name")}>
                    <span style={styles.headerContent}>Original Name {getSortIcon("original_name")}</span>
                  </th>
                  <th style={{ ...styles.th, ...styles.sortableHeader }} onClick={() => handleSort("mime_type")}>
                    <span style={styles.headerContent}>Mime Type {getSortIcon("mime_type")}</span>
                  </th>
                  <th style={{ ...styles.th, ...styles.sortableHeader }} onClick={() => handleSort("file_size")}>
                    <span style={styles.headerContent}>File Size {getSortIcon("file_size")}</span>
                  </th>
                  <th style={{ ...styles.th, ...styles.sortableHeader }} onClick={() => handleSort("is_verified")}>
                    <span style={styles.headerContent}>Verified {getSortIcon("is_verified")}</span>
                  </th>
                  <th style={styles.th}>Action</th>
                </tr>
              </thead>

              <tbody>
                {paginatedData.map((item: FormSubmissionAttachmentType, index: number) => (
                  <tr key={item.id} style={styles.tr}>
                    <td style={styles.td}>{from + index}</td>
                    <td style={styles.td}>{item.reference_no ?? "-"} </td>
                    <td style={styles.td}>{item.full_name ?? "-"} </td>
                    <td style={styles.td}>{item.form_title?.en ?? "-"} </td>
                    <td style={styles.td}>{item.field_key}</td>
                    <td style={styles.td}><a href={item.file_path} target="_blank" rel="noreferrer">View</a></td>
                    <td style={styles.td}>{item.original_name}</td>
                    <td style={styles.td}>{item.mime_type}</td>
                    <td style={styles.td}>{(item.file_size / 1024).toFixed(2)} KB</td>

                    <td style={styles.td}>
                      <span
                        style={{
                          ...styles.badge,
                          background: item.is_verified ? "#dcfce7" : "#fee2e2",
                          color: item.is_verified ? "#166534" : "#991b1b",
                        }}
                      >
                        {item.is_verified ? "Yes" : "No"}
                      </span>
                    </td>

                    <td style={styles.td}>
                      <div style={{ display: "flex", gap: "5px" }}>
                        <button
                          style={styles.detailBtn}
                          onClick={() => setDetailItem(item)}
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
                          <button style={styles.deleteBtn} onClick={() => handleDelete(item.id)}>Delete</button>
                        )}
                      </div>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>

            {/* PAGINATION */}
            <div style={styles.pagination}>
              <button
                style={styles.pageBtn}
                disabled={currentPage === 1}
                onClick={() => setCurrentPage((p) => p - 1)}
              >
                Prev
              </button>

              <span style={styles.pageInfo}>
                Page {currentPage} of {totalPages}
              </span>

              <button
                style={styles.pageBtn}
                disabled={currentPage === totalPages}
                onClick={() => setCurrentPage((p) => p + 1)}
              >
                Next
              </button>
            </div>
          </div>
        )}

        {/* MODAL EDIT FORM */}
        {editId && (
          <div style={styles.modalOverlay}>
            <div style={styles.modalCard}>
              <h3 style={{ marginTop: 0, marginBottom: "15px" }}>Edit Attachment</h3>

              <div style={styles.formGroup}>
                <label>Field Key</label>
                <input
                  style={styles.input}
                  value={form.field_key}
                  onChange={(e) =>
                    setForm({ ...form, field_key: e.target.value })
                  }
                />
              </div>

              <div style={styles.formGroup}>
                <label>Upload File</label>
                <input
                  type="file"
                  style={styles.input}
                  onChange={(e) =>
                    setForm({
                      ...form,
                      file_path: e.target.files?.[0] || null,
                    })
                  }
                />
              </div>

              <label style={styles.checkbox}>
                <input
                  type="checkbox"
                  checked={form.is_verified}
                  onChange={(e) =>
                    setForm({ ...form, is_verified: e.target.checked })
                  }
                />
                Verified
              </label>

              <div style={{ marginTop: 20, display: "flex", justifyContent: "flex-end" }}>
                <button
                  style={styles.cancelBtn}
                  onClick={() => setEditId(null)}
                >
                  Cancel
                </button>
                <button style={styles.saveBtn} onClick={handleUpdate}>
                  {updateMutation.isPending ? "Updating..." : "Update"}
                </button>
              </div>
            </div>
          </div>
        )}

        {/* MODAL DETAIL VIEW */}
        {detailItem && (
          <div style={styles.modalOverlay}>
            <div style={styles.modalCard}>
              <h3 style={{ marginTop: 0, marginBottom: "20px" }}>Attachment Details</h3>

              <div style={styles.detailGrid}>
                <div style={styles.detailRow}>
                  <strong>No:</strong> <span>{detailItem.id}</span>
                </div>
                <div style={styles.detailRow}>
                  <strong>reference_no:</strong> <span>{detailItem.reference_no ?? "-"}</span>
                </div>
                <div style={styles.detailRow}>
                  <strong>full_name:</strong> <span>{detailItem.full_name ?? "-"}</span>
                </div>
                <div style={styles.detailRow}>
                  <strong>Form Title:</strong> <span>{detailItem.form_title?.en ?? "-"}</span>
                </div>
                <div style={styles.detailRow}>
                  <strong>Field Key:</strong> <span>{detailItem.field_key}</span>
                </div>
                <div style={styles.detailRow}>
                  <strong>Original Name:</strong> <span>{detailItem.original_name}</span>
                </div>
                <div style={styles.detailRow}>
                  <strong>Mime Type:</strong> <span>{detailItem.mime_type}</span>
                </div>
                <div style={styles.detailRow}>
                  <strong>File Size:</strong> <span>{(detailItem.file_size / 1024).toFixed(2)} KB</span>
                </div>
                <div style={styles.detailRow}>
                  <strong>Verified status:</strong>{" "}
                  <span
                    style={{
                      ...styles.badge,
                      background: detailItem.is_verified ? "#dcfce7" : "#fee2e2",
                      color: detailItem.is_verified ? "#166534" : "#991b1b",
                      display: "inline-block"
                    }}
                  >
                    {detailItem.is_verified ? "Verified" : "Unverified"}
                  </span>
                </div>
                <div style={styles.detailRow}>
                  <strong>File Link:</strong>{" "}
                  <a href={detailItem.file_path} target="_blank" rel="noreferrer">
                    View Uploaded File
                  </a>
                </div>
              </div>

              <div style={{ marginTop: 25, display: "flex", justifyContent: "flex-end" }}>
                <button
                  style={{ ...styles.cancelBtn, marginRight: 0 }}
                  onClick={() => setDetailItem(null)}
                >
                  Close
                </button>
              </div>
            </div>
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
    padding: "20px",
  },

  title: { fontSize: "24px", fontWeight: "bold", marginBottom: "20px", color: "#1f2937" },

  card: {
    background: "#fff",
    padding: "20px",
    borderRadius: "10px",
    boxShadow: "0 2px 8px rgba(0,0,0,0.05)",
  },

  table: {
    width: "100%",
    minWidth: "1100px", 
    borderCollapse: "collapse",
  },
  

  th: {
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

  tr: { transition: "background 0.15s" },

  td: { padding: "8px 12px", textAlign: "left", fontSize: "12px" },

  badge: {
    padding: "3px 8px",
    borderRadius: "6px",
    fontSize: "12px",
    fontWeight: "bold",
  },

  detailBtn: {
    background: "#3b82f6",
    color: "#fff",
    border: "none",
    padding: "6px 10px",
    borderRadius: "5px",
    cursor: "pointer",
  },

  editBtn: {
    background: "#f59e0b",
    color: "#fff",
    border: "none",
    padding: "6px 10px",
    borderRadius: "5px",
    cursor: "pointer",
  },

  deleteBtn: { background: "red", color: "#fff", border: "none", borderRadius: "4px", padding: "6px 10px", cursor: "pointer" },


   pagination: { display: "flex", justifyContent: "center", alignItems: "center", gap: "10px", marginTop: "15px" },
  pageBtn: { padding: "6px 14px", border: "none", borderRadius: "6px", cursor: "pointer", background: "#2563eb", color: "#fff", fontWeight: "600", fontSize: "12px" },
  pageInfo: { fontWeight: "600", color: "#475569", fontSize: "12px" },
  /* MODAL OVERLAY & CARD STYLES */
  modalOverlay: {
    position: "fixed",
    top: 0,
    left: 0,
    width: "100vw",
    height: "100vh",
    background: "rgba(0, 0, 0, 0.4)",
    display: "flex",
    justifyContent: "center",
    alignItems: "center",
    zIndex: 1000,
  },

  modalCard: {
    background: "#fff",
    padding: "25px",
    borderRadius: "10px",
    width: "100%",
    maxWidth: "500px",
    boxShadow: "0 10px 25px rgba(0,0,0,0.1)",
  },

  formGroup: {
    marginBottom: "15px",
    display: "flex",
    flexDirection: "column",
    gap: "5px",
  },

  input: {
    padding: "8px",
    border: "1px solid #cbd5e1",
    borderRadius: "6px",
  },

  checkbox: {
    display: "flex",
    gap: "8px",
    alignItems: "center",
    marginTop: "10px",
  },

  saveBtn: {
    background: "#16a34a",
    color: "#fff",
    border: "none",
    padding: "8px 16px",
    borderRadius: "6px",
    cursor: "pointer",
  },

  cancelBtn: {
    background: "#6b7280",
    color: "#fff",
    border: "none",
    padding: "8px 16px",
    borderRadius: "6px",
    marginRight: "10px",
    cursor: "pointer",
  },

  /* DETAIL MODAL INNER LAYOUT */
  detailGrid: {
    display: "flex",
    flexDirection: "column",
    gap: "12px",
  },

  detailRow: {
    display: "flex",
    justifyContent: "space-between",
    borderBottom: "1px dashed #e2e8f0",
    paddingBottom: "8px",
    fontSize: "14px",
    color: "#334155"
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
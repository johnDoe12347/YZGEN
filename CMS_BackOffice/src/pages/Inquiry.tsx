import { useMemo, useState } from "react";
import LeftMenu from "../components/LeftMenu";
import Swal from "sweetalert2";
import type { InquiryType } from "../interfaces/InquiryType";
import { useGetInquiryStatusQuery } from "../hooks/useLookup";
import { useGetRBACMenuQuery } from "../hooks/useRbacMenu";
import { FaSort, FaSortUp, FaSortDown } from "react-icons/fa";
import {
  useGetInquiriesQuery,
  useUpdateInquiryMutation,
  useDeleteInquiryMutation,
} from "../hooks/useInquiry";
import { useGetAllDepartmentsQuery } from "../hooks/useDepartments";
import { useGetAllUserRolesQuery } from "../hooks/useUserRole";
import { useGetAllRolesQuery } from "../hooks/useRole";
import { usePagination } from "../hooks/usePagination";

type SortField = "name" | "email" | "phone" | "subject" | "message" | "department" | "status";
type SortDirection = "asc" | "desc" | null;

interface SortState {
  field: SortField | null;
  direction: SortDirection;
}

type EditFormType = {
  id: number;
  status: string;
  internal_notes: string;
  message: string;
};

export default function Inquiry() {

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

    return allItems.find((i: any) => i.path === '/inquiry')?.permissions
      || { create: false, read: false, update: false, delete: false };
  }, [rbacData, rbacLoading]);

  const [currentPage, setCurrentPage] = useState(1);
  const [editData, setEditData] = useState<EditFormType | null>(null);
  const [searchQuery, setSearchQuery] = useState("");
  const [sort, setSort] = useState<SortState>({ field: null, direction: null });

  const { data, isLoading } = useGetInquiriesQuery(currentPage);
  const { data: statusList = [] } = useGetInquiryStatusQuery();
  const { data: departmentsData = [] } = useGetAllDepartmentsQuery();
  const { data: allUserRoles = [] } = useGetAllUserRolesQuery();
  const { data: allRoles = [] } = useGetAllRolesQuery();

  const updateMutation = useUpdateInquiryMutation();
  const deleteMutation = useDeleteInquiryMutation();
  const inquiries: InquiryType[] = Array.isArray(data) ? data : data?.data || [];
  const departments = Array.isArray(departmentsData) ? departmentsData : [];
  const isSystemUser = Number(user?.is_system_user || 0) === 1;
  const assignedRoleIds: number[] = Array.isArray(allUserRoles)
    ? allUserRoles
        .filter((ur: any) => ur.user_id === user?.id)
        .map((ur: any) => Number(ur.role_id))
    : [];
  const isRoleSystemUser = Array.isArray(allRoles)
    ? allRoles.some(
        (role: any) =>
          assignedRoleIds.includes(Number(role.id)) &&
          Number(role.is_system_role || 0) === 1
      )
    : false;
  const userDepartmentId = user?.department_id != null ? Number(user.department_id) : null;

  const visibleInquiries = useMemo(() => {
    if (isSystemUser || isRoleSystemUser) return inquiries;
    if (userDepartmentId != null) {
      return inquiries.filter(
        (item) => Number(item.department_id) === userDepartmentId
      );
    }
    return [];
  }, [inquiries, isSystemUser, isRoleSystemUser, userDepartmentId]);

  const PAGE_SIZE = 10;

  const processedInquiries = useMemo(() => {
    let list = [...visibleInquiries];
    const q = searchQuery.trim().toLowerCase();
    if (q) {
      list = list.filter(
        (p) =>
          (p.contact_name ?? "").toLowerCase().includes(q) ||
          (p.contact_email ?? "").toLowerCase().includes(q) ||
          (p.phone ?? "").toLowerCase().includes(q) ||
          (departments.find((d: any) => d.id === p.department_id)?.name_en ?? "").toLowerCase().includes(q)
      );
    }

    if (sort.field && sort.direction) {
      list.sort((a, b) => {
        let aVal: any = "";
        let bVal: any = "";
        switch (sort.field) {
          case "name":
            aVal = a.contact_name ?? "";
            bVal = b.contact_name ?? "";
            break;
          case "email":
            aVal = a.contact_email ?? "";
            bVal = b.contact_email ?? "";
            break;
          case "phone":
            aVal = a.phone ?? "";
            bVal = b.phone ?? "";
            break;
          case "subject":
            aVal = a.subject ?? "";
            bVal = b.subject ?? "";
            break;
          case "message":
            aVal = a.message ?? "";
            bVal = b.message ?? "";
            break;
          case "status":
            aVal = a.status ?? "";
            bVal = b.status ?? "";
            break;
          case "department":
            aVal = departments.find((d: any) => d.id === a.department_id)?.name_en ?? "";
            bVal = departments.find((d: any) => d.id === b.department_id)?.name_en ?? "";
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
  }, [inquiries, searchQuery, sort]);

  const { paginatedItems: paginatedData, totalPages, from } = usePagination(
    processedInquiries,
    currentPage,
    { pageSize: PAGE_SIZE, onPageChange: setCurrentPage }
  );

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
    item: InquiryType
  ) => {
    setEditData({
      id: item.id,
      status: item.status || "pending",
      internal_notes: item.internal_notes || "",
      message: item.message || "",
    });
  };

  const handleUpdate = async () => {
    if (!editData) return;

    const result = await Swal.fire({
      title: "Are you sure?",
      text: "Do you want to update this inquiry?",
      icon: "question",
      showCancelButton: true,
      confirmButtonText:
        "Yes, update it!",
      cancelButtonText: "Cancel",
    });

    if (!result.isConfirmed) return;

    try {
      await updateMutation.mutateAsync({
        id: editData.id,
        data: {
          status: editData.status || "pending",
          internal_notes:
            editData.internal_notes,
        },
      });

      setEditData(null);

      Swal.fire({
        icon: "success",
        title: "Updated!",
        text: "Inquiry updated successfully.",
        timer: 1500,
        showConfirmButton: false,
      });
    } catch (err: any) {
      Swal.fire({
        icon: "error",
        title: "Update Failed",
        text: err?.message || "Something went wrong",
      });
    }
  };

  return (
    <div style={styles.wrapper}>
      <LeftMenu />

      <div style={styles.page}>
        <h1 style={styles.title}>
          Inquiry Management
        </h1>
        {(permissions.read) && (
          <div style={styles.card}>
            {/* Search bar */}
            <div style={styles.tableToolbar}>
              <input
                type="text"
                placeholder="Search by name, email, or phone"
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
                      <th style={styles.tableHeader}>No</th>
                      <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("name")}>
                        <span style={styles.headerContent}> Name {getSortIcon("name")}</span>
                      </th>
                      <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("email")}>
                        <span style={styles.headerContent}> Email {getSortIcon("email")}</span>
                      </th>
                      <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("phone")}>
                        <span style={styles.headerContent}> Phone {getSortIcon("phone")}</span>
                      </th>
                      <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("subject")}>
                        <span style={styles.headerContent}> Subject {getSortIcon("subject")}</span>
                      </th>
                      <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("message")}>
                        <span style={styles.headerContent}> Message {getSortIcon("message")}</span>
                      </th>
                      <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("department")}>
                        <span style={styles.headerContent}> Inquiry To (Service/HelpDesk) {getSortIcon("department")}</span>
                      </th>
                      <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("status")}>
                        <span style={styles.headerContent}> Status {getSortIcon("status")}</span>
                      </th>
                      <th style={styles.tableHeader}>Action</th>
                    </tr>
                  </thead>

                  <tbody>
                    {paginatedData.map(
                      (item, index) => (
                        <tr key={item.id}>
                          <td style={styles.tableCell}>{from + index}</td>
                          <td style={styles.tableCell}>{item.contact_name}</td>
                          <td style={styles.tableCell}>{item.contact_email}</td>
                          <td style={styles.tableCell}>{item.phone}</td>
                          <td style={styles.tableCell}>{item.subject}</td>
                          <td style={styles.tableCell}>{item.message}</td>
                          <td style={styles.tableCell}>{departments.find((d: any) => d.id === item.department_id)?.name_en || "-"}</td>
                          <td style={styles.tableCell}>{item.status}</td>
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
                                  onClick={() => {
                                    Swal.fire({
                                      title: "Are you sure?",
                                      text: "This inquiry will be deleted permanently!",
                                      icon: "warning",
                                      showCancelButton: true,
                                      confirmButtonColor: "#ef4444",
                                      cancelButtonColor: "#6b7280",
                                      confirmButtonText: "Yes, delete it!",
                                    }).then(async (result) => {
                                      if (result.isConfirmed) {
                                        try {
                                          await deleteMutation.mutateAsync(item.id);

                                          Swal.fire({
                                            icon: "success",
                                            title: "Deleted!",
                                            text: "Inquiry deleted successfully.",
                                            timer: 1500,
                                            showConfirmButton: false,
                                          });
                                        } catch (err: any) {
                                          Swal.fire({
                                            icon: "error",
                                            title: "Delete Failed",
                                            text: err?.message || "Something went wrong",
                                          });
                                        }
                                      }
                                    });
                                  }}
                                >
                                  Delete
                                </button>
                              )}
                            </div>
                          </td>
                        </tr>
                      )
                    )}
                  </tbody>
                </table>

                <div
                  style={styles.pagination}
                >
                  <button
                    style={
                      styles.pageButton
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

                  <span style={styles.pageInfo}>
                    Page {currentPage} of{" "}
                    {totalPages}
                  </span>

                  <button
                    style={
                      styles.pageButton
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

      {editData && (
        <div style={styles.modalOverlay}>
          <div style={styles.modal}>
            <h3>Edit Inquiry</h3>

            <label>Message</label>
            <textarea
              value={editData.message}
              onChange={(e) =>
                setEditData({
                  ...editData,
                  message:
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
                gap: 10,
              }}
            >
              <button
                onClick={
                  handleUpdate
                }
                style={
                  styles.saveBtn
                }
              >
                Update
              </button>

              <button
                onClick={() =>
                  setEditData(
                    null
                  )
                }
                style={
                  styles.cancelBtn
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
    borderRadius: "12px",
  },
  table: {
    width: "100%",
    borderCollapse: "collapse",
  },
  tableHeader: {
    padding: "12px",
    background: "#f8fafc",
    textAlign: "left",
    fontSize: "12px" 
  },
  tableCell: {
    padding: "12px",
    borderBottom: "1px solid #eee",
    fontSize: "12px" 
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
    borderRadius: "4px",
    cursor: "pointer",
  },
  pagination: { display: "flex", justifyContent: "center", alignItems: "center", gap: "10px", marginTop: "15px" },
  pageButton: { padding: "6px 14px", border: "none", borderRadius: "6px", cursor: "pointer", background: "#2563eb", color: "#fff", fontWeight: "600", fontSize: "12px" },
  pageInfo: { fontWeight: "600", color: "#475569", fontSize: "12px" },
  modalOverlay: {
    position: "fixed",
    inset: 0,
    background: "rgba(0,0,0,0.4)",
    display: "flex",
    justifyContent: "center",
    alignItems: "center",
  },
  modal: {
    width: "500px",
    background: "#fff",
    padding: "20px",
    borderRadius: "10px",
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
    marginBottom: "10px",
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
    display: "flex",
    alignItems: "center",
    gap: "6px", // Space between Edit and Delete buttons
  },
};
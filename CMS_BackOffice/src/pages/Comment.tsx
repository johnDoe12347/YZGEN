import { useMemo, useState } from "react";
import LeftMenu from "../components/LeftMenu";
import type { CommentType } from "../interfaces/CommentType";
import type { UserType } from "../interfaces/UserType";
import type { PostType } from "../interfaces/PostType";
import { useGetCommentStatusQuery } from "../hooks/useLookup";
import Swal from "sweetalert2";
import { useGetRBACMenuQuery } from "../hooks/useRbacMenu";
import { FaSort, FaSortUp, FaSortDown } from "react-icons/fa";
import { usePagination } from "../hooks/usePagination";
import {
  useGetCommentsQuery,
  useUpdateCommentMutation,
  useDeleteCommentMutation,
} from "../hooks/useComment";

type SortField = "post_name" | "name" | "guest_name" | "content" | "status";
type SortDirection = "asc" | "desc" | null;

interface SortState {
  field: SortField | null;
  direction: SortDirection;
}


import { useGetAllUsersQuery } from "../hooks/useUser";
import { useGetAllPostsQuery } from "../hooks/usePost";

type EditFormType = {
  id: number;
  content: string;
  status: "commented" | "approved" | "rejected";
};

export default function Comment() {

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

    return allItems.find((i: any) => i.path === '/comment')?.permissions
      || { create: false, read: false, update: false, delete: false };
  }, [rbacData, rbacLoading]);

  const [currentPage, setCurrentPage] = useState(1);
  const [editData, setEditData] = useState<EditFormType | null>(null);
  const [searchQuery, setSearchQuery] = useState("");
  const [sort, setSort] = useState<SortState>({ field: null, direction: null });

  const { data: commentData, isLoading: commentLoading } = useGetCommentsQuery(currentPage);
  const { data: userData } = useGetAllUsersQuery();
  const { data: postData } = useGetAllPostsQuery();
  const { data: statusList = [] } = useGetCommentStatusQuery();


  const updateMutation = useUpdateCommentMutation();
  const deleteMutation = useDeleteCommentMutation();

  const comments: CommentType[] = Array.isArray(commentData) 
  ? commentData 
  : (commentData?.data || []);
  const users: UserType[] = userData?.data || userData || [];
  const posts: PostType[] = postData?.data || postData || [];
  const PAGE_SIZE = 10;

  const processedComments = useMemo(() => {
    let list = [...comments];
    const q = searchQuery.trim().toLowerCase();
    if (q) {
      list = list.filter(
        (p) =>
          (p.guest_name ?? "").toLowerCase().includes(q) ||
          (p.content ?? "").toLowerCase().includes(q)
      );
    }

    if (sort.field && sort.direction) {
      list.sort((a, b) => {
        let aVal: any = "";
        let bVal: any = "";
        switch (sort.field) {
          case "name":
            aVal = users.find(u => u.id === a.user_id)?.name ?? "";
            bVal = users.find(u => u.id === b.user_id)?.name ?? "";
            break;
          case "guest_name":
            aVal = a.guest_name ?? "";
            bVal = b.guest_name ?? "";
            break;
          case "content":
            aVal = a.content ?? "";
            bVal = b.content ?? "";
            break;
          case "status":
            aVal = a.status ?? "";
            bVal = b.status ?? "";
            break;

          case "post_name":
            aVal = posts.find((post: any) => post.id === a.post_id)?.title_en ?? "";
            bVal = posts.find((post: any) => post.id === b.post_id)?.title_en ?? "";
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
  }, [comments, searchQuery, sort, posts]);

  const { paginatedItems: paginatedData, totalPages, from } = usePagination(
    processedComments,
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


  const userMap = new Map<number, UserType>();
  users.forEach((u) => userMap.set(u.id, u));

  const postMap = new Map<number, any>();
  posts.forEach((p) => postMap.set(p.id, p));

  const handleEdit = (item: CommentType) => {
    setEditData({
      id: item.id,
      content: item.content,
      status: item.status,
    });
  };

  const handleUpdate = async () => {
    if (!editData) return;

    const result = await Swal.fire({
      title: "Are you sure?",
      text: "Do you want to update this comment?",
      icon: "question",
      showCancelButton: true,
      confirmButtonColor: "#2563eb",
      cancelButtonColor: "#6b7280",
      confirmButtonText: "Yes, update it!",
      cancelButtonText: "Cancel",
    });

    if (!result.isConfirmed) return;

    try {
      await updateMutation.mutateAsync({
        id: editData.id,
        data: {
          content: editData.content,
          status: editData.status,
        },
      });

      setEditData(null);

      Swal.fire({
        icon: "success",
        title: "Updated!",
        text: "Comment updated successfully.",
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
        <h1 style={styles.title}>Comments Management</h1>
        {(permissions.read) && (
          <div style={styles.card}>
            {/* Search bar */}
            <div style={styles.tableToolbar}>
              <input
                type="text"
                placeholder="Search by guest name and content"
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
            {commentLoading ? (
              <p>Loading...</p>
            ) : (
              <>
                <table style={styles.table}>
                  <thead>
                    <tr>
                      <th style={styles.tableheader}>No.</th>
                      <th
                        style={{ ...styles.tableheader, ...styles.sortableHeader }}
                        onClick={() => handleSort("post_name")}
                      >
                        <span style={styles.headerContent}>
                          Post {getSortIcon("post_name")}
                        </span>
                      </th>
                      <th style={{ ...styles.tableheader, ...styles.sortableHeader }} onClick={() => handleSort("name")}>
                        <span style={styles.headerContent}>User{getSortIcon("name")}</span>
                      </th>
                      <th style={{ ...styles.tableheader, ...styles.sortableHeader }} onClick={() => handleSort("guest_name")}>
                        <span style={styles.headerContent}>Guest Name{getSortIcon("guest_name")}</span>
                      </th>
                      <th style={{ ...styles.tableheader, ...styles.sortableHeader }} onClick={() => handleSort("content")}>
                        <span style={styles.headerContent}>Content{getSortIcon("content")}</span>
                      </th>
                      <th style={{ ...styles.tableheader, ...styles.sortableHeader }} onClick={() => handleSort("status")}>
                        <span style={styles.headerContent}>Status{getSortIcon("status")}</span>
                      </th>
                      <th style={styles.tableheader}>Action</th>
                    </tr>
                  </thead>

                  <tbody>
                    {paginatedData.map((item, index) => {
                      const user = item.user_id
                        ? userMap.get(item.user_id)
                        : null;

                      return (
                        <tr key={item.id}>
                          <td style={styles.tableCell}>{from + index}</td>
                          <td style={styles.tableCell} dangerouslySetInnerHTML={{ __html: postMap.get(item.post_id)?.title_en || postMap.get(item.post_id)?.title_en || "-" }} />

                          {/* HERE IS THE BINDING */}
                          <td style={styles.tableCell}>{user ? user.name : "-"}</td>
                          <td style={styles.tableCell}>{item.guest_name}</td>
                          <td style={styles.tableCell}>{item.content}</td>
                          <td style={styles.tableCell}>{item.status}</td>

                          <td style={styles.tableCell}>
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
                                    text: "This comment will be deleted permanently!",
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
                                          text: "Comment deleted successfully.",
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
                          </td>
                        </tr>
                      );
                    })}
                  </tbody>
                </table>

                {/* PAGINATION */}
                <div style={styles.pagination}>
                  <button
                    disabled={currentPage === 1}
                    onClick={() => setCurrentPage((p) => p - 1)}
                    style={styles.pageButton}
                  >
                    Prev
                  </button>

                  <span style={styles.pageInfo}>
                    Page {currentPage} / {totalPages}
                  </span>

                  <button
                    disabled={currentPage === totalPages}
                    onClick={() => setCurrentPage((p) => p + 1)}
                    style={styles.pageButton}
                  >
                    Next
                  </button>
                </div>
              </>
            )}
          </div>
        )}
      </div>

      {/* MODAL (unchanged) */}
      {editData && (
        <div style={styles.modalOverlay}>
          <div style={styles.modal}>
            <h3>Edit Comment</h3>

            <textarea
              value={editData.content}
              onChange={(e) =>
                setEditData({ ...editData, content: e.target.value })
              }
              style={styles.textarea}
              readOnly
            />

            <select
              value={editData.status}
              onChange={(e) =>
                setEditData({
                  ...editData,
                  status: e.target.value as EditFormType["status"],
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

            <div style={{ display: "flex", gap: 10 }}>
              <button onClick={handleUpdate} style={styles.saveBtn}>
                Update
              </button>

              <button
                onClick={() => setEditData(null)}
                style={styles.cancelBtn}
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
/* STYLE */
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
    boxShadow: "0 2px 10px rgba(0,0,0,0.1)",
  },

  table: {
    width: "100%",
    borderCollapse: "collapse",
  },

  tableheader: {
    padding: "12px",
    textAlign: "left",
    backgroundColor: "#f8fafc",
    fontWeight: "600",
    fontSize: "12px" 
  },

  tableCell: {
    padding: "12px",
    textAlign: "left",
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
    cursor: "pointer",
    borderRadius: "4px",
    padding: "4px 8px",
  },

  pagination: { display: "flex", justifyContent: "center", alignItems: "center", gap: "10px", marginTop: "15px" },
  pageButton: { padding: "6px 14px", border: "none", borderRadius: "6px", cursor: "pointer", background: "#2563eb", color: "#fff", fontWeight: "600", fontSize: "12px" },
  pageInfo: { fontWeight: "600", color: "#475569", fontSize: "12px" },

  modalOverlay: {
    position: "fixed",
    top: 0,
    left: 0,
    right: 0,
    bottom: 0,
    background: "rgba(0,0,0,0.4)",
    display: "flex",
    justifyContent: "center",
    alignItems: "center",
  },

  modal: {
    background: "#fff",
    padding: "20px",
    borderRadius: "10px",
    width: "700px",
  },

  textarea: {
    width: "95%",
    minHeight: "120px",
    marginBottom: "10px",
    padding: "10px",
    border: "1px solid #ccc",
    borderRadius: "6px",
  },

  input: {
    width: "100%",
    padding: "10px",
    marginBottom: "10px",
    border: "1px solid #ccc",
    borderRadius: "6px",
  },

  saveBtn: {
    background: "green",
    color: "#fff",
    padding: "8px 12px",
    border: "none",
    borderRadius: "6px",
    cursor: "pointer",
  },

  cancelBtn: {
    background: "gray",
    color: "#fff",
    padding: "8px 12px",
    border: "none",
    borderRadius: "6px",
    cursor: "pointer",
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
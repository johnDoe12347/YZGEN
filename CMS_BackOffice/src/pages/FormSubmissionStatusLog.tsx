import { useMemo, useState } from "react";
import LeftMenu from "../components/LeftMenu";
import { useGetFormSubmissionStstusLogQuery } from "../hooks/useFormSubmissionStatusLog";
import type { FormSubmissionStatusLogType } from "../interfaces/FormSubmissionStatusLogType";
import { FaSort, FaSortUp, FaSortDown } from "react-icons/fa";
import { usePagination } from "../hooks/usePagination";
export default function FormSubmissionStatusLog() {
  const [currentPage, setCurrentPage] = useState(1);

  type SortField = "form_submission_id" | "from_status" | "to_status" | "internal_note" | "changed_by" | "changed_at" |"full_name" | "reference_no";
  type SortDirection = "asc" | "desc" | null;

  interface SortState {
    field: SortField | null;
    direction: SortDirection;
  }

  // Using your custom hook execution flow directly
  const { data: logsData, isLoading } = useGetFormSubmissionStstusLogQuery(currentPage);

  // Safely mapping response structure wrappers
  const logs: FormSubmissionStatusLogType[] = Array.isArray(logsData) ? logsData : [];
  const [searchQuery, setSearchQuery] = useState("");
  const [sort, setSort] = useState<SortState>({ field: null, direction: null });
  const PAGE_SIZE = 10;
  const fromIndex = logsData?.from || 1;
  const processedLogs = useMemo(() => {
    let list = [...logs];

    const q = searchQuery.trim().toLowerCase();

    // Search by form_submission_id and from_status
    if (q) {
      list = list.filter((item) =>
        [
          item.form_submission_id,
          item.from_status,
          item.reference_no,
          item.full_name,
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
          case "form_submission_id":
            aVal = a.form_submission_id ?? 0;
            bVal = b.form_submission_id ?? 0;
            break;

          case "from_status":
            aVal = a.from_status ?? "";
            bVal = b.from_status ?? "";
            break;

          case "to_status":
            aVal = a.to_status ?? "";
            bVal = b.to_status ?? "";
            break;

          case "internal_note":
            aVal = a.internal_note ?? "";
            bVal = b.internal_note ?? "";
            break;

          case "changed_by":
            aVal = a.changed_by ?? 0;
            bVal = b.changed_by ?? 0;
            break;
          
          case "reference_no":
            aVal = a.reference_no ?? "";
            bVal = b.reference_no ?? "";
            break;
          case "full_name":
            aVal = a.full_name ?? "";
            bVal = b.full_name ?? "";
            break;

          case "changed_at":
            aVal = a.changed_at
              ? new Date(a.changed_at).getTime()
              : 0;
            bVal = b.changed_at
              ? new Date(b.changed_at).getTime()
              : 0;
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
  }, [logs, searchQuery, sort]);

  const { paginatedItems: paginatedData, totalPages } = usePagination(
      processedLogs,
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

  // Helper badge color coordinator for status shifts
  const getStatusStyle = (status: string) => {
    if (!status) return { background: "#f1f5f9", color: "#475569" };
    const normalize = status.toLowerCase();
    if (normalize === "approved" || normalize === "verified" || normalize === "replied") {
      return { background: "#dcfce7", color: "#15803d" };
    }
    if (normalize === "pending" || normalize === "processing") {
      return { background: "#fef3c7", color: "#92400e" };
    }
    if (normalize === "rejected" || normalize === "cancelled") {
      return { background: "#fee2e2", color: "#b91c1c" };
    }
    return { background: "#f1f5f9", color: "#475569" };
  };

  return (
    <div style={styles.wrapper}>
      <LeftMenu />

      <div style={styles.page}>
        <h1 style={styles.title}>Form Submission Status Logs</h1>

        <div style={styles.tableCard}>
          {/* Search bar */}
          <div style={styles.tableToolbar}>
            <input
              type="text"
              placeholder="Search by referenceno,fullname,form status..."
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
            <p>Loading transition logs trail details...</p>
          ) : logs.length === 0 ? (
            <p style={{ color: "#64748b" }}>No status historical changes logged yet.</p>
          ) : (
            <>
              <table style={styles.table}>
                <thead>
                  <tr>
                    <th style={styles.tableheader}>No.</th>
                    <th style={{ ...styles.tableheader, ...styles.sortableHeader }} onClick={() => handleSort("reference_no")}>
                    <span style={styles.headerContent}>Reference No {getSortIcon("reference_no")}</span>
                    </th>
                    <th style={{ ...styles.tableheader, ...styles.sortableHeader }} onClick={() => handleSort("full_name")}>
                      <span style={styles.headerContent}>Full Name {getSortIcon("full_name")}</span>
                    </th>
                    <th style={{ ...styles.tableheader, ...styles.sortableHeader }} onClick={() => handleSort("from_status")}>
                      <span style={styles.headerContent}>Form Status {getSortIcon("from_status")}</span>
                    </th>
                    <th style={{ ...styles.tableheader, ...styles.sortableHeader }} onClick={() => handleSort("internal_note")}>
                      <span style={styles.headerContent}>Internal Note {getSortIcon("internal_note")}</span>
                    </th>
                    <th style={{ ...styles.tableheader, ...styles.sortableHeader }} onClick={() => handleSort("changed_by")}>
                      <span style={styles.headerContent}>Changed By {getSortIcon("changed_by")}</span>
                    </th>
                    <th style={{ ...styles.tableheader, ...styles.sortableHeader }} onClick={() => handleSort("changed_at")}>
                      <span style={styles.headerContent}>Changed At {getSortIcon("changed_at")}</span>
                    </th>
                  </tr>
                </thead>
                <tbody>
                  {paginatedData.map((item, index) => (
                    <tr key={item.id} style={{ borderBottom: "1px solid #e2e8f0" }}>
                      <td style={styles.tableCell}>{fromIndex + index}</td>
                      <td style={styles.tableCell}>
                        <td style={styles.td}>{item.reference_no ?? "-"} </td>
                      </td>
                      <td style={styles.tableCell}>
                        <td style={styles.td}>{item.full_name ?? "-"} </td>
                      </td>
                      <td style={styles.tableCell}>
                        <span style={{ ...styles.statusBadge, ...getStatusStyle(item.from_status) }}>
                          {item.from_status || "INITIAL"}
                        </span>
                        <span style={{ margin: "0 8px", color: "#94a3b8", fontWeight: "bold" }}>→</span>
                        <span style={{ ...styles.statusBadge, ...getStatusStyle(item.to_status) }}>
                          {item.to_status}
                        </span>
                      </td>
                      <td style={styles.tableCell}>
                        <span style={item.internal_note ? styles.noteText : styles.emptyNote}>
                          {item.internal_note || "No internal context provided."}
                        </span>
                      </td>
                      <td style={styles.tableCell}>
                        <code style={styles.userCode}>{item.changed_by_name}</code>
                      </td>
                      <td style={styles.tableCell}>
                        <span style={{ fontSize: "13px", color: "#64748b" }}>
                          {item.changed_at ? new Date(item.changed_at).toLocaleString() : ""}
                        </span>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>

              {/* PAGINATION PANEL FOOTER */}
              <div style={styles.pagination}>
                <button
                  style={styles.pageButton}
                  disabled={currentPage === 1}
                  onClick={() => setCurrentPage((prev) => prev - 1)}
                >
                  Prev
                </button>
                <span style={styles.pageInfo}>
                  Page {currentPage} of {totalPages}
                </span>
                <button
                  style={styles.pageButton}
                  disabled={currentPage === totalPages}
                  onClick={() => setCurrentPage((prev) => prev + 1)}
                >
                  Next
                </button>
              </div>
            </>
          )}
        </div>
      </div>
    </div>
  );
}

const styles: any = {
  wrapper: { display: "flex", minHeight: "100vh", background: "#f1f5f9", fontFamily: "sans-serif" },
  page: { flex: 1, padding: "30px" },
  title: { fontSize: "24px", fontWeight: "bold", marginBottom: "20px", color: "#1f2937" },
  tableCard: { background: "#fff", padding: "20px", borderRadius: "12px", boxShadow: "0 2px 10px rgba(0,0,0,0.05)" },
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
  statusBadge: { padding: "4px 10px", borderRadius: "6px", fontWeight: "600", fontSize: "12px", display: "inline-block", textTransform: "uppercase" },
  noteText: { color: "#475569" },
  emptyNote: { color: "#94a3b8", fontStyle: "italic" },
  userCode: { background: "#f1f5f9", padding: "2px 6px", borderRadius: "4px", fontSize: "12px", color: "#0f172a", fontWeight: "600" },
  pagination: { display: "flex", justifyContent: "center", alignItems: "center", gap: "10px", marginTop: "15px" },
  pageButton: { padding: "6px 14px", border: "none", borderRadius: "6px", cursor: "pointer", background: "#2563eb", color: "#fff", fontWeight: "600", fontSize: "12px" },
  pageInfo: { fontWeight: "600", color: "#475569", fontSize: "12px" },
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
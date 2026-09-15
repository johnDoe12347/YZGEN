import { useState, useMemo, useRef } from "react";
import LeftMenu from "../components/LeftMenu";
import type { MenuType } from "../interfaces/MenuType";
import { useGetMenuRouteQuery } from "../hooks/useLookup";
import { useGetMenuStatusQuery } from "../hooks/useLookup";
import { useTemplateNoQuery } from "../hooks/useLookup";
import ImageInput from "../components/ImageInput";
import Swal from "sweetalert2";
import { FaSort, FaSortUp, FaSortDown } from "react-icons/fa";
import { useGetRBACMenuQuery } from "../hooks/useRbacMenu";
import {
  useCreateMenuMutation,
  useDeleteMenuMutation,
  useGetMenusQuery,
  useUpdateMenuMutation,
  useRemoveFileMutation,
} from "../hooks/useMenu";
import { usePagination } from "../hooks/usePagination"
type SortField = "name_en" | "slug" | "menu_route" | "status" | "is_left_menu" | "template_no" | "sort_order"|"footer_sort_order"|"is_show_on_footer";
type SortDirection = "asc" | "desc" | null;

interface SortState {
  field: SortField | null;
  direction: SortDirection;
}

export default function Menu() {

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

    return allItems.find((i: any) => i.path === '/menu')?.permissions
      || { create: false, read: false, update: false, delete: false };
  }, [rbacData, rbacLoading]);

  const [form, setForm] = useState<{
    name_en: string;
    name_my: string;
    name_ch: string;
    slug: string;
    menu_route: string;
    icon_class_name: File | string | null;
    status: string;
    is_left_menu: string;
    sort_order: number;
    template_no: string;
    footer_sort_order:number;
    is_show_on_footer:string;
  }>({
    name_en: "",
    name_my: "",
    name_ch: "",
    slug: "",
    menu_route: "",
    icon_class_name: null,
    status: "draft",
    is_left_menu: "0",
    sort_order: 0,
    template_no: "",
    footer_sort_order:0,
    is_show_on_footer:"0",
  });

  const [errors, setErrors] = useState({
    name_en: "",
    name_my: "",
    name_ch: "",
    slug: "",
    menu_route: "",
    sort_order: "",
    template_no: "",
  });

  const [editId, setEditId] = useState<number | null>(null);
  const [currentPage, setCurrentPage] = useState(1);
  const [imagePreview, setImagePreview] = useState<string | null>(null);

  // ── Search & Sort state ──────────────────────────────────────────────────
  const [searchQuery, setSearchQuery] = useState("");
  const [sort, setSort] = useState<SortState>({ field: null, direction: null });

  const { data, isLoading } = useGetMenusQuery(currentPage);
  const { data: menuRoute = [] } = useGetMenuRouteQuery();
  const { data: templateNo = [] } = useTemplateNoQuery();
  const { data: statusList = [] } = useGetMenuStatusQuery();

  const createMutation = useCreateMenuMutation();
  const updateMutation = useUpdateMenuMutation();
  const deleteMutation = useDeleteMenuMutation();
  const removeFileMutation = useRemoveFileMutation();

  const menus = Array.isArray(data) ? data : data?.data || [];
  const PAGE_SIZE = 10;

  const processedMenus = useMemo(() => {
    let list: MenuType[] = [...menus];

    // 1. Search — filter by name_en or slug
    const q = searchQuery.trim().toLowerCase();
    if (q) {
      list = list.filter(
        (m) =>
          m.name_en.toLowerCase().includes(q) ||
          m.slug.toLowerCase().includes(q) ||
          m.menu_route.toLowerCase().includes(q)
      );
    }

    // 2. Sort
    if (sort.field && sort.direction) {
      list.sort((a, b) => {
        let aVal: any = "";
        let bVal: any = "";

        if (sort.field === "name_en") { aVal = a.name_en; bVal = b.name_en; }
        // if (sort.field === "slug") { aVal = a.slug; bVal = b.slug; }
        if (sort.field === "menu_route") { aVal = a.menu_route; bVal = b.menu_route; }
        if (sort.field === "status") { aVal = a.status; bVal = b.status; }
        if (sort.field === "is_left_menu") { aVal = a.is_left_menu; bVal = b.is_left_menu; }
        if (sort.field === "template_no") { aVal = Number(a.template_no ?? 0); bVal = Number(b.template_no ?? 0); }
        if (sort.field === "sort_order") { aVal = Number(a.sort_order); bVal = Number(b.sort_order); }
        if (sort.field === "footer_sort_order") { aVal = Number(a.footer_sort_order); bVal = Number(b.footer_sort_order); }
        if (sort.field === "is_show_on_footer") { aVal = a.is_show_on_footer; bVal = b.is_show_on_footer; }
        if (typeof aVal === "number" && typeof bVal === "number") {
          return sort.direction === "asc" ? aVal - bVal : bVal - aVal;
        }

        const cmp = String(aVal).localeCompare(String(bVal));
        return sort.direction === "asc" ? cmp : -cmp;
      });
    }

    return list;
  }, [menus, searchQuery, sort]);

   const { paginatedItems: paginatedData, totalPages, from } = usePagination(
      processedMenus,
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

  const getImageUrl = (path: any) => {
    if (!path || typeof path !== "string") return "";
    if (path.startsWith("http")) return path;
    return `${import.meta.env.VITE_API_URL}/storage/${path}`;
  };

  const handleRemoveImage = (field: keyof typeof form, column: string) => {
    if (!editId) {
      setForm((prev) => ({ ...prev, [field]: null }));
      setImagePreview(null);
      return;
    }

    Swal.fire({
      title: "Remove Image?",
      text: "This image will be removed permanently.",
      icon: "warning",
      showCancelButton: true,
      confirmButtonColor: "#ef4444",
      cancelButtonColor: "#6b7280",
      confirmButtonText: "Yes, remove it",
    }).then((result) => {
      if (!result.isConfirmed) return;

      removeFileMutation.mutate(
        { id: editId, module: "menu", column },
        {
          onSuccess: () => {
            setForm((prev) => ({ ...prev, [field]: null }));
            setImagePreview(null);
            Swal.fire({ title: "Removed!", text: "Image removed successfully.", icon: "success", confirmButtonColor: "#2563eb" });
          },
          onError: () => {
            Swal.fire({ title: "Error!", text: "Failed to remove image.", icon: "error", confirmButtonColor: "#2563eb" });
          },
        }
      );
    });
  };

  const validate = () => {
    let valid = true;
    const error = { name_en: "", name_my: "", name_ch: "", slug: "", menu_route: "", sort_order: "", template_no: "" };

    if (!form.name_en.trim()) { error.name_en = "Menu Name (English) is required"; valid = false; }
    if (!form.slug.trim()) { error.slug = "Slug is required"; valid = false; }
    if (!form.menu_route.trim()) { error.menu_route = "Menu Route is required"; valid = false; }
    if (!form.template_no || !String(form.template_no).trim()) {
      error.template_no = "Please Select Template Number";
      valid = false;
    }

    const duplicateName = menus.some((item: MenuType) => item.name_en.toLowerCase() === form.name_en.toLowerCase() && item.id !== editId);
    const duplicateNameMy = menus.some((item: MenuType) => item.name_my?.toLowerCase() === form.name_my.toLowerCase() && item.id !== editId);
    const duplicateNameCh = menus.some((item: MenuType) => item.name_ch?.toLowerCase() === form.name_ch.toLowerCase() && item.id !== editId);
    const duplicateSlug = menus.some((item: MenuType) => item.slug.toLowerCase() === form.slug.toLowerCase() && item.id !== editId);
    //const duplicateSortOrder = menus.some((item: MenuType) => Number(item.sort_order) === Number(form.sort_order) && item.id !== editId);

    if (duplicateName) { error.name_en = "Menu Name already exists"; valid = false; }
    if (duplicateNameMy) { error.name_my = "Menu Name (Myanmar) already exists"; valid = false; }
    if (duplicateNameCh) { error.name_ch = "Menu Name (Chinese) already exists"; valid = false; }
    if (duplicateSlug) { error.slug = "Slug already exists"; valid = false; }
    // if (duplicateSortOrder) { error.sort_order = "Sort order already exists"; valid = false; }

    setErrors(error);
    return valid;
  };

  const resetForm = () => {
    setEditId(null);
    setImagePreview(null);
    setForm({
      name_en: "", name_my: "", name_ch: "", slug: "", menu_route: "",
      icon_class_name: "", is_left_menu: "0", status: "draft", sort_order: 0, template_no: "",
      footer_sort_order:0,is_show_on_footer:"0"
    });
    setErrors({ name_en: "", name_my: "", name_ch: "", menu_route: "", slug: "", sort_order: "", template_no: "" });
  };

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    if (!validate()) return;


    const payload = { ...form, is_left_menu: form.is_left_menu === "1",is_show_on_footer: form.is_show_on_footer === "1"};

    if (editId) {
      updateMutation.mutate(
        { id: editId, data: payload },
        {
          onSuccess: () => {
            resetForm();
            Swal.fire({ icon: "success", title: "Updated", text: "Menu updated successfully" })
              // .then((r) => { if (r.isConfirmed) window.location.reload(); });
          },
        }
      );
    } else {
      createMutation.mutate(payload, {
        onSuccess: () => {
          resetForm();
          Swal.fire({ icon: "success", title: "Created", text: "Menu created successfully" })
            // .then((r) => { if (r.isConfirmed) window.location.reload(); });
        },
      });
    }
  };

   const pageContainerRef = useRef<HTMLDivElement>(null);

  const handleEdit = (item: MenuType) => {
  setEditId(item.id);
  
  setForm({
    name_en: item.name_en ?? "",
    name_my: item.name_my ?? "",
    name_ch: item.name_ch ?? "",
    slug: item.slug ?? "",
    menu_route: item.menu_route ?? "",
    icon_class_name: item.icon_class_name ?? null,
    is_left_menu: item.is_left_menu ? "1" : "0",
    status: item.status ?? "draft",
    sort_order: item.sort_order ?? 0,
    template_no: item.template_no ?? "",
    footer_sort_order: item.footer_sort_order ?? 0,
    is_show_on_footer: item.is_show_on_footer ? "1" : "0",
  });

  setImagePreview(item.icon_class_name ? getImageUrl(item.icon_class_name) : null);
  if (pageContainerRef.current) {
    pageContainerRef.current.scrollTo({ top: 0, behavior: "smooth" });
  }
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
            Swal.fire({ title: "Deleted!", text: "The menu has been deleted.", icon: "success", confirmButtonColor: "#2563eb" });
          },
        });
      }
    });
  };

  return (
    <div style={styles.wrapper}>
      <LeftMenu />

      <div ref={pageContainerRef} style={styles.page}>
        <h1 style={styles.title}>{editId ? "Update Menu" : "Menu Management"}</h1>

        {/* ── Form Card ── */}
        {(permissions.create || editId) && (
          <div style={styles.card}>
            <form onSubmit={handleSubmit} style={styles.form}>

              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>Menu Name (English) <span style={{ color: "red" }}>*</span></label>
                  <input value={form.name_en} onChange={(e) => setForm({ ...form, name_en: e.target.value })} style={styles.input} />
                  {errors.name_en && <span style={styles.error}>{errors.name_en}</span>}
                </div>

                <div style={styles.formGroup}>
                  <label style={styles.label}>Menu Name (Myanmar)</label>
                  <input value={form.name_my} onChange={(e) => setForm({ ...form, name_my: e.target.value })} style={styles.input} />
                  {errors.name_my && <span style={styles.error}>{errors.name_my}</span>}
                </div>
              </div>

              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>Menu Name (Chinese)</label>
                  <input value={form.name_ch} onChange={(e) => setForm({ ...form, name_ch: e.target.value })} style={styles.input} />
                  {errors.name_ch && <span style={styles.error}>{errors.name_ch}</span>}
                </div>

                <div style={styles.formGroup}>
                  <label style={styles.label}>Slug <span style={{ color: "red" }}>*</span></label>
                  <input value={form.slug} onChange={(e) => setForm({ ...form, slug: e.target.value })} style={styles.input} />
                  {errors.slug && <span style={styles.error}>{errors.slug}</span>}
                </div>
              </div>

              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>Menu Route <span style={{ color: "red" }}>*</span></label>
                  <select
                    value={form.menu_route}
                    onChange={(e) => setForm({ ...form, menu_route: e.target.value })}
                    style={{ ...styles.input, borderColor: errors.menu_route ? "red" : "#ccc" }}
                  >
                    <option value="/">Select Menu Route</option>
                    {menuRoute.map((d: string, i: number) => (
                      <option key={i} value={d}>{d.replace("_", " ")}</option>
                    ))}
                  </select>
                  {errors.menu_route && <span style={styles.error}>{errors.menu_route}</span>}
                </div>

                <div style={styles.formGroup}>
                  <ImageInput
                    label="Icon File (jpg,jpeg,png,webp,svg)[Max:5MB]"
                    file={form.icon_class_name instanceof File ? form.icon_class_name : null}
                    preview={imagePreview || ""}
                    onChange={(file) => {
                      setForm({ ...form, icon_class_name: file });
                      setImagePreview(file ? URL.createObjectURL(file) : null);
                    }}
                    onRemove={() => handleRemoveImage("icon_class_name", "icon_class_name")}
                  />
                </div>
              </div>

              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>Left Menu</label>
                  <select value={form.is_left_menu} onChange={(e) => setForm({ ...form, is_left_menu: e.target.value })} style={styles.input}>
                    <option value="0">No</option>
                    <option value="1">Yes</option>
                  </select>
                </div>

                <div style={styles.formGroup}>
                  <label style={styles.label}>Status</label>
                  <select
                    value={form.status}
                    onChange={(e) => setForm({ ...form, status: e.target.value })}
                    style={styles.input}
                  >
                    {statusList.map((status: string) => (
                      <option key={status} value={status}>
                        {status.charAt(0).toUpperCase() + status.slice(1)}
                      </option>
                    ))}
                  </select>
                </div>
              </div>

              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>Sort Order</label>
                  <input
                    type="number"
                    value={form.sort_order}
                    onChange={(e) => setForm({ ...form, sort_order: parseInt(e.target.value) || 0 })}
                    style={styles.input}
                  />
                  {errors.sort_order && <span style={styles.error}>{errors.sort_order}</span>}
                </div>

                <div style={styles.formGroup}>
                  <label style={styles.label}>Template No <span style={{ color: "red" }}>*</span></label>
                  <select
                    value={form.template_no}
                    onChange={(e) => setForm({ ...form, template_no: e.target.value })}
                    style={{ ...styles.input, borderColor: errors.template_no ? "red" : "#ccc" }}
                  >
                    <option value="">Select Template No</option>

                    {templateNo.map((d: any, i: number) => (
                      <option key={i} value={d.value}>
                        {String(d.label).replace(/_/g, " ")}
                      </option>
                    ))}
                  </select>
                  {errors.template_no && <span style={styles.error}>{errors.template_no}</span>}
                </div>
              </div>

              <div style={styles.row}>
                    <div style={styles.formGroup}>
                      <label style={styles.label}>Is show on footer</label>
                      <select value={form.is_show_on_footer} onChange={(e) => setForm({ ...form, is_show_on_footer: e.target.value })} style={styles.input}>
                        <option value="0">No</option>
                        <option value="1">Yes</option>
                    </select>
                    </div>
                    <div style={styles.formGroup}>
                    <label style={styles.label}>Footer Sort Order</label>
                    <input
                      type="number"
                      value={form.footer_sort_order}
                      onChange={(e) => setForm({ ...form, footer_sort_order: parseInt(e.target.value) || 0 })}
                      style={styles.input}
                    />
                  </div>
              </div>
              <div style={{ display: "flex", gap: "10px", marginTop: "10px" }}>
                <button
                  type="submit"
                  disabled={createMutation.isPending || updateMutation.isPending}
                  style={styles.button}
                >
                  {createMutation.isPending || updateMutation.isPending
                    ? "Saving..."
                    : editId ? "Update Menu" : "Create Menu"}
                </button>
                <button type="button" onClick={resetForm} style={{ ...styles.button, background: "#6b7280" }}>
                  Cancel
                </button>
              </div>
            </form>
          </div>
        )}

        {/* ── Table Card ── */}
        {(permissions.read) && (
          <div style={styles.tableCard}>

            {/* Search bar */}
            <div style={styles.tableToolbar}>
              <input
                type="text"
                placeholder="Search by name, slug or route..."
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
              <p>Loading Menus...</p>
            ) : (
              <>
                <table style={styles.table}>
                  <thead>
                    <tr>
                      <th style={styles.tableHeader}>No.</th>

                      <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("name_en")}>
                        <span style={styles.headerContent}>Name{getSortIcon("name_en")}</span>
                      </th>

                      {/* <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("slug")}>
                        <span style={styles.headerContent}>Slug {getSortIcon("slug")}</span>
                      </th> */}

                      <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("menu_route")}>
                        <span style={styles.headerContent}>Route {getSortIcon("menu_route")}</span>
                      </th>

                      <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("status")}>
                        <span style={styles.headerContent}>Status {getSortIcon("status")}</span>
                      </th>

                      <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("sort_order")}>
                        <span style={styles.headerContent}>Sort Order {getSortIcon("sort_order")}</span>
                      </th>

                      <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("is_left_menu")}>
                        <span style={styles.headerContent}>Left Menu {getSortIcon("is_left_menu")}</span>
                      </th>
                      <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("template_no")}>
                        <span style={styles.headerContent}>Template No. {getSortIcon("template_no")}</span>
                      </th>
                      <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("is_show_on_footer")}>
                        <span style={styles.headerContent}>Show On Footer {getSortIcon("is_show_on_footer")}</span>
                      </th>
                      <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("footer_sort_order")}>
                        <span style={styles.headerContent}>Footer Sort Order {getSortIcon("footer_sort_order")}</span>
                      </th>
                      <th style={styles.tableHeader}>Action</th>
                    </tr>
                  </thead>

                  <tbody>
                    {paginatedData.length === 0 ? (
                      <tr>
                        <td colSpan={9} style={styles.emptyState}>
                          {searchQuery ? `No results for "${searchQuery}".` : "No menus found."}
                        </td>
                      </tr>
                    ) : (
                      paginatedData.map((item: MenuType, index: number) => (
                        <tr key={item.id} style={styles.tableRow}>
                          <td style={styles.tableCell}>{from + index}</td>
                          <td style={styles.tableCell}>{item.name_en}</td>
                          {/* <td style={styles.tableCell}>{item.slug}</td> */}
                          <td style={styles.tableCell}>{item.menu_route}</td>
                          <td style={styles.tableCell}>
                            <span style={{
                              padding: "2px 8px",
                              borderRadius: "4px",
                              fontSize: "12px",
                              background: item.status === "published" ? "#dcfce7" : "#f3f4f6",
                              color: item.status === "published" ? "#166534" : "#374151",
                            }}>
                              {item.status}
                            </span>
                          </td>
                          <td style={styles.tableCell}>{item.sort_order}</td>
                          <td style={styles.tableCell}>{item.is_left_menu ? "Yes" : "No"}</td>
                          <td style={styles.tableCell}>{item.template_no}</td>
                          <td style={styles.tableCell}>{item.is_show_on_footer ? "Yes" : "No"}</td>
                          <td style={styles.tableCell}>{item.footer_sort_order}</td>
                          <td style={styles.tableCell}>
                            <div style={styles.actionWrapper}>
                              {permissions.update && (
                                <button style={styles.editBtn} onClick={() => handleEdit(item)}>Edit</button>
                              )}
                              {permissions.delete && (
                                <button style={styles.deleteBtn} onClick={() => handleDelete(item.id)}>Delete</button>
                              )}
                            </div>
                          </td>
                        </tr>
                      ))
                    )}
                  </tbody>
                </table>

                {totalPages > 1 && (
                  <div style={styles.pagination}>
                    <button
                      style={styles.pageButton}
                      disabled={currentPage === 1}
                      onClick={() => setCurrentPage((prev) => prev - 1)}
                    >
                      Prev
                    </button>
                    <span style={styles.pageInfo}>Page {currentPage} of {totalPages}</span>
                    <button
                      style={styles.pageButton}
                      disabled={currentPage === totalPages}
                      onClick={() => setCurrentPage((prev) => prev + 1)}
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
  pageInfo: { fontWeight: "600", color: "#475569", fontSize: "13px" },
  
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

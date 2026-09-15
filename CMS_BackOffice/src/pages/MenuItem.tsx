import { useState, useMemo, useRef } from "react";
import LeftMenu from "../components/LeftMenu";
import type { MenuItemType } from "../interfaces/MenuItemType";
import { useGetAllMenusQuery } from "../hooks/useMenu";
import { useGetMenuItemStatusQuery } from "../hooks/useLookup";
import { useTemplateNoQuery } from "../hooks/useLookup";
import ImageInput from "../components/ImageInput";
import Swal from "sweetalert2";
import { FaSort, FaSortUp, FaSortDown } from "react-icons/fa";
import { usePagination } from "../hooks/usePagination";
import { useGetRBACMenuQuery } from "../hooks/useRbacMenu";
import {
  useCreateMenuItemMutation,
  useDeleteMenuItemMutation,
  useGetMenuItemsQuery,
  useUpdateMenuItemMutation,
  useRemoveFileMutation,
} from "../hooks/useMenuItem";

type SortField = "title_en" | "menu_item_group_en" | "menu_name" | "is_show_on_home" | "template_no" | "route_url" | "status" | "sort_order" | "is_show_on_footer" | "footer_sort_order";
type SortDirection = "asc" | "desc" | null;

interface SortState {
  field: SortField | null;
  direction: SortDirection;
}

export default function MenuItem() {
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

    return allItems.find((i: any) => i.path === '/menu-item')?.permissions
      || { create: false, read: false, update: false, delete: false };
  }, [rbacData, rbacLoading]);
  const [form, setForm] = useState<{
    menu_id: string;
    parent_id: string;
    title_en: string;
    title_my: string;
    title_ch: string;
    menu_item_group_en: string;
    menu_item_group_my: string;
    menu_item_group_ch: string;
    route_url: string;
    icon_class_name: File | string | null;
    sort_order: string;
    template_no: string;
    status: string;
    is_show_on_home: string;
    footer_sort_order: string;
    is_show_on_footer: boolean;
  }>({
    menu_id: "",
    parent_id: "",
    title_en: "",
    title_my: "",
    title_ch: "",
    menu_item_group_en: "",
    menu_item_group_my: "",
    menu_item_group_ch: "",
    route_url: "",
    icon_class_name: null,
    sort_order: "",
    template_no: "",
    status: "draft",
    is_show_on_home: "0",
    footer_sort_order: "",
    is_show_on_footer: false,
  });

  const [errors, setErrors] = useState({
    title_en: "",
    route_url: "",
    sort_order: "",
    menu_item_group_en: "",
    template_no: "",
  });

  const [editId, setEditId] = useState<number | null>(null);
  const [currentPage, setCurrentPage] = useState(1);
  const [imagePreview, setImagePreview] = useState<string | null>(null);
  const [searchQuery, setSearchQuery] = useState("");
  const [sort, setSort] = useState<SortState>({ field: null, direction: null });

  const { data, isLoading } = useGetMenuItemsQuery(currentPage);
  const { data: statusList = [] } = useGetMenuItemStatusQuery();
  const { data: menus = [] } = useGetAllMenusQuery();
  const { data: templateNo = [] } = useTemplateNoQuery();

  const createMutation = useCreateMenuItemMutation();
  const updateMutation = useUpdateMenuItemMutation();
  const deleteMutation = useDeleteMenuItemMutation();
  const removeFileMutation = useRemoveFileMutation();
  const menuitems = Array.isArray(data) ? data : data?.data || [];
  const PAGE_SIZE = 10;

  const processedMenuitems = useMemo(() => {
    let list = [...menuitems];

    const q = searchQuery.trim().toLowerCase();

    if (q) {
      list = list.filter(
        (m) =>
          (m.title_en ?? "").toLowerCase().includes(q) ||
          (m.route_url ?? "").toLowerCase().includes(q)
      );
    }

    if (sort.field && sort.direction) {
      list.sort((a, b) => {
        let aVal: any = "";
        let bVal: any = "";

        switch (sort.field) {
          case "title_en":
            aVal = a.title_en ?? "";
            bVal = b.title_en ?? "";
            break;

          case "route_url":
            aVal = a.route_url ?? "";
            bVal = b.route_url ?? "";
            break;

          case "status":
            aVal = a.status ?? "";
            bVal = b.status ?? "";
            break;
          case "menu_item_group_en":
            aVal = a.menu_item_group_en ?? "";
            bVal = b.menu_item_group_en ?? "";
            break;
          case "is_show_on_home":
            aVal = a.is_show_on_home ?? "";
            bVal = b.is_show_on_home ?? "";
            break;

          case "template_no":
            aVal = Number(a.template_no ?? 0);
            bVal = Number(b.template_no ?? 0);
            break;

          case "sort_order":
            aVal = Number(a.sort_order ?? 0);
            bVal = Number(b.sort_order ?? 0);
            break;


          case "menu_name":
            aVal = menus.find((menu: any) => menu.id === a.menu_id)?.name_en ?? "";
            bVal = menus.find((menu: any) => menu.id === b.menu_id)?.name_en ?? "";
            break;

          case "is_show_on_footer":
            aVal = a.is_show_on_footer ?? "";
            bVal = b.is_show_on_footer ?? "";
            break;

          case "footer_sort_order":
            aVal = Number(a.footer_sort_order ?? 0);
            bVal = Number(b.footer_sort_order ?? 0);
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
  }, [menuitems, searchQuery, sort, menus]);

  const { paginatedItems: paginatedData, totalPages, from } = usePagination(
    processedMenuitems,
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

  const handleRemoveImage = (
    field: keyof typeof form,
    column: string
  ) => {
    // New record (not saved yet)
    if (!editId) {
      setForm((prev) => ({
        ...prev,
        [field]: null,
      }));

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
        {
          id: editId,
          module: "menu_item",
          column,
        },
        {
          onSuccess: () => {
            setForm((prev) => ({
              ...prev,
              [field]: null,
            }));

            setImagePreview(null);

            Swal.fire({
              title: "Removed!",
              text: "Image removed successfully.",
              icon: "success",
              confirmButtonColor: "#2563eb",
            });
          },

          onError: () => {
            Swal.fire({
              title: "Error!",
              text: "Failed to remove image.",
              icon: "error",
              confirmButtonColor: "#2563eb",
            });
          },
        }
      );
    });
  };

  const validate = () => {
    let valid = true;
    const error = { title_en: "", route_url: "", sort_order: "", menu_item_group_en: "", template_no: "" };

    if (!form.title_en.trim()) {
      error.title_en = "Title (English) is required";
      valid = false;
    }

    if (!form.menu_item_group_en.trim()) {
      error.menu_item_group_en = "Menu Item Group (English) is required";
      valid = false;
    }

    if (!form.route_url.trim()) {
      error.route_url = "Route URL is required";
      valid = false;
    }

    if (!form.template_no || !String(form.template_no).trim()) {
      error.template_no = "Please Select Template Number";
      valid = false;
    }


    if (!form.sort_order.trim()) {
      error.sort_order = "Sort Order is required";
      valid = false;
    }
    //else {

    // const currentInputValue = Number(form.sort_order);
    // const duplicateSortOrder = menuitems.some((item: MenuItemType) => {
    //   if (item.sort_order === null || item.sort_order === undefined) return false;
    //   return Number(item.sort_order) === currentInputValue && item.id !== editId;
    // });

    // if (duplicateSortOrder) {
    //   error.sort_order = "Sort Order already exists";
    //   valid = false;
    // }
    //}


    setErrors(error);
    return valid;
  };

  const resetForm = () => {
    setEditId(null);
    setImagePreview(null);
    setForm({
      menu_id: "",
      parent_id: "",
      title_en: "",
      title_my: "",
      title_ch: "",
      menu_item_group_en: "",
      menu_item_group_my: "",
      menu_item_group_ch: "",
      route_url: "",
      icon_class_name: null,
      sort_order: "",
      template_no: "",
      status: "draft",
      is_show_on_home: "0",
      footer_sort_order: "",
      is_show_on_footer: false,
    });
    setErrors({ title_en: "", route_url: "", sort_order: "", menu_item_group_en: "", template_no: "" });
  };

  const handleSubmit = (e: React.FormEvent<HTMLFormElement>) => {
    e.preventDefault();
    if (!validate()) return;

    const formData = new FormData();
    formData.append("menu_id", form.menu_id);
    formData.append("parent_id", form.parent_id);
    formData.append("title_en", form.title_en);
    formData.append("title_my", form.title_my);
    formData.append("title_ch", form.title_ch);
    formData.append("menu_item_group_en", form.menu_item_group_en);
    formData.append("menu_item_group_my", form.menu_item_group_my);
    formData.append("menu_item_group_ch", form.menu_item_group_ch);
    formData.append("route_url", form.route_url);
    formData.append("sort_order", form.sort_order);
    formData.append("template_no", form.template_no);
    formData.append("status", form.status);
    formData.append("is_show_on_home", form.is_show_on_home);
    formData.append("footer_sort_order", form.footer_sort_order || "0.0");
    formData.append("is_show_on_footer", form.is_show_on_footer ? "1" : "0");

    if (form.icon_class_name instanceof File) {
      formData.append("icon_class_name", form.icon_class_name);
    }

    if (editId) {
      updateMutation.mutate(
        { id: editId, data: formData },
        {
          onSuccess: () => {
            resetForm();
            Swal.fire({
              title: "Updated!",
              text: "Menu Item has been successfully updated.",
              icon: "success",
              confirmButtonColor: "#2563eb",
            })
            // .then((result => {
            //   if (result.isConfirmed) { window.location.reload(); }
            // }));
          },
        }
      );
    } else {
      createMutation.mutate(formData, {
        onSuccess: () => {
          resetForm();
          Swal.fire({
            title: "Created!",
            text: "New Menu Item has been successfully created.",
            icon: "success",
            confirmButtonColor: "#2563eb",
          })
          // .then((result => {
          //   if (result.isConfirmed) { window.location.reload(); }
          // }));
        },
      });
    }
  };

  const pageContainerRef = useRef<HTMLDivElement>(null);

  const handleEdit = (item: MenuItemType) => {
    setEditId(item.id);
    setForm({
      menu_id: item.menu_id ? String(item.menu_id) : "",
      parent_id: item.parent_id ? String(item.parent_id) : "",
      title_en: item.title_en || "",
      title_my: item.title_my || "",
      title_ch: item.title_ch || "",
      menu_item_group_en: item.menu_item_group_en || "",
      menu_item_group_my: item.menu_item_group_my || "",
      menu_item_group_ch: item.menu_item_group_ch || "",
      route_url: item.route_url || "",
      icon_class_name: item.icon_class_name ?? null,
      sort_order: item.sort_order !== null && item.sort_order !== undefined ? String(item.sort_order) : "",
      template_no: item.template_no ? String(item.template_no) : "",
      status: item.status || "draft",
      is_show_on_home: item.is_show_on_home ? "1" : "0",
      footer_sort_order: item.footer_sort_order !== null && item.footer_sort_order !== undefined ? String(item.footer_sort_order) : "",
      is_show_on_footer: item.is_show_on_footer ? true : false,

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
            Swal.fire({
              title: "Deleted!",
              text: "The menu item has been deleted.",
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
      <LeftMenu />

      <div ref={pageContainerRef} style={styles.page}>
        <h1 style={styles.title}>{editId ? "Update Menu Item" : "Menu Items Management"}</h1>
        {(permissions.create || editId) && (
          <div style={styles.card}>
            <form onSubmit={handleSubmit} style={styles.form}>
              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>
                    Title (English) <span style={{ color: "red" }}>*</span>
                  </label>
                  <input
                    value={form.title_en}
                    onChange={(e) => setForm({ ...form, title_en: e.target.value })}
                    style={styles.input}
                  />
                  {errors.title_en && <span style={styles.error}>{errors.title_en}</span>}
                </div>

                <div style={styles.formGroup}>
                  <label style={styles.label}>Title (Myanmar)</label>
                  <input
                    value={form.title_my}
                    onChange={(e) => setForm({ ...form, title_my: e.target.value })}
                    style={styles.input}
                  />
                </div>
              </div>

              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>Title (Chinese)</label>
                  <input
                    value={form.title_ch}
                    onChange={(e) => setForm({ ...form, title_ch: e.target.value })}
                    style={styles.input}
                  />
                </div>

                <div style={styles.formGroup}>
                  <label style={styles.label}>Menu Item Group (English)<span style={{ color: "red" }}>*</span></label>
                  <input
                    value={form.menu_item_group_en}
                    onChange={(e) => setForm({ ...form, menu_item_group_en: e.target.value })}
                    style={styles.input}
                  />
                  {errors.menu_item_group_en && <span style={styles.error}>{errors.menu_item_group_en}</span>}
                </div>
              </div>

              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>Menu Item Group (Myanmar)</label>
                  <input
                    value={form.menu_item_group_my}
                    onChange={(e) => setForm({ ...form, menu_item_group_my: e.target.value })}
                    style={styles.input}
                  />
                </div>

                <div style={styles.formGroup}>
                  <label style={styles.label}>Menu Item Group (Chinese)</label>
                  <input
                    value={form.menu_item_group_ch}
                    onChange={(e) => setForm({ ...form, menu_item_group_ch: e.target.value })}
                    style={styles.input}
                  />
                </div>
              </div>

              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>Menu <span style={{ color: "red" }}>*</span></label>
                  <select
                    value={form.menu_id}
                    onChange={(e) => setForm({ ...form, menu_id: e.target.value })}
                    style={styles.input}
                  >
                    <option value="">Select Menu</option>
                    {menus.map((menu: any) => (
                      <option key={menu.id} value={menu.id}>
                        {menu.name_en}
                      </option>
                    ))}
                  </select>
                </div>

                <div style={styles.formGroup}>
                  <label style={styles.label}>
                    Route URL <span style={{ color: "red" }}>*</span>
                  </label>
                  <input
                    value={form.route_url}
                    onChange={(e) => setForm({ ...form, route_url: e.target.value })}
                    style={styles.input}
                  />
                  {errors.route_url && <span style={styles.error}>{errors.route_url}</span>}
                </div>
              </div>

              <div style={styles.row}>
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
                  <label style={styles.label}>
                    Sort Order <span style={{ color: "red" }}>*</span>
                  </label>
                  <input
                    type="number"
                    value={form.sort_order}
                    onChange={(e) => setForm({ ...form, sort_order: e.target.value })}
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
                  <label style={styles.label}>Is show on footer</label>
                  <select
                    value={form.is_show_on_footer ? "1" : "0"}
                    onChange={(e) =>
                      setForm({
                        ...form,
                        is_show_on_footer: e.target.value === "1",
                      })
                    }
                    style={styles.input}
                  >
                    <option value="0">No</option>
                    <option value="1">Yes</option>
                  </select>
                </div>
              </div>


              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>Footer Sort Order</label>
                  <input
                    type="number"
                    value={form.footer_sort_order}
                    onChange={(e) => setForm({ ...form, footer_sort_order: e.target.value })}
                    style={styles.input}
                  />
                </div>
              </div>

              <div style={{ display: "flex", gap: "10px" }}>
                <button type="submit" disabled={createMutation.isPending || updateMutation.isPending} style={styles.button}>
                  {createMutation.isPending || updateMutation.isPending ? "Saving..." : editId ? "Update MenuItem" : "Create MenuItem"}
                </button>
                <button type="button" onClick={resetForm} style={{ ...styles.button, background: "#6b7280" }}>
                  Cancel
                </button>
              </div>
            </form>
          </div>
        )}
        {(permissions.read) && (
          <div style={styles.tableCard}>
            {/* Search bar */}
            <div style={styles.tableToolbar}>
              <input
                type="text"
                placeholder="Search by title"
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
              <p>Loading Menu Items...</p>
            ) : (
              <>
                <table style={styles.table}>
                  <thead>
                    <tr>
                      <th style={styles.tableHeader}>No.</th>
                      <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("title_en")}>
                        <span style={styles.headerContent}>Title{getSortIcon("title_en")}</span>
                      </th>
                      <th
                        style={{ ...styles.tableHeader, ...styles.sortableHeader }}
                        onClick={() => handleSort("menu_name")}
                      >
                        <span style={styles.headerContent}>
                          Menu Name {getSortIcon("menu_name")}
                        </span>
                      </th>

                      {/* <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("menu_item_group_en")}>
                        <span style={styles.headerContent}>Menu Item Group{getSortIcon("menu_item_group_en")}</span>
                      </th> */}
                      <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("route_url")}>
                        <span style={styles.headerContent}>Route {getSortIcon("route_url")}</span>
                      </th>
                      <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("sort_order")}>
                        <span style={styles.headerContent}>Sort Order {getSortIcon("sort_order")}</span>
                      </th>
                      <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("template_no")}>
                        <span style={styles.headerContent}>Template No. {getSortIcon("template_no")}</span>
                      </th>
                      <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("is_show_on_home")}>
                        <span style={styles.headerContent}>Show On Home {getSortIcon("is_show_on_home")}</span>
                      </th>
                      <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("status")}>
                        <span style={styles.headerContent}>Status {getSortIcon("status")}</span>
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
                    ) : (paginatedData.map((item: MenuItemType, index: number) => (
                      <tr key={item.id} style={styles.tableRow}>
                        <td style={styles.tableCell}>{from + index}</td>
                        <td style={styles.tableCell}>{item.title_en}</td>
                        <td style={styles.tableCell}>
                          {menus.find((menu: any) => menu.id === item.menu_id)?.name_en || "-"}
                        </td>
                        {/* <td style={styles.tableCell}>{item.menu_item_group_en || "-"}</td> */}
                        <td style={styles.tableCell}>{item.route_url}</td>
                        <td style={styles.tableCell}>{item.sort_order}</td>
                        <td style={styles.tableCell}>{item.template_no}</td>
                        <td style={styles.tableCell}>{item.is_show_on_home ? "Yes" : "No"}</td>
                        <td style={styles.tableCell}>
                          <span style={{ padding: "2px 8px", borderRadius: "4px", fontSize: "12px", background: item.status === "published" ? "#dcfce7" : "#f3f4f6", color: item.status === "published" ? "#166534" : "#374151" }}>
                            {item.status}
                          </span>
                        </td>
                        <td style={styles.tableCell}>{item.is_show_on_footer ? "Yes" : "No"}</td>
                        <td style={styles.tableCell}>{item.footer_sort_order}</td>
                        <td style={styles.tableCell}>
                          <div style={styles.actionWrapper}>
                            {permissions.update && (
                              <button style={styles.editBtn} onClick={() => handleEdit(item)}>
                                Edit
                              </button>
                            )}
                            {permissions.delete && (
                              <button style={styles.deleteBtn} onClick={() => handleDelete(item.id)}>
                                Delete
                              </button>
                            )}
                          </div>
                        </td>
                      </tr>
                    )))}
                  </tbody>
                </table>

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
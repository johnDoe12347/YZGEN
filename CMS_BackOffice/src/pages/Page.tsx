import { useMemo, useState, useRef } from "react";
import Select, { components } from "react-select";
import LeftMenu from "../components/LeftMenu";
import type { PageType } from "../interfaces/PageType";
import { useGetAllMenusQuery } from "../hooks/useMenu";
import { useGetAllMenuItemsQuery } from "../hooks/useMenuItem";
import { useGetAllCategoriesQuery } from "../hooks/useCategory";
import CKEditorComponent from "../components/CKEditorComponent";
import { useGetPageStatusQuery } from "../hooks/useLookup";
import { useTemplateNoQuery } from "../hooks/useLookup";
import ImageInput from "../components/ImageInput";
import Swal from "sweetalert2";
import { FaSort, FaSortUp, FaSortDown } from "react-icons/fa";
import { useGetRBACMenuQuery } from "../hooks/useRbacMenu";
import { marked } from "marked";
import "../styles/post.css";
import {
  useGetPagesQuery,
  useCreatePageMutation,
  useUpdatePageMutation,
  useDeletePageMutation,
  useRemoveVideoFileMutation,
  useRemoveFileMutation,
} from "../hooks/usePage";
import { usePagination } from "../hooks/usePagination";
type SortField = "title_en" | "slug" | "menu_name" | "menu_item_name" | "category_name" | "status" | "is_show_on_home" | "sort_order" | "template_no" | "route_url";
type SortDirection = "asc" | "desc" | null;
const public_web_url = import.meta.env.VITE_PUBLIC_WEB_URL;
interface SortState {
  field: SortField | null;
  direction: SortDirection;
}

export default function Page() {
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
    return allItems.find((i: any) => i.path === '/page')?.permissions || { create: false, read: false, update: false, delete: false };
  }, [rbacData, rbacLoading]);
  const [form, setForm] = useState({
    parent_id: "",
    menu_id: "",
    menu_item_id: "",
    category_id: "",
    title_en: "",
    title_my: "",
    title_ch: "",
    slug: "",
    content_en: "",
    content_my: "",
    content_ch: "",
    short_description_en: "",
    short_description_my: "",
    short_description_ch: "",
    featured_mobile_image_left: null as File | null,
    featured_mobile_image_right: null as File | null,
    featured_desktop_image_left: null as File | null,
    featured_desktop_image_right: null as File | null,
    video_url: null as File | string | null,
    youtube_video_url: "",
    route_url: "",
    status: "draft",
    is_show_on_home: "0",
    template_no: "",
    sort_order: "",
    is_replace_preview: "0",
    bg_color: ""
  });
  const [editId, setEditId] = useState<number | null>(null);
  const [detailData, setDetailData] = useState<PageType | null>(null);
  const [searchQuery, setSearchQuery] = useState("");
  const [sort, setSort] = useState<SortState>({ field: null, direction: null });
  const [videoPreview, setVideoPreview] = useState<string>("");
  const [currentPage, setCurrentPage] = useState(1);
  const { data, isLoading } = useGetPagesQuery(currentPage);
  const { data: menus = [] } = useGetAllMenusQuery();
  const { data: menuItems = [] } = useGetAllMenuItemsQuery();
  const { data: statusList = [] } = useGetPageStatusQuery();
  const { data: templateNo = [] } = useTemplateNoQuery();
  // const { data: allPages = [] } = useGetAllPagesQuery();
  const categoryRes = useGetAllCategoriesQuery();
  const categories = Array.isArray(categoryRes.data) ? categoryRes.data : categoryRes.data?.data ?? [];
  const createMutation = useCreatePageMutation();
  const updateMutation = useUpdatePageMutation();
  const deleteMutation = useDeletePageMutation();
  const removeFileMutation = useRemoveVideoFileMutation();
  const removeImgFileMutation = useRemoveFileMutation();
  const pages = Array.isArray(data) ? data : data?.data || [];
  const PAGE_SIZE = 10;
  const handlePreviewRedirect = (menuItemId: number | null) => {
    const url = `${public_web_url}${menuItemId}`;
    // Open in a new tab securely
    window.open(url, '_blank', 'noopener,noreferrer');
  };
  const processedPages = useMemo(() => {
    let list = [...pages];
    const q = searchQuery.trim().toLowerCase();
    if (q) {
      list = list.filter((p) => {
        const menuName = menus.find((m: any) => Number(m.id) === Number(p.menu_id))?.name_en ?? "";
        const menuItemName = menuItems.find((m: any) => Number(m.id) === Number(p.menu_item_id))?.title_en ?? "";
        const categoryName = categories.find((c: any) => Number(c.id) === Number(p.category_id))?.name_en ?? "";
        return (
          (p.title_en ?? "").toLowerCase().includes(q) ||
          (p.route_url ?? "").toLowerCase().includes(q) ||
          menuName.toLowerCase().includes(q) ||
          menuItemName.toLowerCase().includes(q) ||
          categoryName.toLowerCase().includes(q) ||
          (p.status ?? "").toLowerCase().includes(q) ||
          String(p.template_no ?? "").toLowerCase().includes(q) ||
          String(p.sort_order ?? "").includes(q)
        );
      });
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
          // case "slug":
          //   aVal = a.slug ?? "";
          //   bVal = b.slug ?? "";
          //   break;
          case "route_url":
            aVal = a.route_url ?? "";
            bVal = b.route_url ?? "";
            break;
          case "status":
            aVal = a.status ?? "";
            bVal = b.status ?? "";
            break;
          case "is_show_on_home":
            aVal = a.is_show_on_home ?? "";
            bVal = b.is_show_on_home ?? "";
            break;
          case "sort_order":
            aVal = Number(a.sort_order ?? 0);
            bVal = Number(b.sort_order ?? 0);
            break;
          case "template_no":
            aVal = Number(a.template_no ?? 0);
            bVal = Number(b.template_no ?? 0);
            break;
          case "menu_name":
            aVal = menus.find((menu: any) => menu.id === a.menu_id)?.name_en ?? "";
            bVal = menus.find((menu: any) => menu.id === b.menu_id)?.name_en ?? "";
            break;
          case "menu_item_name":
            aVal = menuItems.find((menuitem: any) => menuitem.id === a.menu_item_id)?.title_en ?? "";
            bVal = menuItems.find((menuitem: any) => menuitem.id === b.menu_item_id)?.title_en ?? "";
            break;
          case "category_name":
            aVal = categories.find((category: any) => category.id === a.category_id)?.name_en ?? "";
            bVal = categories.find((category: any) => category.id === b.category_id)?.name_en ?? "";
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
  }, [pages, searchQuery, sort, menuItems, menus, categories]);

  const { paginatedItems: paginatedData, totalPages, from } = usePagination(
    processedPages,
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

  const handleRemoveImage = (field: keyof typeof form, column: string) => {

    if (!editId) {
      setForm((prev) => ({ ...prev, [field]: null }));

      switch (column) {
        case "featured_mobile_image_left":
          setMobilePreviewLeft("");
          break;

        case "featured_mobile_image_right":
          setMobilePreviewRight("");
          break;

        case "featured_desktop_image_left":
          setDesktopPreviewLeft("");
          break;

        case "featured_desktop_image_right":
          setDesktopPreviewRight("");
          break;
      }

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

      removeImgFileMutation.mutate(
        {
          id: editId,
          module: "pages",
          column,
        },
        {
          onSuccess: () => {
            setForm((prev) => ({
              ...prev,
              [field]: null,
            }));

            switch (column) {
              case "featured_mobile_image_left":
                setMobilePreviewLeft("");
                break;

              case "featured_mobile_image_right":
                setMobilePreviewRight("");
                break;

              case "featured_desktop_image_left":
                setDesktopPreviewLeft("");
                break;

              case "featured_desktop_image_right":
                setDesktopPreviewRight("");
                break;
            }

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

  const [mobilePreviewLeft, setMobilePreviewLeft] = useState("");
  const [mobilePreviewRight, setMobilePreviewRight] = useState("");
  const [desktopPreviewLeft, setDesktopPreviewLeft] = useState("");
  const [desktopPreviewRight, setDesktopPreviewRight] = useState("");

  const [errors, setErrors] = useState({
    title_en: "",
    slug: "",
    menu_id: "",
    menu_item_id: "",
    template_no: "",
    sort_order: "",
  });

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    if (!validate()) return;
    const formData = new FormData();
    formData.append("parent_id", form.parent_id);
    formData.append("menu_id", form.menu_id);
    formData.append("menu_item_id", form.menu_item_id);
    formData.append("category_id", form.category_id);
    formData.append("title_en", form.title_en);
    formData.append("title_my", form.title_my);
    formData.append("title_ch", form.title_ch);
    formData.append("slug", form.slug);
    formData.append("content_en", form.content_en);
    formData.append("content_my", form.content_my);
    formData.append("content_ch", form.content_ch);
    formData.append("short_description_en", form.short_description_en);
    formData.append("short_description_my", form.short_description_my);
    formData.append("short_description_ch", form.short_description_ch);
    formData.append("menu_id", form.menu_id);
    formData.append("menu_id", form.menu_id);
    formData.append("status", form.status);
    formData.append("is_show_on_home", form.is_show_on_home);
    formData.append("youtube_video_url", form.youtube_video_url);
    formData.append("template_no", form.template_no);
    formData.append("sort_order", form.sort_order);
    formData.append("is_replace_preview", form.is_replace_preview);
    formData.append("bg_color", form.bg_color);

    if (form.route_url) {
      formData.append("route_url", form.route_url);
    }

    if (form.video_url && form.video_url instanceof File) {
      formData.append("video_url", form.video_url);
    }

    if (form.featured_mobile_image_left) {
      formData.append(
        "featured_mobile_image_left",
        form.featured_mobile_image_left
      );
    }
    if (form.featured_mobile_image_right) {
      formData.append(
        "featured_mobile_image_right",
        form.featured_mobile_image_right
      );
    }
    if (form.featured_desktop_image_left) {
      formData.append(
        "featured_desktop_image_left",
        form.featured_desktop_image_left
      );
    }
    if (form.featured_desktop_image_right) {
      formData.append(
        "featured_desktop_image_right",
        form.featured_desktop_image_right
      );
    }
    if (editId) {
      updateMutation.mutate(
        {
          id: editId,
          data: formData,
        },
        {
          onSuccess: () => {
            resetForm();

            Swal.fire({
              title: "Updated!",
              text: "Page updated successfully.",
              icon: "success",
              confirmButtonColor: "#2563eb",
            })
            // .then((result) => {
            //   if (result.isConfirmed) {
            //     window.location.reload();
            //   }
            // });
          },
        }
      );
    } else {
      createMutation.mutate(formData, {
        onSuccess: () => {
          resetForm();

          Swal.fire({
            title: "Created!",
            text: "Page created successfully.",
            icon: "success",
            confirmButtonColor: "#2563eb",
          })
          // .then((result) => {
          //   if (result.isConfirmed) {
          //     window.location.reload();
          //   }
          // });
        },
      });
    }
  };

  const getImageUrl = (path: string | null) => {
    if (!path) return "";
    if (path.startsWith("http")) return path;
    return `${import.meta.env.VITE_API_URL}/storage/${path}`;
  };

  const pageContainerRef = useRef<HTMLDivElement>(null);

  const handleEdit = (item: PageType) => {
    setEditId(item.id);
    setMobilePreviewLeft(getImageUrl(item.featured_mobile_image_left || null));
    setMobilePreviewRight(getImageUrl(item.featured_mobile_image_right || null));
    setDesktopPreviewLeft(getImageUrl(item.featured_desktop_image_left || null));
    setDesktopPreviewRight(getImageUrl(item.featured_desktop_image_right || null));
    setVideoPreview(item.video_url ? getImageUrl(item.video_url) : "");


    setForm({
      parent_id: String(item.parent_id || ""),
      menu_id: String(item.menu_id || ""),
      category_id: String(item.category_id || ""),
      menu_item_id: String(item.menu_item_id || ""),
      title_en: item.title_en || "",
      title_my: item.title_my || "",
      title_ch: item.title_ch || "",
      slug: item.slug || "",
      content_en: item.content_en || "",
      content_my: item.content_my || "",
      content_ch: item.content_ch || "",
      short_description_en: item.short_description_en || "",
      short_description_my: item.short_description_my || "",
      short_description_ch: item.short_description_ch || "",
      video_url: item.video_url || null,
      youtube_video_url: item.youtube_video_url || "",
      route_url: item.route_url || "",
      status: item.status || "draft",
      is_show_on_home: item.is_show_on_home ? "1" : "0",
      featured_mobile_image_left: null,
      featured_mobile_image_right: null,
      featured_desktop_image_left: null,
      featured_desktop_image_right: null,
      template_no: item.template_no || "",
      sort_order: item.sort_order !== null && item.sort_order !== undefined ? String(item.sort_order) : "",
      is_replace_preview: item.is_replace_preview ? "1" : "0",
      bg_color: item.bg_color || "",
    });
    if (pageContainerRef.current) {
      pageContainerRef.current.scrollTo({ top: 0, behavior: "smooth" });
    }
  };

  const resetForm = () => {
    setEditId(null);
    setMobilePreviewLeft("");
    setMobilePreviewRight("");
    setDesktopPreviewLeft("");
    setDesktopPreviewRight("");
    setForm({
      parent_id: "",
      menu_id: "",
      menu_item_id: "",
      category_id: "",
      title_en: "",
      title_my: "",
      title_ch: "",
      slug: "",
      content_en: "",
      content_my: "",
      content_ch: "",
      route_url: "",
      short_description_en: "",
      short_description_my: "",
      short_description_ch: "",
      featured_mobile_image_left: null,
      featured_mobile_image_right: null,
      featured_desktop_image_left: null,
      featured_desktop_image_right: null,
      video_url: null,
      youtube_video_url: "",
      status: "draft",
      is_show_on_home: "0",
      template_no: "",
      sort_order: "",
      is_replace_preview: "0",
      bg_color: ""
    });

    setErrors({
      title_en: "",
      slug: "",
      menu_id: "",
      menu_item_id: "",
      template_no: "",
      sort_order: "",
    });
  };

  const validate = () => {
    let valid = true;
    const error = {
      title_en: "",
      slug: "",
      menu_id: "",
      menu_item_id: "",
      template_no: "",
      sort_order: "",
    };

    // REQUIRED FIELDS
    if (!form.title_en || !form.title_en.trim()) {
      error.title_en = "Title (English) is required";
      valid = false;
    }

    if (!form.slug || !form.slug.trim()) {
      error.slug = "Slug is required";
      valid = false;
    }

    // Cast template_no to string explicitly to handle number/string discrepancies safely
    if (!String(form.template_no).trim()) {
      error.template_no = "Please Select Template Number";
      valid = false;
    }

    if (!form.sort_order.trim()) {
      error.sort_order = "Sort Order is required";
      valid = false;
    }

    setErrors(error);
    return valid;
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
              text: "The Page has been deleted.",
              icon: "success",
              confirmButtonColor: "#2563eb",
            });
          },
        });
      }
    });
  };

  const handleRemoveVideo = (pageId: number) => {
    Swal.fire({
      title: "Remove video file?",
      text: "This will permanently delete the uploaded video from the server.",
      icon: "warning",
      showCancelButton: true,
      confirmButtonColor: "#ef4444",
      cancelButtonColor: "#6b7280",
      confirmButtonText: "Yes, remove it!",
    }).then((result) => {
      if (result.isConfirmed) {
        removeFileMutation.mutate(
          {
            id: pageId,
            module: "pages",
            column: "video_url"
          },
          {
            onSuccess: () => {
              setForm((prev) => ({
                ...prev,
                video_url: null,
              }));
              setVideoPreview("");
            },
          }
        );
      }
    });
  };

  return (
    <div style={styles.wrapper}>
      <LeftMenu />

      <div ref={pageContainerRef} style={styles.page}>
        <h1 style={styles.title}>{editId ? "Update Page" : "Pages Management"}</h1>

        {/* FORM */}
        {(permissions.create || editId) && (
          <div style={styles.card}>
            <form onSubmit={handleSubmit} style={styles.form}>

              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>
                    Menu
                  </label>

                  <Select
                    options={menus.map((m: any) => ({ value: m.id, label: m.name_en }))}
                    value={menus.find((m: any) => String(m.id) === String(form.menu_id)) ? { value: form.menu_id, label: menus.find((m: any) => String(m.id) === String(form.menu_id))?.name_en } : null}
                    onChange={(selected: any) => setForm({ ...form, menu_id: selected ? String(selected.value) : "" })}
                    placeholder="Select Menu"
                    isSearchable={true}
                    components={{
                      DropdownIndicator,
                      IndicatorSeparator: null,
                    }}
                    styles={{
                      control: (provided) => ({
                        ...provided,
                        fontSize: "12px",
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
                </div>

                <div style={styles.formGroup}>
                  <label style={styles.label}>
                    Menu Item
                  </label>

                  <select
                    value={form.menu_item_id} onChange={(e) => setForm({ ...form, menu_item_id: e.target.value, })}
                    style={styles.input}
                  >
                    <option value="">Select Menu Item</option>

                    {menuItems
                      .filter((item: any) => String(item.menu_id) === String(form.menu_id))
                      .map((item: any) => (<option key={item.id} value={item.id}>{item.title_en}</option>
                      ))}
                  </select>
                </div>
              </div>

              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>Slug <span style={{ color: "red" }}>*</span></label>
                  <input value={form.slug}
                    onChange={(e) => setForm({ ...form, slug: e.target.value, })}
                    style={styles.input}
                  />
                  {errors.slug && (
                    <span style={styles.error}>{errors.slug}</span>
                  )}
                </div>

                <div style={styles.formGroup}>
                  <label style={styles.label}>
                    Title (English) <span style={{ color: "red" }}>*</span>
                  </label>

                  <CKEditorComponent
                    key={`title-en-${editId}`}
                    value={form.title_en}
                    onChange={(value) =>
                      setForm((prev) => ({
                        ...prev,
                        title_en: value,
                      }))
                    }
                  />

                  {errors.title_en && (
                    <span style={styles.error}>{errors.title_en}</span>
                  )}
                </div>
              </div>

              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>
                    Title (Myanmar)
                  </label>

                  <CKEditorComponent
                    key={`title-my-${editId}`}
                    value={form.title_my}
                    onChange={(value) =>
                      setForm((prev) => ({
                        ...prev,
                        title_my: value,
                      }))
                    }
                  />
                </div>
                <div style={styles.formGroup}>
                  <label style={styles.label}>
                    Title (Chinese)
                  </label>

                  <CKEditorComponent
                    key={`title-ch-${editId}`}
                    value={form.title_ch}
                    onChange={(value) =>
                      setForm((prev) => ({
                        ...prev,
                        title_ch: value,
                      }))
                    }
                  />
                </div>
              </div>

              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>Route URL</label>
                  <input value={form.route_url}
                    onChange={(e) => setForm({ ...form, route_url: e.target.value, })}
                    style={styles.input}
                  />
                </div>
                <div style={styles.formGroup}>
                  <label style={styles.label}>Status</label>

                  <select
                    value={form.status}
                    onChange={(e) =>
                      setForm({
                        ...form,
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
                </div>

              </div>

              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>
                    Content (English)
                  </label>

                  <CKEditorComponent
                    key={`en-${editId}`}
                    value={form.content_en}
                    onChange={(v) =>
                      setForm((prev) => ({
                        ...prev,
                        content_en: v,
                      }))
                    }
                  />
                </div>

                <div style={styles.formGroup}>
                  <label style={styles.label}>
                    Content (Myanmar)
                  </label>

                  <CKEditorComponent
                    key={`my-${editId}`}
                    value={form.content_my}
                    onChange={(v) =>
                      setForm((prev) => ({
                        ...prev,
                        content_my: v,
                      }))
                    }
                  />
                </div>
              </div>

              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>
                    Content (Chinese)
                  </label>

                  <CKEditorComponent
                    key={`ch-${editId}`}
                    value={form.content_ch}
                    onChange={(v) =>
                      setForm((prev) => ({
                        ...prev,
                        content_ch: v,
                      }))
                    }
                  />
                </div>

                <div style={styles.formGroup}>
                  <label style={styles.label}>Show On Home</label>

                  <select
                    value={form.is_show_on_home}
                    onChange={(e) =>
                      setForm({
                        ...form,
                        is_show_on_home: e.target.value,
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
                  <label style={styles.label}>Video File</label>
                  <input
                    type="file"
                    accept="video/*"
                    style={styles.input}
                    onChange={(e) => {
                      const file = e.target.files?.[0] || null;
                      setForm({
                        ...form,
                        video_url: file,
                      });
                      setVideoPreview(file ? URL.createObjectURL(file) : "");
                    }}
                  />

                  {/* 🎥 LIVE VIDEO FILE PREVIEW */}
                  {videoPreview && (
                    <div style={{ marginTop: "10px", backgroundColor: "#f3f4f6", padding: "10px", borderRadius: "6px" }}>
                      <video
                        src={videoPreview}
                        controls
                        style={{ width: "100%", maxHeight: "200px", borderRadius: "4px" }}
                      />
                    </div>
                  )}

                  {/* REMOVE VIDEO ACTIONS PANEL */}
                  {form.video_url && (
                    <div style={{ marginTop: "6px", display: "flex", alignItems: "center", justifyContent: "space-between" }}>
                      <p style={{ fontSize: "12px", color: "#555", margin: 0 }}>
                        Selected Video: {typeof form.video_url === "string" ? (
                          <strong>{form.video_url.split("/").pop()}</strong>
                        ) : (
                          <strong>{(form.video_url as File).name}</strong>
                        )}
                      </p>

                      <button
                        type="button"
                        onClick={() => {
                          if (editId && typeof form.video_url === "string") {
                            handleRemoveVideo(editId);
                          } else {
                            setForm((prev) => ({ ...prev, video_url: null }));
                            setVideoPreview("");

                            const videoInput = document.querySelector('input[type="file"][accept="video/*"]') as HTMLInputElement;
                            if (videoInput) videoInput.value = "";
                          }
                        }}
                        disabled={removeFileMutation.isPending}
                        style={{
                          padding: "4px 8px",
                          fontSize: "11px",
                          backgroundColor: "#ef4444",
                          color: "#fff",
                          border: "none",
                          borderRadius: "4px",
                          cursor: "pointer",
                        }}
                      >
                        {removeFileMutation.isPending ? "Removing..." : "🗑️ Remove Video"}
                      </button>
                    </div>
                  )}
                </div>

                <div style={styles.formGroup}>
                  <label style={styles.label}>YouTube Video URL</label>
                  <input
                    type="text"
                    style={styles.input}
                    value={form.youtube_video_url}
                    onChange={(e) =>
                      setForm({
                        ...form,
                        youtube_video_url: e.target.value,
                      })
                    }
                    placeholder="https://www.youtube.com/watch?v=xxxxx"
                  />
                </div>
              </div>

              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <ImageInput
                    label="Mobile Image Left (jpg,jpeg,png,webp,svg)[Max:5MB]"
                    file={form.featured_mobile_image_left}
                    preview={mobilePreviewLeft}
                    onChange={(file) => {
                      setForm({
                        ...form,
                        featured_mobile_image_left: file,
                      });
                      setMobilePreviewLeft(file ? URL.createObjectURL(file) : "");
                    }}
                    onRemove={() => handleRemoveImage("featured_mobile_image_left", "featured_mobile_image_left")}
                  />
                </div>
                <div style={styles.formGroup}>
                  <ImageInput
                    label="Desktop Image Left (jpg,jpeg,png,webp,svg)[Max:5MB]"
                    file={form.featured_desktop_image_left}
                    preview={desktopPreviewLeft}
                    onChange={(file) => {
                      setForm({
                        ...form,
                        featured_desktop_image_left: file,
                      });
                      setDesktopPreviewLeft(file ? URL.createObjectURL(file) : "");
                    }}
                    onRemove={() => handleRemoveImage("featured_desktop_image_left", "featured_desktop_image_left")}
                  />
                </div>
              </div>

              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <ImageInput
                    label="Mobile Image Right (jpg,jpeg,png,webp,svg)[Max:5MB]"
                    file={form.featured_mobile_image_right}
                    preview={mobilePreviewRight}
                    onChange={(file) => {
                      setForm({
                        ...form,
                        featured_mobile_image_right: file,
                      });
                      setMobilePreviewRight(file ? URL.createObjectURL(file) : "");
                    }}
                    onRemove={() => handleRemoveImage("featured_mobile_image_right", "featured_mobile_image_right")}
                  />
                </div>
                <div style={styles.formGroup}>
                  <ImageInput
                    label="Desktop Image Right (jpg,jpeg,png,webp,svg)[Max:5MB]"
                    file={form.featured_desktop_image_right}
                    preview={desktopPreviewRight}
                    onChange={(file) => {
                      setForm({
                        ...form,
                        featured_desktop_image_right: file,
                      });
                      setDesktopPreviewRight(file ? URL.createObjectURL(file) : "");
                    }}
                    onRemove={() => handleRemoveImage("featured_desktop_image_right", "featured_desktop_image_right")}
                  />
                </div>
              </div>

              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>
                    Short Description (EN)
                  </label>

                  <CKEditorComponent
                    key={`short-en-${editId}`}
                    value={form.short_description_en}
                    onChange={(value) =>
                      setForm((prev) => ({
                        ...prev,
                        short_description_en: value,
                      }))
                    }
                  />
                </div>

                <div style={styles.formGroup}>
                  <label style={styles.label}>Short Description (MY)</label>

                  <CKEditorComponent
                    key={`short-my-${editId}`}
                    value={form.short_description_my}
                    onChange={(value) =>
                      setForm((prev) => ({
                        ...prev,
                        short_description_my: value,
                      }))
                    }
                  />
                </div>
              </div>

              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>Short Description (CH)</label>

                  <CKEditorComponent
                    key={`short-ch-${editId}`}
                    value={form.short_description_ch}
                    onChange={(value) =>
                      setForm((prev) => ({
                        ...prev,
                        short_description_ch: value,
                      }))
                    }
                  />
                </div>
                <div style={styles.formGroup}>
                  <label style={styles.label}>Category</label>
                  <Select
                    options={categories.map((c: any) => ({ value: c.id, label: c.name_en }))}
                    value={categories.find((c: any) => String(c.id) === String(form.category_id)) ? { value: form.category_id, label: categories.find((c: any) => String(c.id) === String(form.category_id))?.name_en } : null}
                    onChange={(selected: any) => setForm({ ...form, category_id: selected ? String(selected.value) : "" })}
                    placeholder="search category"
                    isSearchable={true}
                    formatOptionLabel={(data: any) => (
                      <span dangerouslySetInnerHTML={{ __html: data.label }} />
                    )}
                    components={{
                      DropdownIndicator,
                      IndicatorSeparator: null,
                    }}
                    styles={{
                      control: (provided) => ({
                        ...provided,
                        fontSize: "12px",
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
                </div>
              </div>

              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>Template No <span style={{ color: "red" }}>*</span></label>
                  <select
                    value={form.template_no}
                    onChange={(e) => setForm({ ...form, template_no: e.target.value })}
                    style={{ ...styles.input, borderColor: errors.template_no ? "red" : "#ccc", fontSize: "12px" }}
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
                <div style={styles.formGroup}>
                  <label style={styles.label}>
                    Sort Order <span style={{ color: "red" }}>*</span>
                  </label>
                  <input
                    type="number"
                    value={form.sort_order}
                    onChange={(e) => setForm({ ...form, sort_order: e.target.value })}
                    style={{ ...styles.input, fontSize: "12px", }}
                  />
                  {errors.sort_order && <span style={styles.error}>{errors.sort_order}</span>}
                </div>
              </div>

              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>Is Replace Preview</label>

                  <select
                    value={form.is_replace_preview}
                    onChange={(e) =>
                      setForm({
                        ...form,
                        is_replace_preview: e.target.value,
                      })
                    }
                    style={{ ...styles.input, fontSize: "12px", }}
                  >
                    <option value="0">No</option>
                    <option value="1">Yes</option>
                  </select>
                </div>

                <div style={styles.formGroup}>
                  <label style={styles.label}>Background Color (hex code)</label>
                  <input value={form.bg_color}
                    onChange={(e) => setForm({ ...form, bg_color: e.target.value, })}
                    style={styles.input}
                    placeholder="eg: #eb3434"
                  />
                </div>
              </div>

              <div style={{ display: "flex", gap: "10px" }}>
                <button
                  type="submit"
                  style={styles.button}
                >
                  {editId ? "Update Page" : "Create Page"}
                </button>

                <button
                  type="button"
                  onClick={resetForm}
                  style={{
                    ...styles.button,
                    background: "#6b7280", // gray
                  }}
                >
                  Cancel
                </button>
              </div>

            </form>
          </div>
        )}

        {detailData && (
          <div style={styles.overlay}>
            <div style={{ ...styles.modal, width: "1000px", maxHeight: "90vh" }}>
              <h2>Page Details</h2>
              <hr style={{ margin: "15px 0" }} />
              <div style={styles.detailContent}>
                <div style={styles.detailGrid}>
                  <div>
                    <strong>Menu</strong>
                    <p>
                      {menus.find((m: any) => Number(m.id) === Number(detailData.menu_id))?.name_en || "-"}
                    </p>
                    <td style={styles.tableCell}>{ }</td>
                  </div>
                  <div>
                    <strong>MenuItem</strong>
                    <p>
                      {menuItems.find((m: any) => Number(m.id) === Number(detailData.menu_item_id))?.title_en || "-"}
                    </p>
                    <td style={styles.tableCell}>{ }</td>
                  </div>

                  <div>
                    <strong>Category</strong>
                    <p
                      dangerouslySetInnerHTML={{
                        __html:
                          categories.find((m: any) => Number(m.id) === Number(detailData.category_id))
                            ?.name_en || "-",
                      }}
                    />
                  </div>

                  <div>
                    <strong>Slug</strong>
                    <p>{detailData.slug}</p>
                  </div>

                  <div>
                    <strong>Title (English)</strong>
                    <div
                      dangerouslySetInnerHTML={{
                        __html: detailData.title_en || "",
                      }}
                    />
                  </div>

                  <div>
                    <strong>Title (Myanmar)</strong>
                    <div
                      dangerouslySetInnerHTML={{
                        __html: detailData.title_my || "",
                      }}
                    />
                  </div>

                  <div>
                    <strong>Title (Chinese)</strong>
                    <div
                      dangerouslySetInnerHTML={{
                        __html: detailData.title_ch || "",
                      }}
                    />
                  </div>
                  <div>
                    <strong>Route URL</strong>
                    <p>{detailData.route_url || "-"}</p>
                  </div>

                  <div>
                    <strong>You Tube Video URL</strong>
                    <p>{detailData.youtube_video_url || "-"}</p>
                  </div>

                  <div>
                    <strong>Status</strong>
                    <p>{detailData.status}</p>
                  </div>

                  <div>
                    <strong>Template No.</strong>
                    <p>{detailData.template_no}</p>
                  </div>

                  <div>
                    <strong>Sort Order</strong>
                    <p>{detailData.sort_order}</p>
                  </div>

                  <div>
                    <strong>Show On Home</strong>
                    <p>{detailData.is_show_on_home ? "Yes" : "No"}</p>
                  </div>

                </div>

                <hr />

                <h3>Content (EN)</h3>

                <div
                  className="detail-rich-content"
                  dangerouslySetInnerHTML={{
                    __html: marked.parse(detailData.content_en || "") as string,
                  }}
                />

                <hr />

                <h3>Content (MY)</h3>

                <div
                  className="detail-rich-content"
                  dangerouslySetInnerHTML={{
                    __html: marked.parse(detailData.content_my || "") as string,
                  }}
                />

                <hr />

                <h3>Content (CH)</h3>

                <div
                  className="detail-rich-content"
                  dangerouslySetInnerHTML={{
                    __html: marked.parse(detailData.content_ch || "") as string,
                  }}
                />
                <hr />

                <h3>Short Description (EN) </h3>

                <div
                  className="detail-rich-content"
                  dangerouslySetInnerHTML={{
                    __html: marked.parse(detailData.short_description_en || "") as string,
                  }}
                />
                <hr />

                <h3>Short Description (MY) </h3>

                <div
                  className="detail-rich-content"
                  dangerouslySetInnerHTML={{
                    __html: marked.parse(detailData.short_description_my || "") as string,
                  }}
                />
                <hr />

                <h3>Short Description (CH) </h3>

                <div
                  className="detail-rich-content"
                  dangerouslySetInnerHTML={{
                    __html: marked.parse(detailData.short_description_ch || "") as string,
                  }}
                />
                <hr />


                <h3>Images</h3>

                <div style={styles.imageGrid}>

                  {detailData.featured_desktop_image_left && (
                    <div>
                      <p>Desktop Image Left</p>
                      <img
                        src={getImageUrl(detailData.featured_desktop_image_left)}
                        style={styles.detailImage}
                      />
                    </div>
                  )}

                  {detailData.featured_desktop_image_right && (
                    <div>
                      <p>Desktop Image Right</p>
                      <img
                        src={getImageUrl(detailData.featured_desktop_image_right)}
                        style={styles.detailImage}
                      />
                    </div>
                  )}

                  {detailData.featured_mobile_image_left && (
                    <div>
                      <p>Mobile Image Left</p>
                      <img
                        src={getImageUrl(detailData.featured_mobile_image_left)}
                        style={styles.detailImage}
                      />
                    </div>
                  )}

                  {detailData.featured_mobile_image_right && (
                    <div>
                      <p>Mobile Image Right</p>
                      <img
                        src={getImageUrl(detailData.featured_mobile_image_right)}
                        style={styles.detailImage}
                      />
                    </div>
                  )}

                </div>

                <hr />

                <div>
                  <strong>Video File</strong>
                  <p>{detailData.video_url || "-"}</p>
                  {detailData.video_url && (
                    <div style={{ marginTop: "8px", maxWidth: "320px", backgroundColor: "#f3f4f6", padding: "6px", borderRadius: "6px" }}>
                      <video
                        src={getImageUrl(detailData.video_url)}
                        controls
                        style={{ width: "100%", maxHeight: "160px", borderRadius: "4px" }}
                      />
                    </div>
                  )}
                </div>
                <div>
                  <strong>bg color(hex code)</strong>
                  <p>{detailData.bg_color}</p>
                </div>
              </div>

              <div style={{ marginTop: "20px", textAlign: "right" }}>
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


        {/* TABLE */}
        {(permissions.read) && (
          <div style={styles.tableCard}>
            {/* Search bar */}
            <div style={styles.tableToolbar}>
              <input
                type="text"
                placeholder="Search by title,menu,menu item,category,template no, route..."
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
              <table style={styles.table}>
                <thead>
                  <tr>
                    <th style={styles.tableHeader}>No.</th>
                    <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("title_en")}>
                      <span style={styles.headerContent}>Title{getSortIcon("title_en")}</span>
                    </th>
                    {/* <th style={styles.tableHeader}>Title CH</th> */}
                    {/* <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("slug")}>
                      <span style={styles.headerContent}>Slug{getSortIcon("slug")}</span>
                    </th> */}
                    <th
                      style={{ ...styles.tableHeader, ...styles.sortableHeader }}
                      onClick={() => handleSort("menu_name")}
                    >
                      <span style={styles.headerContent}>
                        Menu {getSortIcon("menu_name")}
                      </span>
                    </th>

                    <th
                      style={{ ...styles.tableHeader, ...styles.sortableHeader }}
                      onClick={() => handleSort("menu_item_name")}
                    >
                      <span style={styles.headerContent}>
                        Menu Item  {getSortIcon("menu_item_name")}
                      </span>
                    </th>

                    <th
                      style={{ ...styles.tableHeader, ...styles.sortableHeader }}
                      onClick={() => handleSort("category_name")}
                    >
                      <span style={styles.headerContent}>
                        Category {getSortIcon("category_name")}
                      </span>
                    </th>

                    <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("template_no")}>
                      <span style={styles.headerContent}>Template No.{getSortIcon("template_no")}</span>
                    </th>
                    <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("sort_order")}>
                      <span style={styles.headerContent}>Sort Order {getSortIcon("sort_order")}</span>
                    </th>
                    <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("is_show_on_home")}>
                      <span style={styles.headerContent}>Show On Home {getSortIcon("is_show_on_home")}</span>
                    </th>
                    <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("status")}>
                      <span style={styles.headerContent}>Status {getSortIcon("status")}</span>
                    </th>
                    <th style={styles.tableHeader}>Action</th>
                  </tr>
                </thead>

                <tbody>
                  {paginatedData.length === 0 ? (
                    <tr>
                      <td colSpan={11} style={styles.emptyState}>
                        No pages found.
                      </td>
                    </tr>
                  ) : (
                    paginatedData.map((item: PageType, index: number) => (
                      <tr key={item.id} style={styles.tableRow}>
                        <td style={styles.tableCell}>{from + index}</td>
                        <td style={styles.tableCell} dangerouslySetInnerHTML={{ __html: item.title_en }} />
                        <td style={styles.tableCell}>{menus.find((menu: any) => Number(menu.id) === Number(item.menu_id))?.name_en || "-"}</td>
                        <td style={styles.tableCell}>{menuItems.find((menuItem: any) => Number(menuItem.id) === Number(item.menu_item_id))?.title_en || "-"}</td>
                        <td style={styles.tableCell} dangerouslySetInnerHTML={{ __html: categories.find((c: any) => Number(c.id) === Number(item.category_id))?.name_en || "-" }} />
                        <td style={styles.tableCell}>{item.template_no}</td>
                        <td style={styles.tableCell}>{item.sort_order}</td>
                        <td style={styles.tableCell}>{item.is_show_on_home ? "Yes" : "No"}</td>
                        <td style={styles.tableCell}>{item.status}</td>

                        {/* Action Column */}
                        <td style={styles.tableCell}>
                          <div style={styles.actionContainer}>
                            {item.status === 'preview' && (
                              <button
                                style={styles.previewBtn}
                                onClick={() => handlePreviewRedirect(item.menu_item_id || null)}
                              >
                                Preview
                              </button>
                            )}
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
                    ))
                  )}
                </tbody>
              </table>

            )}
            {totalPages > 1 && (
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
  label: { fontWeight: "600", fontSize: "12px" },
  input: { padding: "8px 10px", border: "1px solid #cbd5e1", borderRadius: "6px", fontSize: "12px" },
  error: { color: "red", fontSize: "12px", marginTop: "2px" },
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

  tableCell: {
    padding: "6px 8px", // Reduced padding for compactness
    textAlign: "left",
    fontSize: "12px",
    verticalAlign: "middle",
  },

  // Forces action buttons into a single row and prevents wrapping at high zoom/small screens
  actionContainer: {
    display: "flex",
    alignItems: "center",
    gap: "4px",
    flexWrap: "nowrap",
    whiteSpace: "nowrap",
  },

  detailBtn: {
    background: "#2563eb",
    color: "#fff",
    border: "none",
    padding: "4px 8px", // Compact padding
    cursor: "pointer",
    borderRadius: "4px",
    fontSize: "11px",
  },

  previewBtn: {
    background: "#51555c",
    color: "#fff",
    border: "none",
    padding: "4px 8px",
    cursor: "pointer",
    borderRadius: "4px",
    fontSize: "11px",
  },

  editBtn: {
    background: "orange",
    color: "#fff",
    border: "none",
    padding: "4px 8px",
    borderRadius: "4px",
    cursor: "pointer",
    fontSize: "11px",
  },

  deleteBtn: {
    background: "red",
    color: "#fff",
    border: "none",
    padding: "4px 8px",
    borderRadius: "4px",
    cursor: "pointer",
    fontSize: "11px",
  },

  row: {
    display: "flex",
    gap: "16px",
    width: "100%",
    boxSizing: "border-box",
  },
  formGroup: {
    flex: 1,
    minWidth: 0,
    display: "flex",
    flexDirection: "column",
  },

  pagination: { display: "flex", justifyContent: "center", alignItems: "center", gap: "10px", marginTop: "15px" },
  pageButton: { padding: "6px 14px", border: "none", borderRadius: "6px", cursor: "pointer", background: "#2563eb", color: "#fff", fontWeight: "600", fontSize: "12px" },
  pageInfo: { fontWeight: "600", color: "#475569", fontSize: "13px" },

  contentTextarea: {
    width: "90%",
    padding: "10px",
    border: "1px solid #ccc",
    borderRadius: "6px",
    minHeight: "60px",
  },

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
    boxShadow: "0 20px 25px -5px rgba(0,0,0,0.1)",
    overflowY: "auto",
  },

  detailContent: {
    maxHeight: "70vh",
    overflowY: "auto",
  },

  detailGrid: {
    display: "grid",
    gridTemplateColumns: "1fr 1fr",
    gap: "15px",
  },

  imageGrid: {
    display: "grid",
    gridTemplateColumns: "1fr 1fr",
    gap: "15px",
  },

  detailImage: {
    width: "100%",
    height: "220px",
    objectFit: "cover",
    borderRadius: "8px",
    border: "1px solid #ddd",
  },

  textarea: {
    padding: "12px",
    borderRadius: "8px",
    border: "1px solid #ccc",
    outline: "none",
    resize: "vertical",
    minHeight: "100px",
    fontFamily: "inherit",
    fontSize: "12px",
  },

  tableToolbar: {
    display: "flex",
    alignItems: "center",
    justifyContent: "flex-end",
    gap: "10px",
    marginBottom: "12px",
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

  cancelBtn: {
    padding: "8px 16px",
    backgroundColor: "#2563eb",
    color: "#fff",
    border: "none",
    borderRadius: "6px",
    cursor: "pointer",
    fontWeight: "600",
  }
};
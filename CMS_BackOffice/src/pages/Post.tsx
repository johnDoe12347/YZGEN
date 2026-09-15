import { useMemo, useState, useRef } from "react";
import Select, { components } from "react-select";
import LeftMenu from "../components/LeftMenu";
import CKEditorComponent from "../components/CKEditorComponent";
import ImageInput from "../components/ImageInput";
import { useGetPostStatusQuery } from "../hooks/useLookup";
import { useTemplateNoQuery } from "../hooks/useLookup";
import Swal from "sweetalert2";
import { useGetRBACMenuQuery } from "../hooks/useRbacMenu";
import { FaSort, FaSortUp, FaSortDown } from "react-icons/fa";
import { usePagination } from "../hooks/usePagination";
import { marked } from "marked";
import "../styles/post.css";
import {
  useGetPostsQuery,
  useCreatePostMutation,
  useUpdatePostMutation,
  useDeletePostMutation,
  useRemoveFileMutation,
  useRemoveImgFileMutation,
} from "../hooks/usePost";

type SortField = "title_en" | "is_enable_comment" | "department_name" | "menu_name" | "menu_item_name" | "category_name" | "slug" | "is_show_on_home" | "status" | "sort_order" | "template_no";
type SortDirection = "asc" | "desc" | null;

interface SortState {
  field: SortField | null;
  direction: SortDirection;
}

import { useGetAllCategoriesQuery } from "../hooks/useCategory";
import { useGetAllDepartmentsQuery } from "../hooks/useDepartments";
import { useGetAllMenusQuery } from "../hooks/useMenu";
import { useGetAllMenuItemsQuery } from "../hooks/useMenuItem";


import type { PostType } from "../interfaces/PostType";

export default function Post() {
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

    return allItems.find((i: any) => i.path === '/post')?.permissions
      || { create: false, read: false, update: false, delete: false };
  }, [rbacData, rbacLoading]);

  const public_web_url = import.meta.env.VITE_PUBLIC_WEB_URL;

  const handlePreviewRedirect = (menuItemId: number | null) => {
    const url = `${public_web_url}${menuItemId}`;
    // Open in a new tab securely
    window.open(url, '_blank', 'noopener,noreferrer');
  };

  const [currentPage, setCurrentPage] = useState(1);
  const [mobilePreview, setMobilePreview] = useState("");
  const [desktopPreview, setDesktopPreview] = useState("");
  const [detailData, setDetailData] = useState<PostType | null>(null);
  const [searchQuery, setSearchQuery] = useState("");
  const [sort, setSort] = useState<SortState>({ field: null, direction: null });


  const { data, isLoading } = useGetPostsQuery(currentPage);
  const { data: statusList = [] } = useGetPostStatusQuery();
  const { data: templateNo = [] } = useTemplateNoQuery();

  const categoryRes = useGetAllCategoriesQuery();
  const categories = Array.isArray(categoryRes.data)
    ? categoryRes.data
    : categoryRes.data?.data ?? [];

  const deptRes = useGetAllDepartmentsQuery();
  const departments = Array.isArray(deptRes.data)
    ? deptRes.data
    : deptRes.data?.data ?? [];

  const menuRes = useGetAllMenusQuery();
  const menus = Array.isArray(menuRes.data)
    ? menuRes.data
    : menuRes.data?.data ?? [];

  const menuitemRes = useGetAllMenuItemsQuery();
  const menuitems = Array.isArray(menuitemRes.data)
    ? menuitemRes.data
    : menuitemRes.data?.data ?? [];

  const posts = Array.isArray(data) ? data : data?.data || [];
  const PAGE_SIZE = 10;

  const processedPosts = useMemo(() => {
    let list = [...posts];

    const q = searchQuery.trim().toLowerCase();

    if (q) {
      list = list.filter((p) => {
        const categoryName =
          categories.find((c: any) => String(c.id) === String(p.category_id))
            ?.name_en ?? "";

        const departmentName =
          departments.find((d: any) => String(d.id) === String(p.department_id))
            ?.name_en ?? "";

        const menuName =
          menus.find((m: any) => String(m.id) === String(p.menu_id))
            ?.name_en ?? "";

        const menuItemName =
          menuitems.find((mi: any) => String(mi.id) === String(p.menu_item_id))
            ?.title_en ?? "";

        return (
          (p.title_en ?? "").toLowerCase().includes(q) ||
          categoryName.toLowerCase().includes(q) ||
          departmentName.toLowerCase().includes(q) ||
          menuName.toLowerCase().includes(q) ||
          menuItemName.toLowerCase().includes(q) ||
          String(p.template_no ?? "").toLowerCase().includes(q) ||
          String(p.sort_order ?? "").toLowerCase().includes(q)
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

          case "status":
            aVal = a.status ?? "";
            bVal = b.status ?? "";
            break;

          case "is_show_on_home":
            aVal = a.is_show_on_home ?? "";
            bVal = b.is_show_on_home ?? "";
            break;

          case "is_enable_comment":
            aVal = a.is_enable_comment ?? "";
            bVal = b.is_enable_comment ?? "";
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
            aVal = menuitems.find((menuitem: any) => menuitem.id === a.menu_item_id)?.title_en ?? "";
            bVal = menuitems.find((menuitem: any) => menuitem.id === b.menu_item_id)?.title_en ?? "";
            break;
          case "category_name":
            aVal = categories.find((category: any) => category.id === a.category_id)?.name_en ?? "";
            bVal = categories.find((category: any) => category.id === b.category_id)?.name_en ?? "";
            break;

          case "department_name":
            aVal = departments.find((department: any) => department.id === a.department_id)?.name_en ?? "";
            bVal = departments.find((department: any) => department.id === b.department_id)?.name_en ?? "";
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
  }, [posts, searchQuery, sort, menus, menuitems, categories, departments]);

  const { paginatedItems: paginatedData, totalPages, from } = usePagination(
    processedPosts,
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

  const createMutation = useCreatePostMutation();
  const updateMutation = useUpdatePostMutation();
  const deleteMutation = useDeletePostMutation();
  const removeFileMutation = useRemoveFileMutation();
  const removeImgFileMutation = useRemoveImgFileMutation();


  const [editId, setEditId] = useState<number | null>(null);
  const [videoPreview, setVideoPreview] = useState<string>("");

  const [form, setForm] = useState({
    author_id: "",
    category_id: "",
    department_id: "",
    title_en: "",
    title_my: "",
    title_ch: "",
    menu_id: "",
    menu_item_id: "",
    slug: "",
    tag: "",
    content_en: "",
    content_my: "",
    content_ch: "",
    featured_mobile_image: null as File | null,
    featured_desktop_image: null as File | null,
    video_url: null as File | string | null,
    short_description: {
      en: "",
      my: "",
      ch: "",
    },
    youtube_video_url: "",
    is_enable_comment: "1",
    status: "draft",
    is_public: "0",
    is_show_on_home: "0",
    template_no: "",
    sort_order: "",
    is_replace_preview: "0",
  });

  const resetForm = () => {
    setEditId(null);
    setMobilePreview("");
    setDesktopPreview("");
    setVideoPreview("");

    setForm({
      author_id: "",
      category_id: "",
      department_id: "",
      title_en: "",
      title_my: "",
      title_ch: "",
      slug: "",
      tag: "",
      menu_id: "",
      menu_item_id: "",
      content_en: "",
      content_my: "",
      content_ch: "",
      featured_mobile_image: null,
      featured_desktop_image: null,
      video_url: null,
      short_description: {
        en: "",
        my: "",
        ch: "",
      },
      youtube_video_url: "",
      is_enable_comment: "1",
      status: "draft",
      is_public: "0",
      is_show_on_home: "0",
      template_no: "",
      sort_order: "",
      is_replace_preview: "0",
    });

    setErrors({
      category_id: "",
      department_id: "",
      title_en: "",
      content_en: "",
      slug: "",
      template_no: "",
      sort_order: "",
    });
  };

  const [errors, setErrors] = useState({
    category_id: "",
    department_id: "",
    title_en: "",
    content_en: "",
    slug: "",
    template_no: "",
    sort_order: "",
  });

  const validate = () => {
    let valid = true;

    const newErrors = {
      category_id: "",
      department_id: "",
      title_en: "",
      content_en: "",
      slug: "",
      template_no: "",
      sort_order: "",
    };

    // Required Validation
    if (!form.category_id) {
      newErrors.category_id = "Category is required";
      valid = false;
    }

    if (!form.department_id) {
      newErrors.department_id = "Department is required";
      valid = false;
    }

    if (!form.title_en.trim()) {
      newErrors.title_en = "Title (English) is required";
      valid = false;
    }

    if (!form.content_en.trim()) {
      newErrors.content_en = "Content (English) is required";
      valid = false;
    }

    if (!form.slug.trim()) {
      newErrors.slug = "Slug is required";
      valid = false;
    }

    if (!form.template_no || !String(form.template_no).trim()) {
      newErrors.template_no = "Please Select Template Number";
      valid = false;
    }

    // Overwrites Prev state cleanly with all consolidated errors
    setErrors(newErrors);

    return valid;
  };

  const pageContainerRef = useRef<HTMLDivElement>(null);
  const handleEdit = (item: PostType) => {
    setEditId(item.id);

    setMobilePreview(getImageUrl(item.featured_mobile_image || null));
    setDesktopPreview(getImageUrl(item.featured_desktop_image || null));
    setVideoPreview(item.video_url ? getImageUrl(item.video_url) : "");

    setForm({
      author_id: String(item.author_id || ""),
      category_id: String(item.category_id || ""),
      department_id: String(item.department_id || ""),
      menu_id: String(item.menu_id || ""),
      menu_item_id: String(item.menu_item_id || ""),
      title_en: item.title_en || "",
      title_my: item.title_my || "",
      title_ch: item.title_ch || "",
      slug: item.slug || "",
      tag: item.tag || "",
      content_en: item.content_en || "",
      content_my: item.content_my || "",
      content_ch: item.content_ch || "",
      video_url: item.video_url || null,
      youtube_video_url: item.youtube_video_url || "",
      short_description: {
        en: item.short_description?.en ?? "",
        my: item.short_description?.my ?? "",
        ch: item.short_description?.ch ?? "",
      },
      is_enable_comment: item.is_enable_comment ? "1" : "0",
      status: item.status || "draft",
      is_public: item.is_public ? "1" : "0",
      is_show_on_home: item.is_show_on_home ? "1" : "0",
      featured_mobile_image: null,
      featured_desktop_image: null,
      template_no: item.template_no ? String(item.template_no) : "",
      sort_order: item.sort_order !== null && item.sort_order !== undefined ? String(item.sort_order) : "",
      is_replace_preview: item.is_replace_preview ? "1" : "0",
    });
    if (pageContainerRef.current) {
      pageContainerRef.current.scrollTo({ top: 0, behavior: "smooth" });
    }
  };

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();

    if (!validate()) return;

    const formData = new FormData();

    formData.append("author_id", form.author_id);
    formData.append("category_id", form.category_id);
    formData.append("department_id", form.department_id);
    formData.append("title_en", form.title_en);
    formData.append("title_my", form.title_my);
    formData.append("title_ch", form.title_ch);
    formData.append("slug", form.slug);
    formData.append("tag", form.tag);

    // IMPORTANT
    formData.append("menu_id", form.menu_id);
    formData.append("menu_item_id", form.menu_item_id);

    formData.append("content_en", form.content_en);
    formData.append("content_my", form.content_my);
    formData.append("content_ch", form.content_ch);

    formData.append("status", form.status);
    formData.append("is_show_on_home", form.is_show_on_home);
    formData.append("template_no", form.template_no);
    formData.append("is_public", form.is_public);

    formData.append("youtube_video_url", form.youtube_video_url);
    formData.append("is_enable_comment", form.is_enable_comment);
    formData.append("sort_order", form.sort_order);
    formData.append("short_description[en]", form.short_description.en || "");
    formData.append("short_description[my]", form.short_description.my || "");
    formData.append("short_description[ch]", form.short_description.ch || "");

    formData.append("is_replace_preview", form.is_replace_preview);

    if (form.video_url && form.video_url instanceof File) {
      formData.append("video_url", form.video_url);
    }

    if (form.featured_mobile_image) {
      formData.append(
        "featured_mobile_image",
        form.featured_mobile_image
      );
    }

    if (form.featured_desktop_image) {
      formData.append(
        "featured_desktop_image",
        form.featured_desktop_image
      );
    }

    for (const [key, value] of formData.entries()) {
      console.log(`${key}:`, value);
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
            Swal.fire("Success", "Post updated successfully", "success");
          },
        }
      );
    } else {
      createMutation.mutate(formData, {
        onSuccess: () => {
          resetForm();
          Swal.fire("Success", "Post created successfully", "success");
        },
      });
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
              text: "The Post has been deleted.",
              icon: "success",
              confirmButtonColor: "#2563eb",
            });
          },
        });
      }
    });
  };

  const handleRemoveVideo = (postId: number) => {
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
            id: postId,
            module: "post",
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

  const handleRemoveImage = (field: keyof typeof form, column: string) => {

    if (!editId) {
      setForm((prev) => ({ ...prev, [field]: null }));

      switch (column) {
        case "featured_mobile_image":
          setMobilePreview("");
          break;

        case "featured_desktop_image":
          setDesktopPreview("");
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
          module: "post",
          column,
        },
        {
          onSuccess: () => {
            setForm((prev) => ({
              ...prev,
              [field]: null,
            }));

            switch (column) {
              case "featured_mobile_image":
                setMobilePreview("");
                break;

              case "featured_desktop_image":
                setDesktopPreview("");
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

  const getImageUrl = (path: string | null) => {
    if (!path) return "";
    if (path.startsWith("http")) return path;
    return `${import.meta.env.VITE_API_URL}/storage/${path}`;
  };


  return (
    <div style={styles.wrapper}>
      <LeftMenu />

      <div ref={pageContainerRef} style={styles.page}>
        <h1 style={styles.title}>{editId ? "Update Post" : "Post Management"}</h1>

        {/* FORM CARD */}
        {(permissions.create || editId) && (
          <div style={styles.card}>
            <form onSubmit={handleSubmit} style={styles.form}>

              {/* TITLE */}
              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>Title (English)<span style={{ color: "red" }}> *</span></label>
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
                    <span style={styles.error}>
                      {errors.title_en}
                    </span>
                  )}
                </div>
                <div style={styles.formGroup}>
                  <label style={styles.label}>Title (Myanmar)</label>
                  <CKEditorComponent
                    key={`title-my-${editId}`}
                    value={form.title_my}
                    onChange={(value) => setForm((prev) => ({ ...prev, title_my: value, }))} />
                </div>
              </div>

              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>Title (Chinese)</label>
                  <CKEditorComponent
                    key={`title-ch-${editId}`}
                    value={form.title_ch}
                    onChange={(value) => setForm((prev) => ({ ...prev, title_ch: value, }))} />
                </div>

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
              </div>

              {/* GRID */}
              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>Category<span style={{ color: "red" }}> *</span></label>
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
                  {errors.category_id && (<span style={styles.error}>{errors.category_id}</span>)}
                </div>

                <div style={styles.formGroup}>
                  <label style={styles.label}>Department <span style={{ color: "red" }}> *</span></label>
                  <Select
                    options={departments.map((d: any) => ({ value: d.id, label: d.name_en }))}
                    value={departments.find((d: any) => String(d.id) === String(form.department_id)) ? { value: form.department_id, label: departments.find((d: any) => String(d.id) === String(form.department_id))?.name_en } : null}
                    onChange={(selected: any) => setForm({ ...form, department_id: selected ? String(selected.value) : "" })}
                    placeholder="search department"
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
                  {errors.department_id && (
                    <span style={styles.error}>
                      {errors.department_id}
                    </span>
                  )}
                </div>
              </div>

              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>Menu</label>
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
                  <label style={styles.label}>MenuItem</label>
                  <select
                    value={form.menu_item_id} onChange={(e) => setForm({ ...form, menu_item_id: e.target.value, })}
                    style={styles.input}
                  >
                    <option value="">Select Menu Item</option>

                    {menuitems
                      .filter((item: any) => String(item.menu_id) === String(form.menu_id))
                      .map((item: any) => (<option key={item.id} value={item.id}>{item.title_en}</option>
                      ))}
                  </select>
                </div>
              </div>

              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>Slug<span style={{ color: "red" }}> *</span></label>
                  <input
                    style={styles.input}
                    value={form.slug}
                    onChange={(e) =>
                      setForm({ ...form, slug: e.target.value })
                    }
                  />
                  {errors.slug && (
                    <span style={styles.error}>
                      {errors.slug}
                    </span>
                  )}
                </div>

                <div style={styles.formGroup}>
                  <label style={styles.label}>Tag</label>
                  <input
                    style={styles.input}
                    value={form.tag}
                    onChange={(e) =>
                      setForm({ ...form, tag: e.target.value })
                    }
                    placeholder="news, event, update"
                  />
                </div>
              </div>

              <div style={styles.row}>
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

                <div style={styles.formGroup}>
                  <label style={styles.label}>Public</label>

                  <select
                    style={styles.input}
                    value={form.is_public}
                    onChange={(e) =>
                      setForm({ ...form, is_public: e.target.value })
                    }
                  >
                    <option value="1">Yes</option>
                    <option value="0">No</option>
                  </select>
                </div>
              </div>

              {/* IMAGE */}
              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <ImageInput
                    label="Mobile Image (jpg,jpeg,png,webp,svg)[Max:5MB]"
                    file={form.featured_mobile_image}
                    preview={mobilePreview}
                    onChange={(file) => {
                      setForm({
                        ...form,
                        featured_mobile_image: file,
                      });
                      setMobilePreview(file ? URL.createObjectURL(file) : "");
                    }}
                    onRemove={() => handleRemoveImage("featured_mobile_image", "featured_mobile_image")}

                  />
                </div>

                <div style={styles.formGroup}>

                  <ImageInput
                    label="Desktop Image (jpg,jpeg,png,webp,svg)[Max:5MB]"
                    file={form.featured_desktop_image}
                    preview={desktopPreview}
                    onChange={(file) => {
                      setForm({
                        ...form,
                        featured_desktop_image: file,
                      });
                      setDesktopPreview(file ? URL.createObjectURL(file) : "");
                    }}
                    onRemove={() => handleRemoveImage("featured_desktop_image", "featured_desktop_image")}

                  />
                </div>
              </div>

              {/* CONTENT */}
              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>Content(EN)<span style={{ color: "red" }}> *</span></label>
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
                  {errors.content_en && (
                    <span style={styles.error}>
                      {errors.content_en}
                    </span>
                  )}
                </div>

                <div style={styles.formGroup}>
                  <label style={styles.label} >Content(MY)</label>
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
                  <label style={styles.label}>Content(CH)</label>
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

                <div style={styles.formGroup}>
                  <label style={styles.label}>Enable Comment</label>

                  <select
                    style={styles.input}
                    value={form.is_enable_comment}
                    onChange={(e) =>
                      setForm({
                        ...form,
                        is_enable_comment: e.target.value,
                      })
                    }
                  >
                    <option value="1">Yes</option>
                    <option value="0">No</option>
                  </select>
                </div>
              </div>

              <div style={styles.row}>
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
              </div>

              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>Short Description (EN)</label>
                  <CKEditorComponent
                    key={`short-en-${editId}`}
                    value={form.short_description.en}
                    onChange={(value) =>
                      setForm((prev) => ({ ...prev, short_description: { ...prev.short_description, en: value } }))
                    }
                  />
                </div>

                <div style={styles.formGroup}>
                  <label style={styles.label}>Short Description (MY)</label>
                  <CKEditorComponent
                    key={`short-my-${editId}`}
                    value={form.short_description.my}
                    onChange={(value) =>
                      setForm((prev) => ({ ...prev, short_description: { ...prev.short_description, my: value } }))
                    }
                  />
                </div>

              </div>
              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>Short Description (CH)</label>
                  <CKEditorComponent
                    key={`short-ch-${editId}`}
                    value={form.short_description.ch}
                    onChange={(value) =>
                      setForm((prev) => ({ ...prev, short_description: { ...prev.short_description, ch: value } }))
                    }
                  />
                </div>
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
                    style={styles.input}
                  >
                    <option value="0">No</option>
                    <option value="1">Yes</option>
                  </select>
                </div>
              </div>

              {/* BUTTONS */}
              <div style={{ display: "flex", gap: "10px" }}>
                <button type="submit" style={styles.button}>
                  {editId ? "Update Post" : "Create Post"}
                </button>

                <button
                  type="button"
                  onClick={resetForm}
                  style={{ ...styles.button, background: "#6b7280" }}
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

              <h2>Post Details</h2>

              <hr style={{ margin: "15px 0" }} />

              <div style={styles.detailContent}>

                <div style={styles.detailGrid}>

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
                    <strong>Category</strong>
                    <div
                      dangerouslySetInnerHTML={{
                        __html:
                          categories.find(
                            (m: any) => Number(m.id) === Number(detailData.category_id)
                          )?.name_en || "-",
                      }}
                    />
                  </div>

                  <div>
                    <strong>Department</strong>
                    <p>
                      {departments.find((m: any) => Number(m.id) === Number(detailData.department_id))?.name_en || "-"}
                    </p>
                    <td style={styles.tableCell}>{ }</td>
                  </div>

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
                      {menuitems.find((m: any) => Number(m.id) === Number(detailData.menu_item_id))?.title_en || "-"}
                    </p>
                    <td style={styles.tableCell}>{ }</td>
                  </div>

                  <div>
                    <strong>Slug</strong>
                    <p>{detailData.slug}</p>
                  </div>

                  <div>
                    <strong>Tag</strong>
                    <p>{detailData.tag}</p>
                  </div>

                  <div>
                    <strong>Status</strong>
                    <p>{detailData.status}</p>
                  </div>

                  <div>
                    <strong>Public</strong>
                    <p>{detailData.is_public ? "Yes" : "No"}</p>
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

                  <div>
                    <strong>Enable Comment</strong>
                    <p>{detailData.is_enable_comment ? "Yes" : "No"}</p>
                  </div>

                  <div>
                    <strong>You Tube Video URL</strong>
                    <p>{detailData.youtube_video_url || "-"}</p>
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
                    __html: marked.parse(detailData.short_description?.en || "") as string,
                  }}
                />
                <hr />

                <h3>Short Description (MY) </h3>

                <div
                  className="detail-rich-content"
                  dangerouslySetInnerHTML={{
                    __html: marked.parse(detailData.short_description?.my || "") as string,
                  }}
                />
                <hr />

                <h3>Short Description (CH) </h3>

                <div
                  className="detail-rich-content"
                  dangerouslySetInnerHTML={{
                    __html: marked.parse(detailData.short_description?.ch || "") as string,
                  }}
                />
                <hr />

                <h3>Images</h3>

                <div style={styles.imageGrid}>

                  {detailData.featured_desktop_image && (
                    <div>
                      <p>Desktop Image</p>
                      <img
                        src={getImageUrl(detailData.featured_desktop_image)}
                        style={styles.detailImage}
                      />
                    </div>
                  )}

                  {detailData.featured_mobile_image && (
                    <div>
                      <p>Mobile Image</p>
                      <img
                        src={getImageUrl(detailData.featured_mobile_image)}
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

        {/* TABLE CARD */}
        {(permissions.read) && (
          <div style={styles.tableCard}>
            {/* Search bar */}
            <div style={styles.tableToolbar}>
              <input
                type="text"
                placeholder="Search by title,category,department,menu,menuitem,template no"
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
                      <th style={{ ...styles.tableheader, ...styles.sortableHeader }} onClick={() => handleSort("title_en")}>
                        <span style={styles.headerContent}>Title{getSortIcon("title_en")}</span>
                      </th>
                      <th
                        style={{ ...styles.tableheader, ...styles.sortableHeader }}
                        onClick={() => handleSort("category_name")}
                      >
                        <span style={styles.headerContent}>
                          Category {getSortIcon("category_name")}
                        </span>
                      </th>
                      <th
                        style={{ ...styles.tableheader, ...styles.sortableHeader }}
                        onClick={() => handleSort("department_name")}
                      >
                        <span style={styles.headerContent}>
                          Department {getSortIcon("department_name")}
                        </span>
                      </th>
                      <th
                        style={{ ...styles.tableheader, ...styles.sortableHeader }}
                        onClick={() => handleSort("menu_name")}
                      >
                        <span style={styles.headerContent}>
                          Menu {getSortIcon("menu_name")}
                        </span>
                      </th>

                      <th
                        style={{ ...styles.tableheader, ...styles.sortableHeader }}
                        onClick={() => handleSort("menu_item_name")}
                      >
                        <span style={styles.headerContent}>
                          Menu Item  {getSortIcon("menu_item_name")}
                        </span>
                      </th>
                      <th style={{ ...styles.tableheader, ...styles.sortableHeader }} onClick={() => handleSort("template_no")}>
                        <span style={styles.headerContent}>Template No.{getSortIcon("template_no")}</span>
                      </th>
                      <th style={{ ...styles.tableheader, ...styles.sortableHeader }} onClick={() => handleSort("sort_order")}>
                        <span style={styles.headerContent}>Sort Order {getSortIcon("sort_order")}</span>
                      </th>
                      <th style={{ ...styles.tableheader, ...styles.sortableHeader }} onClick={() => handleSort("is_show_on_home")}>
                        <span style={styles.headerContent}>Show On Home {getSortIcon("is_show_on_home")}</span>
                      </th>
                      <th style={{ ...styles.tableheader, ...styles.sortableHeader }} onClick={() => handleSort("is_enable_comment")}>
                        <span style={styles.headerContent}>Enable Comment {getSortIcon("is_enable_comment")}</span>
                      </th>
                      <th style={{ ...styles.tableheader, ...styles.sortableHeader }} onClick={() => handleSort("status")}>
                        <span style={styles.headerContent}>Status {getSortIcon("status")}</span>
                      </th>
                      <th style={styles.tableheader}>Action</th>
                    </tr>
                  </thead>

                  <tbody>
                    {paginatedData.map((item: PostType, index: number) => (
                      <tr key={item.id}>
                        <td style={styles.tableCell}>{from + index}</td>
                        <td style={styles.tableCell} dangerouslySetInnerHTML={{ __html: item.title_en }} />
                        <td style={styles.tableCell} dangerouslySetInnerHTML={{ __html: categories.find((c: any) => String(c.id) === String(item.category_id))?.name_en || "-" }} />
                        <td style={styles.tableCell}>
                          {
                            departments.find(
                              (d: any) => String(d.id) === String(item.department_id)
                            )?.name_en || "-"
                          }
                        </td>
                        <td style={styles.tableCell}>
                          {
                            menus.find(
                              (m: any) => String(m.id) === String(item.menu_id)
                            )?.name_en || "-"
                          }
                        </td>
                        <td style={styles.tableCell}>
                          {
                            menuitems.find(
                              (mi: any) => String(mi.id) === String(item.menu_item_id)
                            )?.title_en || "-"
                          }
                        </td>
                        <td style={styles.tableCell}>{item.template_no}</td>
                        <td style={styles.tableCell}>{item.sort_order}</td>
                        <td style={styles.tableCell}>{item.is_show_on_home ? "Yes" : "No"}</td>
                        <td style={styles.tableCell}>{item.is_enable_comment ? "Yes" : "No"}</td>
                        <td style={styles.tableCell}>{item.status}</td>

                        <td style={styles.tableCell}>
                          <div style={styles.actionWrapper}>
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
                                type="button"
                                style={styles.editBtn}
                                onClick={() => handleEdit(item)}
                              >
                                Edit
                              </button>
                            )}

                            {permissions.delete && (
                              <button
                                type="button"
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

  row: {
    display: "flex",
    gap: "16px",
    width: "100%",
    boxSizing: "border-box",
  },
  formGroup: {
    flex: 1,
    minWidth: 0, // Prevents flex items from overflowing past the row width
    display: "flex",
    flexDirection: "column",
  },

  pagination: { display: "flex", justifyContent: "center", alignItems: "center", gap: "10px", marginTop: "15px" },
  pageButton: { padding: "6px 14px", border: "none", borderRadius: "6px", cursor: "pointer", background: "#2563eb", color: "#fff", fontWeight: "600", fontSize: "12px" },
  pageInfo: { fontWeight: "600", color: "#475569", fontSize: "12px" },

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
    resize: "vertical", // allow only vertical resize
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
  actionWrapper: {
    display: "grid",
    gridTemplateColumns: "repeat(2, auto)", // Exactly two buttons per row
    gap: "5px",                             // Space between buttons
    alignItems: "center",
  },

  editBtn: {
    background: "orange",
    color: "#fff",
    border: "none",
    padding: "4px 8px",
    cursor: "pointer",
    borderRadius: "4px",
    fontSize: "11px",
  },

  deleteBtn: {
    background: "red",
    color: "#fff",
    border: "none",
    padding: "4px 8px",
    cursor: "pointer",
    borderRadius: "4px",
    fontSize: "11px",
  },

  detailBtn: {
    background: "#2563eb",
    color: "#fff",
    border: "none",
    padding: "4px 8px",
    cursor: "pointer",
    borderRadius: "4px",
  },

  previewBtn: {
    background: "#51555c",
    color: "#fff",
    border: "none",
    padding: "4px 8px",
    cursor: "pointer",
    borderRadius: "4px",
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

}
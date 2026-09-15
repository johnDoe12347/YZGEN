import { useMemo, useState,useRef } from "react";
import Select, { components } from "react-select";
import LeftMenu from "../components/LeftMenu";
import type { BannerType } from "../interfaces/BannerType";
import CKEditorComponent from "../components/CKEditorComponent";
import ImageInput from "../components/ImageInput";
import { useGetAllPagesQuery } from "../hooks/usePage";
import { useGetBannerStatusQuery } from "../hooks/useLookup";
import { useTemplateNoQuery } from "../hooks/useLookup";
import Swal from "sweetalert2";
import { useGetRBACMenuQuery } from "../hooks/useRbacMenu";
import { FaSort, FaSortUp, FaSortDown } from "react-icons/fa";
import { usePagination } from "../hooks/usePagination";
import {
  useGetBannersQuery,
  useCreateBannerMutation,
  useUpdateBannerMutation,
  useDeleteBannerMutation,
  useRemoveFileMutation
} from "../hooks/useBanner";

type SortField = "title_en" | "page_name" | "is_show_on_home" | "status" | "sort_order" | "template_no";
type SortDirection = "asc" | "desc" | null;

interface SortState {
  field: SortField | null;
  direction: SortDirection;
}

export default function Banner() {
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

    return allItems.find((i: any) => i.path === '/banner')?.permissions
      || { create: false, read: false, update: false, delete: false };
  }, [rbacData, rbacLoading]);

  const public_web_url = import.meta.env.VITE_PUBLIC_WEB_URL;

  const handlePreviewRedirect = (menuItemId: number | null) => {
    const url = `${public_web_url}${menuItemId}`;
    window.open(url, '_blank', 'noopener,noreferrer');
  };

  const [form, setForm] = useState({
    title_en: "",
    title_my: "",
    title_ch: "",
    link_uri: "",
    short_description_en: "",
    short_description_my: "",
    short_description_ch: "",
    image_desktop_url_en: null as File | null,
    image_mobile_url_en: null as File | null,
    image_desktop_url_my: null as File | null,
    image_mobile_url_my: null as File | null,
    image_desktop_url_ch: null as File | null,
    image_mobile_url_ch: null as File | null,
    image_desktop_size: "",
    image_mobile_size: "",
    page_id: "",
    sort_order: "",
    content_en: "",
    content_my: "",
    content_ch: "",
    status: "draft",
    is_show_on_home: "0",
    template_no: "",
    is_replace_preview: "0"
  });

  const [imagePreview, setImagePreview] = useState({
    desktop_en: "",
    mobile_en: "",
    desktop_my: "",
    mobile_my: "",
    desktop_ch: "",
    mobile_ch: "",
  });

  const [editId, setEditId] = useState<number | null>(null);
  const [currentPage, setCurrentPage] = useState(1);
  const PAGE_SIZE = 10;

  const { data, isLoading } = useGetBannersQuery();
  const { data: pages = [] } = useGetAllPagesQuery();
  const { data: statusList = [] } = useGetBannerStatusQuery();
  const { data: templateNo = [] } = useTemplateNoQuery();
  
  const [detailData, setDetailData] = useState<BannerType | null>(null);
  const [searchQuery, setSearchQuery] = useState("");
  const [sort, setSort] = useState<SortState>({ field: null, direction: null });

  const createMutation = useCreateBannerMutation();
  const updateMutation = useUpdateBannerMutation();
  const deleteMutation = useDeleteBannerMutation();
  const removeFileMutation = useRemoveFileMutation();

  const banners = Array.isArray(data) ? data : (data?.data || []);

  const processedBanners = useMemo(() => {
    let list = [...banners];

    const q = searchQuery.trim().toLowerCase();
    if (q) {
      list = list.filter(
        (p) =>
          (p.title_en ?? "").toLowerCase().includes(q)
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

          case "page_name":
            aVal = pages.find((page: any) => page.id === a.page_id)?.title_en ?? "";
            bVal = pages.find((page: any) => page.id === b.page_id)?.title_en ?? "";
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
  }, [banners, searchQuery, sort, pages]);

 const { paginatedItems: paginatedData, totalPages, from } = usePagination(
    processedBanners,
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

  const [errors, setErrors] = useState({
    title_en: "",
    page_id: "",
    sort_order: "",
    content_en: "",
    short_description_en: "",
    template_no: "",
  });

  const resetForm = () => {
    setEditId(null);

    setForm({
      title_en: "",
      title_my: "",
      title_ch: "",
      link_uri: "",
      short_description_en: "",
      short_description_my: "",
      short_description_ch: "",
      image_desktop_url_en: null,
      image_mobile_url_en: null,
      image_desktop_url_my: null,
      image_mobile_url_my: null,
      image_desktop_url_ch: null,
      image_mobile_url_ch: null,
      image_desktop_size: "",
      image_mobile_size: "",
      page_id: "",
      sort_order: "",
      content_en: "",
      content_my: "",
      content_ch: "",
      status: "draft",
      is_show_on_home: "0",
      template_no: "",
      is_replace_preview: "0"
    });

    setImagePreview({
      desktop_en: "",
      mobile_en: "",
      desktop_my: "",
      mobile_my: "",
      desktop_ch: "",
      mobile_ch: "",
    });
  };

  //  const safeData = Array.isArray(data) ? data : [];
  //VALIDATION
  const validate = () => {
    let valid = true;

    const error = {
      title_en: "",
      page_id: "",
      sort_order: "",
      content_en: "",
      short_description_en: "",
      template_no: "",
    };

    // FIX: Use 'banners' instead of 'safeData' and use optional chaining
    const isDuplicateTitle = banners.some(
      (item: BannerType) =>
        item.title_en?.toLowerCase() === form.title_en?.trim().toLowerCase() &&
        item.id !== editId
    );

    const isDuplicateSortOrder = banners.some(
      (item: BannerType) =>
        String(item.sort_order) === String(form.sort_order) &&
        item.id !== editId
    );
    if (!form.title_en.trim()) {
      error.title_en = "Title is required";
      valid = false;
    }

    if (!form.sort_order.trim()) {
      error.sort_order = "SortOrder is required";
      valid = false;
    }

    if (!form.page_id) {
      error.page_id = "Page is required";
      valid = false;
    }

    if (isDuplicateTitle) {
      error.title_en = "Title already exists";
      valid = false;
    }

    if (!form.content_en.trim()) {
      error.content_en = "Content (EN) is required";
      valid = false;
    }

    if (!form.short_description_en?.trim()) {
      error.short_description_en = "Description (EN) is required";
      valid = false;
    }

    if (isDuplicateSortOrder) {
      error.sort_order = "Sort order already exists";
      valid = false;
    }

    if (!form.template_no || !String(form.template_no).trim()) {
      error.template_no = "Please Select Template Number";
      valid = false;
    }

    setErrors(error);
    return valid;
  };

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();

    // Run frontend validation
    if (!validate()) {
      return;
    }

    const formData = new FormData();

    formData.append("title_en", form.title_en.trim());
    formData.append("page_id", form.page_id);
    formData.append("sort_order", form.sort_order.trim());
    formData.append("status", form.status);
    formData.append("content_en", form.content_en);
    formData.append("short_description_en", form.short_description_en.trim());
    formData.append("template_no", form.template_no);


    formData.append("is_show_on_home", form.is_show_on_home === "1" ? "1" : "0");
    if (form.image_desktop_size && form.image_desktop_size.trim() !== "") {
      formData.append("image_desktop_size", form.image_desktop_size);
    }
    if (form.image_mobile_size && form.image_mobile_size.trim() !== "") {
      formData.append("image_mobile_size", form.image_mobile_size);
    }
    if (form.title_my?.trim()) formData.append("title_my", form.title_my.trim());
    if (form.title_ch?.trim()) formData.append("title_ch", form.title_ch.trim());
    if (form.content_my?.trim()) formData.append("content_my", form.content_my);
    if (form.content_ch?.trim()) formData.append("content_ch", form.content_ch);
    if (form.link_uri?.trim()) formData.append("link_uri", form.link_uri.trim());
    if (form.short_description_my?.trim()) formData.append("short_description_my", form.short_description_my.trim());
    if (form.short_description_ch?.trim()) formData.append("short_description_ch", form.short_description_ch.trim());
    if (form.image_desktop_url_en) formData.append("image_desktop_url_en", form.image_desktop_url_en);
    if (form.image_mobile_url_en) formData.append("image_mobile_url_en", form.image_mobile_url_en);
    if (form.image_desktop_url_my) formData.append("image_desktop_url_my", form.image_desktop_url_my);
    if (form.image_mobile_url_my) formData.append("image_mobile_url_my", form.image_mobile_url_my);
    if (form.image_desktop_url_ch) formData.append("image_desktop_url_ch", form.image_desktop_url_ch);
    if (form.image_mobile_url_ch) formData.append("image_mobile_url_ch", form.image_mobile_url_ch);

    formData.append("is_replace_preview", form.is_replace_preview === "1" ? "1" : "0");

    if (editId) {
      updateMutation.mutate(
        { id: editId, data: formData },
        {
          onSuccess: () => {
            resetForm();
          },
        }
      );
    } else {
      createMutation.mutate(formData, {
        onSuccess: () => {
          resetForm();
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

  //EDIT
  const handleEdit = (item: BannerType) => {
    setEditId(item.id);

    setImagePreview({
      desktop_en: getImageUrl(item.image_desktop_url_en),
      mobile_en: getImageUrl(item.image_mobile_url_en),
      desktop_my: getImageUrl(item.image_desktop_url_my),
      mobile_my: getImageUrl(item.image_mobile_url_my),
      desktop_ch: getImageUrl(item.image_desktop_url_ch),
      mobile_ch: getImageUrl(item.image_mobile_url_ch),
    });

    setForm({
      title_en: item.title_en || "",
      title_my: item.title_my || "",
      title_ch: item.title_ch || "",
      link_uri: (item as any).link_uri || "",
      short_description_en: (item as any).short_description_en || "",
      short_description_my: (item as any).short_description_my || "",
      short_description_ch: (item as any).short_description_ch || "",
      image_desktop_url_en: null,
      image_mobile_url_en: null,
      image_desktop_url_my: null,
      image_mobile_url_my: null,
      image_desktop_url_ch: null,
      image_mobile_url_ch: null,
      image_desktop_size: "",
      image_mobile_size: "",
      page_id: String(item.page_id || ""),
      sort_order: String(item.sort_order || ""),
      content_en: item.content_en || "",
      content_my: item.content_my || "",
      content_ch: item.content_ch || "",
      status: item.status || "draft",
      is_show_on_home: item.is_show_on_home ? "1" : "0",
      template_no: item.template_no ? String(item.template_no) : "",
      is_replace_preview: item.is_replace_preview ? "1" : "0",
    });
     if (pageContainerRef.current) {
    pageContainerRef.current.scrollTo({ top: 0, behavior: "smooth" });
  }
  };

  const handleRemoveImage = (
    field: keyof typeof form,
    previewField: keyof typeof imagePreview,
    column: string
  ) => {
    // Remove unsaved file
    if (!editId) {
      setForm((prev) => ({
        ...prev,
        [field]: null,
      }));

      setImagePreview((prev) => ({
        ...prev,
        [previewField]: "",
      }));

      return;
    }

    // Remove saved file from server
    removeFileMutation.mutate(
      {
        id: editId,
        module: "banner",
        column,
      },
      {
        onSuccess: () => {
          setForm((prev) => ({
            ...prev,
            [field]: null,
          }));

          setImagePreview((prev) => ({
            ...prev,
            [previewField]: "",
          }));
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
            Swal.fire({
              title: "Deleted!",
              text: "The Banner has been deleted.",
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
        <h1 style={styles.title}>{editId ? "Update Banner" : "Banners Management"}</h1>

        {/* FORM */}
        {(permissions.create || editId) && (
          <div style={styles.card}>
            <form onSubmit={handleSubmit} style={styles.form}>

              {/* TITLE EN */}
              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>Title (English)<span style={{ color: "red" }}>*</span></label>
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

                <div style={styles.formGroup}>
                  <label style={styles.label}>Title (Myanmar)</label>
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
              </div>

              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>Title (Chinese)</label>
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

                {/* PAGE */}
                <div style={styles.formGroup}>
                  <label style={styles.label}>Page<span style={{ color: "red" }}>*</span></label>
                  <Select
                        options={pages.map((c: any) => ({ value: c.id, label: c.title_en }))}
                        value={pages.find((c: any) => String(c.id) === String(form.page_id)) ? { value: form.page_id, label: pages.find((c: any) => String(c.id) === String(form.page_id))?.title_en } : null}
                        onChange={(selected: any) => setForm({ ...form, page_id: selected ? String(selected.value) : "" })}
                        placeholder="search page"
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
                  {errors.page_id && (
                    <span style={styles.error}>{errors.page_id}</span>
                  )}
                </div>
              </div>

              {/* SORT ORDER + STATUS */}
              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>Sort Order<span style={{ color: "red" }}>*</span></label>
                  <input
                    type="number"
                    value={form.sort_order}
                    onChange={(e) => setForm({ ...form, sort_order: e.target.value })}
                    style={styles.input}
                  />
                  {errors.sort_order && (
                    <span style={styles.error}>{errors.sort_order}</span>
                  )}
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

              {/* IMAGE EN */}
              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <ImageInput
                    label="Desktop Image (EN) (jpg,jpeg,png,webp,svg)[Max:5MB]"
                    file={form.image_desktop_url_en}
                    preview={imagePreview.desktop_en}
                    onChange={(file) => {
                      setForm({
                        ...form,
                        image_desktop_url_en: file,
                      });

                      setImagePreview({
                        ...imagePreview,
                        desktop_en: file ? URL.createObjectURL(file) : "",
                      });
                    }}
                    onRemove={() =>
                      handleRemoveImage(
                        "image_desktop_url_en",
                        "desktop_en",
                        "image_desktop_url_en"
                      )
                    }
                  />
                </div>

                <div style={styles.formGroup}>
                  <ImageInput
                    label="Desktop Image (MY) (jpg,jpeg,png,webp,svg)[Max:5MB]"
                    file={form.image_desktop_url_my}
                    preview={imagePreview.desktop_my}
                    onChange={(file) => {
                      setForm({ ...form, image_desktop_url_my: file });

                      setImagePreview({ ...imagePreview, desktop_my: file ? URL.createObjectURL(file) : "", });
                    }}
                    onRemove={() =>
                      handleRemoveImage(
                        "image_desktop_url_my",
                        "desktop_my",
                        "image_desktop_url_my"
                      )
                    }
                  />
                </div>
              </div>

              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <ImageInput
                    label="Desktop Image (CH) (jpg,jpeg,png,webp,svg)[Max:5MB]"
                    file={form.image_desktop_url_ch}
                    preview={imagePreview.desktop_ch}
                    onChange={(file) => {
                      setForm({ ...form, image_desktop_url_ch: file });

                      setImagePreview({ ...imagePreview, desktop_ch: file ? URL.createObjectURL(file) : "", });
                    }}
                    onRemove={() =>
                      handleRemoveImage(
                        "image_desktop_url_ch",
                        "desktop_ch",
                        "image_desktop_url_ch"
                      )
                    }
                  />
                </div>

                <div style={styles.formGroup}>
                  <ImageInput
                    label="Mobile Image (EN) (jpg,jpeg,png,webp,svg)[Max:5MB]"
                    file={form.image_mobile_url_en}
                    preview={imagePreview.mobile_en}
                    onChange={(file) => {
                      setForm({ ...form, image_mobile_url_en: file });

                      setImagePreview({ ...imagePreview, mobile_en: file ? URL.createObjectURL(file) : "", });
                    }}
                    onRemove={() =>
                      handleRemoveImage(
                        "image_mobile_url_en",
                        "mobile_en",
                        "image_mobile_url_en"
                      )
                    }
                  />
                </div>
              </div>

              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <ImageInput
                    label="Mobile Image (MY) (jpg,jpeg,png,webp,svg)[Max:5MB]"
                    file={form.image_mobile_url_my}
                    preview={imagePreview.mobile_my}
                    onChange={(file) => {
                      setForm({ ...form, image_mobile_url_my: file });

                      setImagePreview({ ...imagePreview, mobile_my: file ? URL.createObjectURL(file) : "", });
                    }}
                    onRemove={() =>
                      handleRemoveImage(
                        "image_mobile_url_my",
                        "mobile_my",
                        "image_mobile_url_my"
                      )
                    }
                  />
                </div>

                <div style={styles.formGroup}>
                  <ImageInput
                    label="Mobile Image (CH) (jpg,jpeg,png,webp,svg)[Max:5MB]"
                    file={form.image_mobile_url_ch}
                    preview={imagePreview.mobile_ch}
                    onChange={(file) => {
                      setForm({ ...form, image_mobile_url_ch: file });

                      setImagePreview({ ...imagePreview, mobile_ch: file ? URL.createObjectURL(file) : "", });
                    }}
                    onRemove={() =>
                      handleRemoveImage(
                        "image_mobile_url_ch",
                        "mobile_ch",
                        "image_mobile_url_ch"
                      )
                    }
                  />
                </div>
              </div>

              {/* CONTENT EN */}
              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>Content (EN)<span style={{ color: "red" }}>*</span></label>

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
                    <span style={styles.error}>{errors.content_en}</span>
                  )}
                </div>

                {/* CONTENT MY */}
                <div style={styles.formGroup}>
                  <label style={styles.label}>Content (MY)</label>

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

              {/* CONTENT CH */}

              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>Content (CH)</label>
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

              {/* LINK */}
              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>Link URL</label>
                  <input
                    value={form.link_uri}
                    onChange={(e) =>
                      setForm({ ...form, link_uri: e.target.value })
                    }
                    style={styles.input}
                  />
                </div>

                <div style={styles.formGroup}>
                  <label style={styles.label}>Short Description (EN)<span style={{ color: "red" }}>*</span></label>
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
                  {errors.short_description_en && (
                    <span style={styles.error}>{errors.short_description_en}</span>
                  )}
                </div>
              </div>

              {/* SHORT DESCRIPTION */}
              <div style={styles.row}>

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

              <div style={{ gridColumn: "1 / -1" }}></div>
              <div style={{ display: "flex", gap: "10px" }}>
                <button type="submit" style={styles.button}>
                  {editId ? "Update Banner" : "Create Banner"}
                </button>

                <button
                  type="button"
                  onClick={() => window.location.reload()}
                  style={{
                    ...styles.button,
                    background: "#6b7280",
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

              <h2>Banner Details</h2>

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
                    <strong>Page</strong>
                    <p>
                      {pages.find((m: any) => Number(m.id) === Number(detailData.page_id))?.title_en || "-"}
                    </p>
                    <td style={styles.tableCell}>{ }</td>
                  </div>

                  <div>
                    <strong>Sort Order</strong>
                    <p>{detailData.sort_order}</p>
                  </div>

                  <div>
                    <strong>Status</strong>
                    <p>{detailData.status}</p>
                  </div>

                  <div>
                    <strong>Link URL</strong>
                    <p>{detailData.link_uri}</p>
                  </div>

                  <div>
                    <strong>Template No.</strong>
                    <p>{detailData.template_no}</p>
                  </div>

                  <div>
                    <strong>Show On Home</strong>
                    <p>{detailData.is_show_on_home ? "Yes" : "No"}</p>
                  </div>

                </div>
                <hr />

                <h3>Content (EN)</h3>

                <div
                  dangerouslySetInnerHTML={{
                    __html: detailData.content_en || "-",
                  }}
                />

                <hr />

                <h3>Content (MY)</h3>

                <div
                  dangerouslySetInnerHTML={{
                    __html: detailData.content_my || "-",
                  }}
                />

                <hr />

                <h3>Content (CH)</h3>

                <div
                  dangerouslySetInnerHTML={{
                    __html: detailData.content_ch || "-",
                  }}
                />
                <hr />

                <h3>Short Description (EN) </h3>

                <div
                  dangerouslySetInnerHTML={{
                    __html: detailData.short_description_en || "-",
                  }}
                />
                <hr />

                <h3>Short Description (MY) </h3>

                <div
                  dangerouslySetInnerHTML={{
                    __html: detailData.short_description_my || "-",
                  }}
                />
                <hr />

                <h3>Short Description (CH) </h3>

                <div
                  dangerouslySetInnerHTML={{
                    __html: detailData.short_description_ch || "-",
                  }}
                />
                <hr />


                <h3>Images</h3>

                <div style={styles.imageGrid}>

                  {detailData.image_desktop_url_en && (
                    <div>
                      <p>Desktop Image (EN)</p>
                      <img
                        src={getImageUrl(detailData.image_desktop_url_en)}
                        style={styles.detailImage}
                      />
                    </div>
                  )}

                  {detailData.image_desktop_url_my && (
                    <div>
                      <p>Desktop Image (MY)</p>
                      <img
                        src={getImageUrl(detailData.image_desktop_url_my)}
                        style={styles.detailImage}
                      />
                    </div>
                  )}

                  {detailData.image_desktop_url_ch && (
                    <div>
                      <p>Desktop Image (CH)</p>
                      <img
                        src={getImageUrl(detailData.image_desktop_url_ch)}
                        style={styles.detailImage}
                      />
                    </div>
                  )}

                  {detailData.image_mobile_url_en && (
                    <div>
                      <p>Mobile Image (EN)</p>
                      <img
                        src={getImageUrl(detailData.image_mobile_url_en)}
                        style={styles.detailImage}
                      />
                    </div>
                  )}

                  {detailData.image_mobile_url_my && (
                    <div>
                      <p>Mobile Image (MY)</p>
                      <img
                        src={getImageUrl(detailData.image_mobile_url_my)}
                        style={styles.detailImage}
                      />
                    </div>
                  )}

                  {detailData.image_mobile_url_ch && (
                    <div>
                      <p>Mobile Image (CH)</p>
                      <img
                        src={getImageUrl(detailData.image_mobile_url_ch)}
                        style={styles.detailImage}
                      />
                    </div>
                  )}

                </div>

                <hr />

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
              <p>Loading...</p>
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
                        onClick={() => handleSort("page_name")}
                      >
                        <span style={styles.headerContent}>
                          Page   {getSortIcon("page_name")}
                        </span>
                      </th>
                      <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("template_no")}>
                        <span style={styles.headerContent}>Template No.{getSortIcon("template_no")}</span>
                      </th>
                      <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("is_show_on_home")}>
                        <span style={styles.headerContent}>Show On Home {getSortIcon("is_show_on_home")}</span>
                      </th>
                      <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("status")}>
                        <span style={styles.headerContent}>Status {getSortIcon("status")}</span>
                      </th>
                      <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("sort_order")}>
                        <span style={styles.headerContent}>Sort Order {getSortIcon("sort_order")}</span>
                      </th>
                      <th style={styles.tableHeader}>Action</th>
                    </tr>
                  </thead>

                  <tbody>
                    {paginatedData.map((item: BannerType, index: number) => (
                      <tr key={item.id} style={styles.tableRow}>
                        <td style={styles.tableCell}>{from + index}</td>
                        <td style={styles.tableCell} dangerouslySetInnerHTML={{ __html: item.title_en }} />
                        <td style={styles.tableCell} dangerouslySetInnerHTML={{ __html: pages.find((p: any) => String(p.id) === String(item.page_id))?.title_en || "-" }} />
                        <td style={styles.tableCell}>{item.template_no}</td>
                        <td style={styles.tableCell}>{item.is_show_on_home}</td>
                        <td style={styles.tableCell}>{item.status}</td>
                        <td style={styles.tableCell}>{item.sort_order}</td>
                        
                        {/* Action Column */}
                        <td style={styles.tableCell}>
                          <div style={styles.actionContainer}>
                            {item.status === 'preview' && (
                              <button
                                style={styles.previewBtn}
                                onClick={() => handlePreviewRedirect(item.menu_item_id ?? null)}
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
                              <button style={styles.editBtn} onClick={() => handleEdit(item)}>Edit</button>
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
                    {totalPages > 1 && (
                      <div style={styles.pagination}>
                        <button
                          style={styles.pageButton}
                          disabled={currentPage <= 1}
                          onClick={() => setCurrentPage((prev) => Math.max(prev - 1, 1))}
                        >
                          Pre
                        </button>

                        <span style={styles.pageInfo}>
                          Page {currentPage} of {totalPages}
                        </span>

                        <button
                          style={styles.pageButton}
                          disabled={currentPage >= totalPages}
                          onClick={() => setCurrentPage((prev) => Math.min(prev + 1, totalPages))}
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

  tableCell: { 
    padding: "6px 8px", // Reduced vertical/horizontal padding to save space
    textAlign: "left", 
    fontSize: "12px",
    verticalAlign: "middle", 
  },

  actionContainer: {
    display: "flex",
    alignItems: "center",
    gap: "4px",           // Small gap between buttons
    flexWrap: "nowrap",   // Forces everything to stay in a single line
  },

  detailBtn: {
    background: "#2563eb",
    color: "#fff",
    border: "none",
    padding: "4px 8px",   // Reduced padding
    cursor: "pointer",
    borderRadius: "4px",
    fontSize: "11px",     // Slightly smaller text to fit tight spaces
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

}
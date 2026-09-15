import { useMemo, useState,useRef } from "react";
import LeftMenu from "../components/LeftMenu";
import type { DocumentType } from "../interfaces/DocumentType";
import Swal from "sweetalert2";
import CKEditorComponent from "../components/CKEditorComponent";
import { useGetRBACMenuQuery } from "../hooks/useRbacMenu";
import { useGetAllDepartmentsQuery } from "../hooks/useDepartments";
import { useGetAllCategoriesQuery } from "../hooks/useCategory";
import { useGetAllMenusQuery } from "../hooks/useMenu";
import { useGetAllMenuItemsQuery } from "../hooks/useMenuItem";
import ImageInput from "../components/ImageInput";
import { FaSort, FaSortUp, FaSortDown } from "react-icons/fa";
import { usePagination } from "../hooks/usePagination";
import Select, { components } from "react-select";
import {
  useGetDocumentsQuery,
  useCreateDocumentMutation,
  useUpdateDocumentMutation,
  useDeleteDocumentMutation,
  useGetDocumentStatus,
  useRemoveFileMutation
} from "../hooks/useDocument";

type SortField = "title_en" | "status"| "posted_year";
type SortDirection = "asc" | "desc" | null;

interface SortState {
  field: SortField | null;
  direction: SortDirection;
}

export default function Document() {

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

    return allItems.find((i: any) => i.path === '/document')?.permissions
      || { create: false, read: false, update: false, delete: false };
  }, [rbacData, rbacLoading]);

  const [form, setForm] = useState({
    department_id: "",
    category_id: "",
    menu_id: "",
    menu_item_id: "",
    title_en: "",
    title_my: "",
    title_ch: "",
    content_en: "",
    content_my: "",
    content_ch: "",
    file_path: null as File | null,
    featured_mobile_image: null as File | null,
    featured_desktop_image: null as File | null,
    status: "",
    posted_year: "",
  });

  const [editId, setEditId] = useState<number | null>(null);
  const [searchQuery, setSearchQuery] = useState("");
  const [sort, setSort] = useState<SortState>({ field: null, direction: null });
  const [currentPage, setCurrentPage] = useState(1);

  const { data, isLoading } = useGetDocumentsQuery(currentPage);


  const { data: departments = [] } = useGetAllDepartmentsQuery();
  const { data: categoriesResponse } = useGetAllCategoriesQuery();
  const categories = Array.isArray(categoriesResponse?.data) ? categoriesResponse.data : [];
  const { data: menus = [] } = useGetAllMenusQuery();
  const { data: menuItems = [] } = useGetAllMenuItemsQuery();
  const { data: documentStatus = [] } = useGetDocumentStatus();
  const { mutateAsync: createdocument } = useCreateDocumentMutation();
  const { mutateAsync: updatedocument } = useUpdateDocumentMutation();
  const { mutateAsync: deletedocument } = useDeleteDocumentMutation();
  const removeFileMutation = useRemoveFileMutation();

  const documentes = Array.isArray(data) ? data : data?.data || [];
  const PAGE_SIZE = 10;

  const processedDocumentes = useMemo(() => {
    let list = [...documentes];

    const q = searchQuery.trim().toLowerCase();

    if (q) {
      list = list.filter(
        (p) =>
          (p.title_en ?? "").toLowerCase().includes(q) ||
          (p.posted_year ?? "").toLowerCase().includes(q)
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

          case "posted_year":
            aVal = a.posted_year ?? "";
            bVal = b.posted_year ?? "";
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
  }, [documentes, searchQuery, sort]);

  const { paginatedItems: paginatedData, totalPages, from } = usePagination(
      processedDocumentes,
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

  const totalItems = data?.total || 0;

  const [desktopPreview, setDesktopPreview] = useState("");
  const [mobilePreview, setMobilePreview] = useState("");
  const [resetKey, setResetKey] = useState(0);

  const getDepartmentName = (id: any) => {
    return departments.find((d: any) => String(d.id) === String(id))?.name_en || "-";
  };

  const getCategoryName = (id: any) => {
    return categories.find((c: any) => String(c.id) === String(id))?.name_en || "-";
  };

  const getMenuName = (id: any) => {
    return menus.find((m: any) => String(m.id) === String(id))?.name_en || "-";
  };

  const getMenuItemName = (id: any) => {
    return menuItems.find((m: any) => String(m.id) === String(id))?.title_en || "-";
  };

  const [errors, setErrors] = useState<Record<string, string>>({
    department_id: "",
    category_id: "",
    menu_id: "",
    menu_item_id: "",
    title_en: "",
    title_my: "",
    title_ch: "",
    content_en: "",
    content_my: "",
    content_ch: "",
    file_path: "",
    featured_mobile_image: "",
    featured_desktop_image: "",
    status: "",
    posted_year: "",
  });

  //RESET 
  const resetForm = () => {
    setEditId(null);
    setMobilePreview("");
    setDesktopPreview("");
    setFilePreview({ file_path: "" });

    setForm({
      department_id: "",
      category_id: "",
      menu_id: "",
      menu_item_id: "",
      title_en: "",
      title_my: "",
      title_ch: "",
      content_en: "",
      content_my: "",
      content_ch: "",
      file_path: null,
      featured_mobile_image: null,
      featured_desktop_image: null,
      status: "",
      posted_year: "",
    });

    clearErrors();
    setResetKey(prev => prev + 1);
  };

  const clearErrors = () => {
    setErrors({
      department_id: "",
      category_id: "",
      menu_id: "",
      menu_item_id: "",
      title_en: "",
      title_my: "",
      title_ch: "",
      content_en: "",
      content_my: "",
      content_ch: "",
      file_path: "",
      featured_mobile_image: "",
      featured_desktop_image: "",
      status: "",
      posted_year: "",
    });
  };

  const handleServerError = (err: any) => {
    const rawErrors =
      err?.message ||
      err?.response?.data?.message ||
      err?.data?.message ||
      err?.response?.data?.errors ||
      err?.data?.errors ||
      err?.errors;

    if (rawErrors && typeof rawErrors === "object" && !Array.isArray(rawErrors)) {
      const formattedErrors: Record<string, string> = {};

      Object.keys(rawErrors).forEach((key) => {
        const errorVal = rawErrors[key];
        if (Array.isArray(errorVal) && errorVal.length > 0) {
          formattedErrors[key] = errorVal[0];
        } else if (typeof errorVal === "string") {
          formattedErrors[key] = errorVal;
        }
      });

      setErrors((prev) => ({ ...prev, ...formattedErrors }));

      const alertMessage = Object.values(formattedErrors).join("<br />");
      Swal.fire({
        icon: "error",
        title: "Validation Error",
        html: alertMessage || "Validation error occurred.",
        confirmButtonColor: "#2563eb",
      });
    } else {
      const fallbackMessage =
        typeof rawErrors === "string"
          ? rawErrors
          : "Something went wrong with the server validation.";

      Swal.fire({
        icon: "error",
        title: "Validation Error",
        text: fallbackMessage,
        confirmButtonColor: "#2563eb",
      });
    }
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    clearErrors();

    const clientErrors: any = {};

    if (!form.title_en) clientErrors.title_en = "Document Title EN is Required";
    if (!form.department_id) clientErrors.department_id = "Department is Required";
    if (!form.category_id) clientErrors.category_id = "Category isRequired";
    if (!form.status) clientErrors.status = "Status is Required";

    if (Object.keys(clientErrors).length > 0) {
      setErrors(clientErrors);
      return;
    }

    const formData = new FormData();

    formData.append("department_id", form.department_id);
    formData.append("category_id", form.category_id);

    if (form.menu_id) formData.append("menu_id", form.menu_id);
    if (form.menu_item_id) formData.append("menu_item_id", form.menu_item_id);

    formData.append("title_en", form.title_en);
    if (form.title_my) formData.append("title_my", form.title_my);
    if (form.title_ch) formData.append("title_ch", form.title_ch);

    if (form.content_en) formData.append("content_en", form.content_en);
    if (form.content_my) formData.append("content_my", form.content_my);
    if (form.content_ch) formData.append("content_ch", form.content_ch);

    formData.append("status", form.status);

    if (form.posted_year) {
      formData.append("posted_year", form.posted_year);
    }

    if (form.file_path instanceof File) {
      formData.append("file_path", form.file_path);
    }

    if (form.featured_desktop_image instanceof File) {
      formData.append("featured_desktop_image", form.featured_desktop_image);
    }

    if (form.featured_mobile_image instanceof File) {
      formData.append("featured_mobile_image", form.featured_mobile_image);
    }

    try {
      if (editId) {
        formData.append("_method", "PUT");
        await updatedocument({ id: editId, formData });
      } else {
        await createdocument(formData);
      }
      resetForm();
    } catch (err) {
      handleServerError(err);
    }
  };
  const getImageUrl = (path: any) => {
    if (!path || typeof path !== "string") return "";
    if (path.startsWith("http")) return path;
    return `${import.meta.env.VITE_API_URL}/storage/${path}`;
  };

   const pageContainerRef = useRef<HTMLDivElement>(null);
  const handleEdit = (item: DocumentType) => {
    setEditId(item.id);

    setForm({
      department_id: String(item.department_id ?? ""),
      category_id: String(item.category_id ?? ""),
      menu_id: String(item.menu_id ?? ""),
      menu_item_id: String(item.menu_item_id ?? ""),
      title_en: item.title_en ?? "",
      title_my: item.title_my ?? "",
      title_ch: item.title_ch ?? "",
      content_en: item.content_en ?? "",
      content_my: item.content_my ?? "",
      content_ch: item.content_ch ?? "",
      file_path: null,
      featured_mobile_image: null,
      featured_desktop_image: null,
      status: item.status ?? "",
      posted_year: String(item.posted_year ?? ""),
    });

    setFilePreview({
      file_path: item.file_path || "",
    });
    setDesktopPreview(getImageUrl(item.featured_desktop_image));
    setMobilePreview(getImageUrl(item.featured_mobile_image));

       if (pageContainerRef.current) {
    pageContainerRef.current.scrollTo({ top: 0, behavior: "smooth" });
  }
  };

  const handleDeleteClick = (item: DocumentType) => {
    Swal.fire({
      title: "Are you sure?",
      text: `Do you really want to delete "${item.title_en || "this document"}"?`,
      icon: "warning",
      showCancelButton: true,
      confirmButtonColor: "#ef4444",
      confirmButtonText: "Yes, delete it!",
      cancelButtonText: "Cancel"
    }).then((result) => {
      if (result.isConfirmed) {
        deletedocument(item.id);
      }
    });
  };

  const [filePreview, setFilePreview] = useState({
    file_path: "",
  });

  const getFileUrl = (path?: string | null) => {
    if (!path) return "";

    if (path.startsWith("http")) {
      return path;
    }

    return `${import.meta.env.VITE_API_URL}/storage/${path}`;
  };

  const handleDetails = (item: DocumentType) => {
    // Helper to safely build image tags
    const getImageHtml = (path: string | null | undefined, label: string) => {
      if (!path || typeof path !== 'string') return `<p><b>${label}:</b> -</p>`;
      return `
      <div style="margin-bottom: 10px;">
        <p><b>${label}:</b></p>
        <img src="${getImageUrl(path)}" style="max-width: 100%; height: auto; border-radius: 4px; border: 1px solid #ddd;" />
      </div>`;
    };

    Swal.fire({
      title: "Document Details",
      width: 800, // Increased width for better layout
      confirmButtonColor: "#2563eb",
      html: `
      <div style="text-align: left; font-size: 14px; line-height: 1.5; display: grid; grid-template-columns: 1fr 1fr; gap: 20px;">
        
        <div style="display: flex; flex-direction: column; gap: 8px;">
          <p><b>Dept:</b> ${getDepartmentName(item.department_id)}</p>
          <p><b>Cat:</b> ${getCategoryName(item.category_id)}</p>
          <p><b>Menu:</b> ${getMenuName(item.menu_id) ?? "-"}</p>
          <p><b>Menu Item:</b> ${getMenuItemName(item.menu_item_id) ?? "-"}</p>
          <hr style="width: 100%; border: 0; border-top: 1px solid #eee;" />
          <p><b>Title (EN):</b> ${item.title_en || "-"}</p>
          <p><b>Status:</b> ${item.status || "-"}</p>
          <p><b>Year:</b> ${item.posted_year || "-"}</p>
          <p><b>File:</b> ${item.file_path ? `<a href="${getFileUrl(item.file_path)}" target="_blank" style="color: #2563eb;">View Document</a>` : "-"}</p>
        </div>

        <div style="display: flex; flex-direction: column; gap: 15px; width: 50%; height: 50%;">
          ${getImageHtml(item.featured_desktop_image as string, "Desktop Image")}
          ${getImageHtml(item.featured_mobile_image as string, "Mobile Image")}
        </div>

        <div style="grid-column: span 2; border-top: 1px solid #eee; padding-top: 10px;">
          <p><b>Content (EN):</b></p>
          <div style="background: #f9f9f9; padding: 10px; border-radius: 4px;">${item.content_en || "No content"}</div>
        </div>

      </div>
    `,
    });
  };
  const handleRemoveImages = (
    field: keyof typeof form,
    column: string
  ) => {
    if (!editId) {
      setForm((prev) => ({ ...prev, [field]: null }));

      // Clear only the specific preview associated with this field
      if (field === "file_path") setFilePreview({ file_path: "" });
      if (field === "featured_desktop_image") setDesktopPreview("");
      if (field === "featured_mobile_image") setMobilePreview("");

      return;
    }

    Swal.fire({
      title: "Remove Image?",
      text: "This image will be removed permanently.",
      icon: "warning",
      showCancelButton: true,
      confirmButtonColor: "#ef4444",
      cancelButtonText: "Cancel",
      confirmButtonText: "Yes, remove it",
    }).then((result) => {
      if (!result.isConfirmed) return;

      removeFileMutation.mutate(
        { id: editId, module: "document", column },
        {
          onSuccess: () => {
            // Update Form
            setForm((prev) => ({ ...prev, [field]: null }));

            // Update ONLY the specific preview
            if (field === "file_path") setFilePreview({ file_path: "" });
            if (field === "featured_desktop_image") setDesktopPreview("");
            if (field === "featured_mobile_image") setMobilePreview("");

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

  return (
    <div style={styles.wrapper}>
      <LeftMenu />

      <div ref={pageContainerRef} style={styles.page}>
        <h1 style={styles.title}>
          {editId ? "Update Document Management" : "Document Management"}
        </h1>
        {(permissions.create || editId) && (
          <div style={styles.card}>
            <form onSubmit={handleSubmit} style={styles.form}>

              <div style={styles.row}>
                <div style={styles.formGroup}>
                    <label style={styles.label}>Department <span style={{ color: "red" }}>*</span></label>
                    <Select
                      options={departments.map((d: any) => ({ value: d.id, label: d.name_en }))}
                      value={
                        departments.find((d: any) => String(d.id) === String(form.department_id))
                          ? {
                              value: form.department_id,
                              label: departments.find((d: any) => String(d.id) === String(form.department_id))?.name_en,
                            }
                          : null
                      }
                      onChange={(selected: any) =>
                        setForm({ ...form, department_id: selected ? String(selected.value) : "" })
                      }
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
                    {errors.department_id && <span style={styles.error}>{errors.department_id}</span>}
                  </div>

                <div style={styles.formGroup}>
                  <label style={styles.label}>Category <span style={{ color: "red" }}>*</span></label>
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
                  {errors.category_id && <span style={styles.error}>{errors.category_id}</span>}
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
                  {errors.menu_id && <span style={styles.error}>{errors.menu_id}</span>}
                </div>

                <div style={styles.formGroup}>
                  <label style={styles.label}>Menu Item</label>
                  <select
                    value={form.menu_item_id}
                    onChange={(e) => setForm({ ...form, menu_item_id: e.target.value })}
                    style={{ ...styles.input, borderColor: errors.menu_item_id ? "red" : "#ccc" }}
                  >
                    <option value="">Select Menu Item</option>
                    {menuItems
                      .filter((d: any) => String(d.menu_id) === String(form.menu_id))
                      .map((d: any) => (
                        <option key={d.id} value={d.id}>{d.title_en}</option>
                      ))}
                  </select>
                  {errors.menu_item_id && <span style={styles.error}>{errors.menu_item_id}</span>}
                </div>
              </div>

              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>Document Title (EN) <span style={{ color: "red" }}>*</span></label>
                  <input
                    value={form.title_en}
                    onChange={(e) => setForm({ ...form, title_en: e.target.value })}
                    style={styles.input}
                  />
                  {errors.title_en && <span style={styles.error}>{errors.title_en}</span>}
                </div>

                <div style={styles.formGroup}>
                  <label style={styles.label}>Document Title (MY)</label>
                  <input
                    value={form.title_my}
                    onChange={(e) => setForm({ ...form, title_my: e.target.value })}
                    style={styles.input}
                  />
                  {errors.title_my && <span style={styles.error}>{errors.title_my}</span>}
                </div>
              </div>

              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>Document Title (CH)</label>
                  <input
                    value={form.title_ch}
                    onChange={(e) => setForm({ ...form, title_ch: e.target.value })}
                    style={styles.input}
                  />
                  {errors.title_ch && <span style={styles.error}>{errors.title_ch}</span>}
                </div>

                <div style={styles.formGroup}>
                  <label style={styles.label}>Content (EN) </label>
                  <CKEditorComponent
                    key={`req-en-${editId}`}
                    value={form.content_en}
                    onChange={(v) => setForm((prev) => ({ ...prev, content_en: v }))}
                  />
                </div>
              </div>

              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>Content (MY) </label>
                  <CKEditorComponent
                    key={`req-en-${editId}`}
                    value={form.content_my}
                    onChange={(v) => setForm((prev) => ({ ...prev, content_my: v }))}
                  />
                </div>

                <div style={styles.formGroup}>
                  <label style={styles.label}>Contend (CH)</label>
                  <CKEditorComponent
                    key={`req-my-${editId}`}
                    value={form.content_ch}
                    onChange={(v) => setForm((prev) => ({ ...prev, content_ch: v }))}
                  />
                </div>
              </div>


              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <ImageInput
                    key={`file-${resetKey}`}
                    label="File Path (pdf file only)"
                    file={form.file_path}
                    preview={filePreview.file_path}
                    accept="application/pdf"
                    onChange={(file) =>
                      setForm((prev) => ({
                        ...prev,
                        file_path: file,
                      }))
                    }
                    onRemove={() => handleRemoveImages("file_path", "file_path")}
                  />
                </div>


              </div>

              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>
                    Desktop Image
                  </label>
                  <ImageInput
                    key={`desktop-${resetKey}`}
                    label="(jpg,jpeg,png,svg)[Max:5MB]"
                    file={form.featured_desktop_image}
                    preview={desktopPreview}
                    onChange={(file) => {
                      setForm({
                        ...form,
                        featured_desktop_image: file,
                      });

                      setDesktopPreview(
                        file ? URL.createObjectURL(file) : ""
                      );
                    }}
                    onRemove={() =>
                      handleRemoveImages(
                        "featured_desktop_image",
                        "featured_desktop_image"
                      )
                    }
                  />
                  {errors.featured_desktop_image && <span style={styles.error}>{errors.featured_desktop_image}</span>}
                </div>
                <div style={styles.formGroup}>
                  <label style={styles.label}>
                    Mobile Image
                  </label>
                  <ImageInput
                    key={`mobile-${resetKey}`}
                    label="(jpg,jpeg,png,svg)[Max:5MB]"
                    file={form.featured_mobile_image}
                    preview={mobilePreview}
                    onChange={(file) => {
                      setForm({
                        ...form,
                        featured_mobile_image: file,
                      });

                      setMobilePreview(
                        file ? URL.createObjectURL(file) : ""
                      );
                    }}
                    onRemove={() =>
                      handleRemoveImages(
                        "featured_mobile_image",
                        "featured_mobile_image"
                      )
                    }
                  />
                  {errors.featured_mobile_image && <span style={styles.error}>{errors.featured_mobile_image}</span>}
                </div>
              </div>

              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>Status <span style={{ color: "red" }}>*</span></label>
                  <select
                    value={form.status}
                    onChange={(e) => setForm({ ...form, status: e.target.value })}
                    style={{ ...styles.input, borderColor: errors.status ? "red" : "#ccc" }}
                  >
                    <option value="">Select Status</option>
                    {documentStatus.map((d: string, j: number) => (
                      <option key={j} value={d}>
                        {d.replace('_', ' ')}
                      </option>
                    ))}
                  </select>
                  {errors.status && <span style={styles.error}>{errors.status}</span>}
                </div>
                <div style={styles.formGroup}>
                  <label style={styles.label}>Posted Year</label>
                  <input
                    value={form.posted_year}
                    onChange={(e) => setForm({ ...form, posted_year: e.target.value })}
                    style={styles.input}
                  />
                  {errors.posted_year && <span style={styles.error}>{errors.posted_year}</span>}
                </div>
              </div>

              <div style={{ display: "flex", gap: "12px", marginTop: "10px" }}>
                <button type="submit" style={styles.button}>
                  {editId ? "Update Document" : "Create Document"}
                </button>
                <button type="button" onClick={resetForm} style={{ ...styles.button, background: "#6b7280" }}>
                  Cancel
                </button>
              </div>
            </form>
          </div>
        )}

        {/* TABLE VIEW */}
        {permissions.read && (
          <>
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
                <table style={styles.table}>
                  <thead>
                    <tr>
                      <th style={styles.tableHeader}>No.</th>
                      <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("title_en")}>
                        <span style={styles.headerContent}>Title{getSortIcon("title_en")}</span>
                      </th>
                      <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("posted_year")}>
                        <span style={styles.headerContent}>Posted Year {getSortIcon("posted_year")}</span>
                      </th>
                      <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("status")}>
                        <span style={styles.headerContent}>Status {getSortIcon("status")}</span>
                      </th>
                      <th style={styles.tableHeader}>Action</th>
                    </tr>
                  </thead>
                  <tbody>
                    {paginatedData.map((item: DocumentType, index: number) => (
                      <tr key={item.id}>
                        <td style={styles.tableCell}>{from + index}</td>
                        <td style={styles.tableCell}>{item.title_en || "-"}</td>
                        <td style={styles.tableCell}>{item.posted_year || "-"}</td>
                        <td style={styles.tableCell}>{item.status}</td>
                        <td style={styles.tableCell}>
                          <button style={styles.detailBtn} onClick={() => handleDetails(item)}>Details</button>
                          {permissions.update && (
                            <button style={styles.editBtn} onClick={() => handleEdit(item)}>Edit</button>
                          )}
                          {permissions.delete && (
                            <button style={styles.deleteBtn} onClick={() => handleDeleteClick(item)}>Delete</button>
                          )}
                        </td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              )}
            </div>

            {/* PAGINATION SECTION */}
            {totalItems > 10 && (
              <div style={styles.pagination}>
                <button
                  disabled={currentPage === 1}
                  onClick={() => setCurrentPage((prev) => Math.max(prev - 1, 1))}
                  style={{ ...styles.pageButton, opacity: currentPage === 1 ? 0.5 : 1 }}
                >
                  Prev
                </button>
                <span style={styles.pageInfo}>
                  Page {currentPage} of {totalPages} (Total: {totalItems})
                </span>
                <button
                  disabled={currentPage === totalPages}
                  onClick={() => setCurrentPage((prev) => Math.min(prev + 1, totalPages))}
                  style={{ ...styles.pageButton, opacity: currentPage === totalPages ? 0.5 : 1 }}
                >
                  Next
                </button>
              </div>
            )}
          </>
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
    cursor: "pointer",
    borderRadius: "4px",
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
  pageInfo: { fontWeight: "600", color: "#475569", fontSize: "12px" },


  contentTextarea: {
    width: "90%",
    padding: "10px",
    border: "1px solid #ccc",
    borderRadius: "6px",
    minHeight: "60px",
  },

  detailBtn: {
    background: "#2563eb",
    color: "#fff",
    border: "none",
    padding: "4px 8px",
    marginRight: "5px",
    cursor: "pointer",
    borderRadius: "4px",
  },
  previewBtn: {
    background: "#51555c",
    color: "#fff",
    border: "none",
   padding: "4px 8px",
    marginRight: "5px",
    cursor: "pointer",
    borderRadius: "4px",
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
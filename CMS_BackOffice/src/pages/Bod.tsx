import { useMemo, useState,useRef } from "react";
import Select, { components } from "react-select";
import LeftMenu from "../components/LeftMenu";
import type { BodType } from "../interfaces/BodType";
import Swal from "sweetalert2";
import ImageInput from "../components/ImageInput";
import { useGetAllCategoriesQuery } from "../hooks/useCategory";
import { useGetAllMenusQuery } from "../hooks/useMenu";
import { useGetAllMenuItemsQuery } from "../hooks/useMenuItem";
import { useGetRBACMenuQuery } from "../hooks/useRbacMenu";
import { FaSort, FaSortUp, FaSortDown } from "react-icons/fa";
import { usePagination } from "../hooks/usePagination";
import {
    useGetBodsQuery,
    useCreateBodMutation,
    useUpdateBodMutation,
    useDeleteBodMutation,
    useRemoveFileMutation
} from "../hooks/useBod";

type SortField = "member_name" | "position" | "category_name" | "menu_name" | "menu_item_name";
type SortDirection = "asc" | "desc" | null;

interface SortState {
    field: SortField | null;
    direction: SortDirection;
}

export default function Bod() {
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
      },
    }));

    return (
      allItems.find((i: any) => i.path === "/bod")?.permissions || {
        create: false,
        read: false,
        update: false,
        delete: false,
      }
    );
  }, [rbacData, rbacLoading]);

  const [form, setForm] = useState({
    category_id: "",
    menu_id: "",
    menu_item_id: "",
    member_name: {
      en: "",
      my: "",
      ch: "",
    },
    position: {
      en: "",
      my: "",
      ch: "",
    },
    profile_details: {
      en: "",
      my: "",
      ch: "",
    },
    member_messages: {
      en: "",
      my: "",
      ch: "",
    },
    Joined_at: "",
    profile_url: null as File | null,
  });

  const [editId, setEditId] = useState<number | null>(null);
  const [searchQuery, setSearchQuery] = useState("");
  const [sort, setSort] = useState<SortState>({ field: null, direction: null });
  const [currentPage, setCurrentPage] = useState(1);
  const PAGE_SIZE = 10;

  const { data, isLoading } = useGetBodsQuery();

  const { mutateAsync: createBod } = useCreateBodMutation();
  const { mutateAsync: updateBod } = useUpdateBodMutation();
  const { mutateAsync: deleteBod } = useDeleteBodMutation();
  const removeFileMutation = useRemoveFileMutation();

  const bods = Array.isArray(data) ? data : data?.data || [];
 const { data: categoriesData } = useGetAllCategoriesQuery();
    const categories = Array.isArray(categoriesData?.data) ? categoriesData.data : [];
    const { data: menus = [] } = useGetAllMenusQuery();
    const { data: menuItems = [] } = useGetAllMenuItemsQuery();

    type SortField = "member_name" | "position" | "category_name" | "menu_name" | "menu_item_name";
  const processedBods = useMemo(() => {
    let list = [...bods];

    const q = searchQuery.trim().toLowerCase();
    if (q) {
      list = list.filter((item: any) => {
        const memberName = `${item.member_name?.en ?? ""} ${item.member_name?.my ?? ""} ${item.member_name?.ch ?? ""}`.toLowerCase();
        const position = `${item.position?.en ?? ""} ${item.position?.my ?? ""} ${item.position?.ch ?? ""}`.toLowerCase();
        return memberName.includes(q) || position.includes(q);
      });
    }

    if (sort.field && sort.direction) {
      list.sort((a: any, b: any) => {
        let aVal = "";
        let bVal = "";

        switch (sort.field) {
          case "member_name":
            aVal = a.member_name?.en ?? "";
            bVal = b.member_name?.en ?? "";
            break;
          case "position":
            aVal = a.position?.en ?? "";
            bVal = b.position?.en ?? "";
            break;
          case "category_name":
            aVal = categories.find((c: any) => String(c.id) === String(a.category_id))?.name_en || "-";
            bVal = categories.find((c: any) => String(c.id) === String(b.category_id))?.name_en || "-";
            break;
          case "menu_name":
            aVal = menus.find((m: any) => String(m.id) === String(a.menu_id))?.name_en || "-";
            bVal = menus.find((m: any) => String(m.id) === String(b.menu_id))?.name_en || "-";
            break;
          case "menu_item_name":
            aVal = menuItems.find((mi: any) => String(mi.id) === String(a.menu_item_id))?.title_en || "-";
            bVal = menuItems.find((mi: any) => String(mi.id) === String(b.menu_item_id))?.title_en || "-";
            break;
        }

        return sort.direction === "asc"
          ? aVal.localeCompare(bVal)
          : bVal.localeCompare(aVal);
      });
    }

    return list;
  }, [bods, searchQuery, sort, categories, menus, menuItems]);

  const { paginatedItems: paginatedData, totalPages, from } = usePagination(
    processedBods,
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
   

    const [imagePreview, setImagePreview] = useState<string | null>(null);

    const [errors, setErrors] = useState({
        category_id: "",
        menu_id: "",
        menu_item_id: "",
        member_name: {
            en: "",
            my: "",
            ch: "",
        },
        position: {
            en: "",
            my: "",
            ch: "",
        },
        profile_details: {
            en: "",
            my: "",
            ch: "",
        },
        member_messages: {
            en: "",
            my: "",
            ch: "",
        },
        Joined_at: "",
        profile_url: "",
    });

    const resetForm = () => {
        setEditId(null);
        setForm({
            category_id: "",
            menu_id: "",
            menu_item_id: "",
            member_name: {
                en: "",
                my: "",
                ch: "",
            },
            position: {
                en: "",
                my: "",
                ch: "",
            },
            profile_details: {
                en: "",
                my: "",
                ch: "",
            },
            member_messages: {
                en: "",
                my: "",
                ch: "",
            },
            Joined_at: "",
            profile_url: null,
        });
        setImagePreview(null);
        clearErrors();
    };

    const clearErrors = () => {
        setErrors({
            category_id: "",
            menu_id: "",
            menu_item_id: "",
            member_name: {
                en: "",
                my: "",
                ch: "",
            },
            position: {
                en: "",
                my: "",
                ch: "",
            },
            profile_details: {
                en: "",
                my: "",
                ch: "",
            },
            member_messages: {
                en: "",
                my: "",
                ch: "",
            },
            Joined_at: "",
            profile_url: "",
        });
    };

    const handleServerError = (err: any) => {
        const errorData = err?.response?.data || err;

        if (errorData?.message && typeof errorData.message === "object") {
            setErrors((prev) => {
                const newErrors = structuredClone(prev);

                Object.entries(errorData.message).forEach(([key, value]) => {
                    const message = Array.isArray(value) ? value[0] : String(value);

                    if (key.includes(".")) {
                        const [parent, child] = key.split(".");
                        (newErrors as any)[parent][child] = message;
                    } else {
                        if (
                            typeof (newErrors as any)[key] === "object" &&
                            (newErrors as any)[key] !== null
                        ) {
                            (newErrors as any)[key].en = message;
                        } else {
                            (newErrors as any)[key] = message;
                        }
                    }
                });

                return newErrors;
            });

            return;
        }

        Swal.fire(
            "Error",
            errorData?.message || "Something went wrong",
            "error"
        );
    };
    const handleSubmit = async (e: React.FormEvent) => {
        e.preventDefault();
        clearErrors();

        const clientErrors = {
            category_id: "",
            menu_id: "",
            menu_item_id: "",
            member_name: { en: "", my: "", ch: "" },
            position: { en: "", my: "", ch: "" },
            profile_details: { en: "", my: "", ch: "" },
            member_messages: { en: "", my: "", ch: "" },
            Joined_at: "",
            profile_url: ""
        };

        let hasErrors = false;

        // 2. Perform validation
        if (!form.member_name.en) {
            clientErrors.member_name.en = "Member Name EN is Required";
            hasErrors = true;
        }
        if (!form.position.en) {
            clientErrors.position.en = "Position EN is Required";
            hasErrors = true;
        }

        // 3. If errors exist, update state and stop execution
        if (hasErrors) {
            setErrors(clientErrors);
            return;
        }

        const formData = new FormData();
        formData.append("member_name[en]", form.member_name.en || "");
        formData.append("member_name[my]", form.member_name.my || "");
        formData.append("member_name[ch]", form.member_name.ch || "");

        formData.append("position[en]", form.position.en || "");
        formData.append("position[my]", form.position.my || "");
        formData.append("position[ch]", form.position.ch || "");

        formData.append("profile_details[en]", form.profile_details.en || "");
        formData.append("profile_details[my]", form.profile_details.my || "");
        formData.append("profile_details[ch]", form.profile_details.ch || "");

        formData.append("member_messages[en]", form.member_messages.en || "");
        formData.append("member_messages[my]", form.member_messages.my || "");
        formData.append("member_messages[ch]", form.member_messages.ch || "");

        if (form.category_id) {
            formData.append("category_id", String(form.category_id));
        } else {
            formData.append("category_id", "");
        }

        if (form.menu_id) {
            formData.append("menu_id", String(form.menu_id));
        } else {
            formData.append("menu_id", "");
        }

        if (form.menu_item_id) {
            formData.append("menu_item_id", String(form.menu_item_id));
        } else {
            formData.append("menu_item_id", "");
        }
        if (form.Joined_at) {
            formData.append("joined_at", form.Joined_at);
        }

        if (form.profile_url instanceof File) {
            formData.append("profile_url", form.profile_url);
        }

        try {
            if (editId) {
                formData.append("_method", "PUT");
                await updateBod({ id: editId, formData });
            } else {
                await createBod(formData);
            }

            resetForm();
            Swal.fire("Success", "Bod saved successfully!", "success");
        } catch (err: any) {
            handleServerError(err);
        }
    };
     const pageContainerRef = useRef<HTMLDivElement>(null);
    const handleEdit = (item: any) => {
        setEditId(item.id);

        setForm({
            category_id: item.category ? String(item.category.id) : "",
            menu_id: item.menu ? String(item.menu.id) : "",
            menu_item_id: item.menu_item ? String(item.menu_item.id) : "",
            member_name: {
                en: item.member_name?.en ?? "",
                my: item.member_name?.my ?? "",
                ch: item.member_name?.ch ?? "",
            },
            position: {
                en: item.position?.en ?? "",
                my: item.position?.my ?? "",
                ch: item.position?.ch ?? "",
            },
            profile_details: {
                en: item.profile_details?.en ?? "",
                my: item.profile_details?.my ?? "",
                ch: item.profile_details?.ch ?? "",
            },
            member_messages: {
                en: item.member_messages?.en ?? "",
                my: item.member_messages?.my ?? "",
                ch: item.member_messages?.ch ?? "",
            },
            Joined_at: item.joined_at ?? "",
            profile_url: null,
        });

        setImagePreview(
            item.profile_url
                ? getImageUrl(item.profile_url)
                : null
        );
        if (pageContainerRef.current) {
            pageContainerRef.current.scrollTo({ top: 0, behavior: "smooth" });
        }
    };

    const getImageUrl = (path: any) => {
        if (!path || typeof path !== "string") return "";
        if (path.startsWith("http")) return path;
        return `${import.meta.env.VITE_API_URL}/storage/${path}`;
    };

    const handleDeleteClick = (item: BodType) => {
        Swal.fire({
            title: "Are you sure?",
            text: `Do you really want to delete this Bod?`,
            icon: "warning",
            showCancelButton: true,
            confirmButtonColor: "#ef4444",
            confirmButtonText: "Yes, delete it!",
            cancelButtonText: "Cancel"
        }).then((result) => {
            if (result.isConfirmed) {
                deleteBod(item.id);
            }
        });
    };

    const handleRemoveImage = (
        field: keyof typeof form,
        column: string
    ) => {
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
                    module: "bods",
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

    const stripHtml = (html: string) => {
        if (!html) return "";
        const doc = new DOMParser().parseFromString(html, 'text/html');
        return doc.body.textContent || "";
    };

    const handleDetails = (item: any) => {
        const formatRow = (label: string, value: string) =>
            `<tr><td style="padding: 5px; font-weight: bold; text-align: left; width: 25%; white-space: nowrap;">${label}:</td>
                <td style="padding: 5px; text-align: left;">${stripHtml(value) || "-"}</td></tr>`;

        Swal.fire({
            title: "Board of Director Details",
            width: "1200px",
            html: `
                    <table style="width: 100%; text-align: left; font-size: 14px;">
                        ${item.profile_url ? `<tr><td style="padding: 5px; font-weight: bold; text-align: left;">Profile Image:</td>
                        <td style="padding: 5px; text-align: left;"><img src="${getImageUrl(item.profile_url)}" alt="Profile Image" style="max-width: 100px; max-height: 100px; border-radius: 4px;" /></td></tr>` : ""}
                        ${formatRow("Category", item.category?.name_en || "-")}
                        ${formatRow("Menu", item.menu?.name_en || "-")}
                        ${formatRow("Menu Item", item.menu_item?.title_en || "-")}
                        ${formatRow("Name (EN)", item.member_name?.en)}
                        ${formatRow("Name (MY)", item.member_name?.my)}
                        ${formatRow("Name (CH)", item.member_name?.ch)}
                        ${formatRow("Position (EN)", item.position?.en)}
                        ${formatRow("Position (MY)", item.position?.my)}
                        ${formatRow("Position (CH)", item.position?.ch)}
                        ${formatRow("Details (EN)", item.profile_details?.en)}
                        ${formatRow("Details (MY)", item.profile_details?.my)}
                        ${formatRow("Details (CH)", item.profile_details?.ch)}
                        ${formatRow("Member Messages (EN)", item.member_messages?.en)}
                        ${formatRow("Member Messages (MY)", item.member_messages?.my)}
                        ${formatRow("Member Messages (CH)", item.member_messages?.ch)}
                        ${formatRow("Category", item.category?.name_en || "-")}
                        ${formatRow("Menu", item.menu?.name_en || "-")}
                        ${formatRow("Menu Item", item.menu_item?.title_en || "-")}
                        ${formatRow("Joined", item.joined_at)}
                    </table>
                `,
            confirmButtonText: "Close",
            confirmButtonColor: "#2563eb"
        });
    };
    return (
        <div style={styles.wrapper}>
            <LeftMenu />

            <div ref={pageContainerRef} style={styles.page}>
                <h1 style={styles.title}>
                    {editId ? "Update Board Of Director Management" : "Board Of Director Management"}
                </h1>

                {(permissions.create || editId) && (
                    <div style={styles.card}>
                        <form onSubmit={handleSubmit} style={styles.form}>

                            <div style={styles.row}>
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
                                <div style={styles.formGroup}>
                                    <label style={styles.label}>Joined At</label>
                                    <input
                                        value={form.Joined_at ? form.Joined_at.split(' ')[0] : ''}
                                        onChange={(e) => setForm({ ...form, Joined_at: e.target.value })}
                                        style={styles.input}
                                        placeholder="eg: 2016-07-21"
                                    />
                                    {errors.Joined_at && <span style={styles.error}>{errors.Joined_at}</span>}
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
                                    <label style={styles.label}>Menu Item</label>

                                    <select
                                        value={form.menu_item_id} onChange={(e) => setForm({ ...form, menu_item_id: e.target.value, })}
                                        style={styles.input}>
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
                                    <label style={styles.label}>Member Name (EN) <span style={{ color: "red" }}>*</span></label>
                                    <input value={form.member_name.en} onChange={(e) => setForm({ ...form, member_name: { ...form.member_name, en: e.target.value } })} style={styles.input} />
                                    {errors.member_name?.en && <span style={styles.error}>{errors.member_name.en}</span>}
                                </div>
                                <div style={styles.formGroup}>
                                    <label style={styles.label}>Member Name (MY)</label>
                                    <input value={form.member_name.my} onChange={(e) => setForm({ ...form, member_name: { ...form.member_name, my: e.target.value } })} style={styles.input} />
                                </div>
                            </div>

                            <div style={styles.row}>
                                <div style={styles.formGroup}>
                                    <label style={styles.label}>Member Name (CH)</label>
                                    <input value={form.member_name.ch} onChange={(e) => setForm({ ...form, member_name: { ...form.member_name, ch: e.target.value } })} style={styles.input} />
                                </div>
                                <div style={styles.formGroup}>
                                    <label style={styles.label}>Position (EN) <span style={{ color: "red" }}>*</span></label>
                                    <input value={form.position.en} onChange={(e) => setForm({ ...form, position: { ...form.position, en: e.target.value } })} style={styles.input} />
                                    {errors.position?.en && <span style={styles.error}>{errors.position.en}</span>}
                                </div>
                            </div>

                            <div style={styles.row}>
                                <div style={styles.formGroup}>
                                    <label style={styles.label}>Position (MY)</label>
                                    <input value={form.position.my} onChange={(e) => setForm({ ...form, position: { ...form.position, my: e.target.value } })} style={styles.input} />
                                </div>
                                <div style={styles.formGroup}>
                                    <label style={styles.label}>Position (CH)</label>
                                    <input value={form.position.ch} onChange={(e) => setForm({ ...form, position: { ...form.position, ch: e.target.value } })} style={styles.input} />
                                </div>
                            </div>

                            <div style={styles.row}>
                                <div style={styles.formGroup}>
                                    <label style={styles.label}>Profile Detail (EN)</label>
                                    <input value={form.profile_details.en} onChange={(e) => setForm({ ...form, profile_details: { ...form.profile_details, en: e.target.value } })} style={styles.input} />
                                </div>
                                <div style={styles.formGroup}>
                                    <label style={styles.label}>Profile Detail (MY)</label>
                                    <input value={form.profile_details.my} onChange={(e) => setForm({ ...form, profile_details: { ...form.profile_details, my: e.target.value } })} style={styles.input} />
                                </div>
                            </div>

                            <div style={styles.row}>
                                <div style={styles.formGroup}>
                                    <label style={styles.label}>Profile Detail (CH)</label>
                                    <input value={form.profile_details.ch} onChange={(e) => setForm({ ...form, profile_details: { ...form.profile_details, ch: e.target.value } })} style={styles.input} />
                                </div>
                                <div style={styles.formGroup}>
                                    <label style={styles.label}>Member Messages (EN)</label>
                                    <textarea
                                        value={form.member_messages.en} onChange={(e) =>  setForm({ ...form,  member_messages: {  ...form.member_messages,  en: e.target.value, },
                                            })
                                        }
                                        style={styles.textarea}  rows={5}
                                    />
                                </div>
                            </div>

                            <div style={styles.row}>
                                <div style={styles.formGroup}>
                                    <label style={styles.label}>Member Messages (MY)</label>
                                    <textarea
                                        value={form.member_messages.my}
                                        onChange={(e) =>
                                            setForm({
                                                ...form,
                                                member_messages: {
                                                    ...form.member_messages,
                                                    my: e.target.value,
                                                },
                                            })
                                        }
                                        style={styles.textarea}
                                        rows={5}
                                    />
                                </div>

                                <div style={styles.formGroup}>
                                    <label style={styles.label}>Member Messages (CH)</label>
                                    <textarea
                                        value={form.member_messages.ch}
                                        onChange={(e) =>
                                            setForm({
                                                ...form,
                                                member_messages: {
                                                    ...form.member_messages,
                                                    ch: e.target.value,
                                                },
                                            })
                                        }
                                        style={styles.textarea}
                                        rows={5}
                                    />
                                </div>
                                </div>

                            <div style={styles.formGroup}>
                                <label style={styles.label}>
                                    Profile Image
                                </label>
                                <ImageInput
                                    label="(jpg,jpeg,png,webp,svg)[Max:5MB]"
                                    file={
                                        form.profile_url instanceof File
                                            ? form.profile_url
                                            : null
                                    }
                                    preview={imagePreview || ""}
                                    onChange={(file) => {
                                        setForm({
                                            ...form,
                                            profile_url: file,
                                        });

                                        setImagePreview(
                                            file ? URL.createObjectURL(file) : null
                                        );
                                    }}
                                    onRemove={() =>
                                        handleRemoveImage(
                                            "profile_url",
                                            "profile_url"
                                        )
                                    }
                                />
                                {errors.profile_url && <span style={styles.error}>{errors.profile_url}</span>}
                            </div>

                            <div style={{ display: "flex", gap: "12px", marginTop: "10px" }}>
                                <button type="submit" style={styles.button}>{editId ? "Update" : "Create"}</button>
                                <button type="button" onClick={resetForm} style={{ ...styles.button, background: "#6b7280" }}>Cancel</button>
                            </div>
                        </form>
                    </div>
                )}

                {permissions.read && (
          <>
            <div style={styles.tableCard}>
              <div style={styles.tableToolbar}>
                <input
                  type="text"
                  placeholder="Search member name or position"
                  value={searchQuery}
                  onChange={(e) => {
                    setSearchQuery(e.target.value);
                    setCurrentPage(1);
                  }}
                  style={styles.searchInput}
                />
                {searchQuery && (
                  <button
                    style={styles.clearBtn}
                    onClick={() => {
                      setSearchQuery("");
                      setCurrentPage(1);
                    }}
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
                      <th
                        style={{ ...styles.tableHeader, ...styles.sortableHeader }}
                        onClick={() => handleSort("member_name")}
                      >
                        <span style={styles.headerContent}>
                          Member Name{getSortIcon("member_name")}
                        </span>
                      </th>
                      <th
                        style={{ ...styles.tableHeader, ...styles.sortableHeader }}
                        onClick={() => handleSort("position")}
                      >
                        <span style={styles.headerContent}>
                          Position{getSortIcon("position")}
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
                      <th style={styles.tableHeader}>Actions</th>
                    </tr>
                  </thead>
                  
                  <tbody>
                    {paginatedData.map((item: any, index: number) => (
                      <tr key={item.id}>
                        <td style={styles.tableCell}>{from + index}</td>
                        <td style={styles.tableCell}>{item.member_name?.en || "-"}</td>
                        <td style={styles.tableCell}>{item.position?.en || "-"}</td>
                        <td style={styles.tableCell} dangerouslySetInnerHTML={{ __html: item.category?.name_en || "-"}}/>
                        <td style={styles.tableCell}> {item.menu?.name_en || "-"} </td>
                        <td style={styles.tableCell}> {item.menu_item?.title_en || "-"} </td>
                        <td style={styles.tableCell}>
                        <button style={styles.detailBtn} onClick={() => handleDetails(item)}>Details</button>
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
                              onClick={() => handleDeleteClick(item)}
                            >
                              Delete
                            </button>
                          )}
                        </td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              )}
            </div>

            {totalPages > 1 && (
              <div style={styles.pagination}>
                <button
                  disabled={currentPage === 1}
                  onClick={() => setCurrentPage((prev) => Math.max(prev - 1, 1))}
                  style={{
                    ...styles.pageButton,
                    opacity: currentPage === 1 ? 0.5 : 1,
                  }}
                >
                  Prev
                </button>
                <span style={styles.pageInfo}>
                  Page {currentPage} of {totalPages}
                </span>
                <button
                  disabled={currentPage === totalPages}
                  onClick={() =>
                    setCurrentPage((prev) => Math.min(prev + 1, totalPages))
                  }
                  style={{
                    ...styles.pageButton,
                    opacity: currentPage === totalPages ? 0.5 : 1,
                  }}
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
    cursor: "pointer",
    padding: "4px 8px",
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
  pageInfo: { fontWeight: "600", color: "#475569", fontSize: "13px" },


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
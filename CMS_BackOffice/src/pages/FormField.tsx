// src/pages/FormField.tsx
import React, { useMemo, useState, useRef } from "react";
import Swal from "sweetalert2";
import LeftMenu from "../components/LeftMenu";
import type { FormField as FieldType } from "../interfaces/FormFieldType";
import { useGetAllFormSchemasQuery } from "../hooks/useFormSchema";
import type { FormSchemaType } from "../interfaces/FormSchemaType";
import { useGetFormFieldTypeQuery } from "../hooks/useLookup";
import { useGetRBACMenuQuery } from "../hooks/useRbacMenu";
import { FaSort, FaSortUp, FaSortDown } from "react-icons/fa";
import {
  useGetFormFieldsQuery,
  useCreateFormFieldMutation,
  useUpdateFormFieldMutation,
  useDeleteFormFieldMutation,
} from "../hooks/useFormField";
import { usePagination } from "../hooks/usePagination";
type SortField = "form_schema_name" | "field_key" | "field_type" | "field_section" | "name_en" | "is_required" | "sort_order";
type SortDirection = "asc" | "desc" | null;

interface SortState {
  field: SortField | null;
  direction: SortDirection;
}

interface FormState {


  form_schema_id: string;
  field_key: string;
  field_type: string;
  field_section: string;
  sort_order: string;
  is_required: boolean;
  is_visible: boolean;
  is_searchable: boolean;
  name_en: string;
  name_my: string;
  name_ch: string;
  placeholder_en: string;
  placeholder_my: string;
  placeholder_ch: string;
  hint_en: string;
  hint_my: string;
  hint_ch: string;
  max_file_size_kb: number | null;
  allowed_extensions: string[];
  field_options: string;
}

const initialFormState = (): FormState => ({
  form_schema_id: "",
  field_key: "",
  field_type: "text",
  field_section: "",
  sort_order: "",
  is_required: false,
  is_visible: true,
  is_searchable: false,
  name_en: "",
  name_my: "",
  name_ch: "",
  placeholder_en: "",
  placeholder_my: "",
  placeholder_ch: "",
  hint_en: "",
  hint_my: "",
  hint_ch: "",
  max_file_size_kb: null,
  allowed_extensions: [],
  field_options: "",
});

const initialErrorState = () => ({
  form_schema_id: "",
  field_key: "",
  name_en: "",
  name_my: "",
  name_ch: "",
  field_options: "",
  sort_order: "",
});

export default function FormFieldManagement() {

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

    return allItems.find((i: any) => i.path === '/formfield')?.permissions
      || { create: false, read: false, update: false, delete: false };
  }, [rbacData, rbacLoading]);

  const [form, setForm] = useState<FormState>(initialFormState());
  const [errors, setErrors] = useState(initialErrorState());
  const [editId, setEditId] = useState<number | null>(null);
  const [searchQuery, setSearchQuery] = useState("");
  const [sort, setSort] = useState<SortState>({ field: null, direction: null });
  const [currentPage, setCurrentPage] = useState(1);
  const [langTab, setLangTab] = useState<"en" | "my" | "ch">("en");

  // Options generator local inputs
  // const [optionLabel, setOptionLabel] = useState("");
  // const [optionValue, setOptionValue] = useState("");
  const [fieldOptions, setFieldOptions] = useState<{ label: string; value: string }[]>([]);


  // React Query Hooks
  const { data: apiResponse, isLoading } = useGetFormFieldsQuery(currentPage);
  const createMutation = useCreateFormFieldMutation();
  const updateMutation = useUpdateFormFieldMutation();
  const deleteMutation = useDeleteFormFieldMutation();

  const { data: schemaResponse, isLoading: isLoadingSchemas } = useGetAllFormSchemasQuery();

  // Add this near your other React Query hook declarations
  const { data: fieldTypesResponse, isLoading: isLoadingFieldTypes } = useGetFormFieldTypeQuery();

  // Handle data mapping variations safely depending on your backend API wrapper format
  const fieldTypesList: any[] = fieldTypesResponse?.data || fieldTypesResponse || [];

  const schemaList: FormSchemaType[] = schemaResponse?.data || schemaResponse || [];

  const schemaMap = useMemo(() => {
    return Object.fromEntries(
      schemaList.map(schema => [schema.id, schema])
    );
  }, [schemaList]);
  const fieldsList: FieldType[] = Array.isArray(apiResponse) ? apiResponse : [];
  const PAGE_SIZE = 10;
  const fromRecord = apiResponse?.from || 1;

  const processedFields = useMemo(() => {
    let list = [...fieldsList];
    if (searchQuery.trim()) {
      const q = searchQuery.toLowerCase().trim();

      list = list.filter((item) => {
        const schemaName =
          schemaMap[item.form_schema_id]?.form_title?.en ?? "";

        return [
          schemaName,
          item.field_key,
          item.field_type,
          item.field_section ?? "",
          item.field_label?.en ?? "",
          item.is_required ? "mandatory" : "optional",
        ]
          .join(" ")
          .toLowerCase()
          .includes(q);
      });
    }

    // SORT
    if (sort.field && sort.direction) {
      list.sort((a, b) => {
        let aVal: any = "";
        let bVal: any = "";

        switch (sort.field) {
          case "form_schema_name":
            aVal = schemaMap[a.form_schema_id]?.form_title?.en ?? "";
            bVal = schemaMap[b.form_schema_id]?.form_title?.en ?? "";
            break;

          case "field_key":
            aVal = a.field_key;
            bVal = b.field_key;
            break;

          case "field_type":
            aVal = a.field_type;
            bVal = b.field_type;
            break;

          case "field_section":
            aVal = a.field_section ?? "";
            bVal = b.field_section ?? "";
            break;

          case "name_en":
            aVal = a.field_label?.en ?? "";
            bVal = b.field_label?.en ?? "";
            break;

          case "is_required":
            aVal = Number(a.is_required);
            bVal = Number(b.is_required);
            break;

          case "sort_order":
            aVal = Number(a.sort_order);
            bVal = Number(b.sort_order);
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
  }, [fieldsList, searchQuery, sort]);
const { paginatedItems: paginatedData, totalPages } = usePagination(
    processedFields,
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

  const validate = (): boolean => {
    let valid = true;
    const errorMessages = initialErrorState();

    if (!form.form_schema_id) {
      errorMessages.form_schema_id = "Please select a target Form Schema group template.";
      valid = false;
    }
    if (!form.field_key.trim()) {
      errorMessages.field_key = "Field key DB key indicator is required.";
      valid = false;
    }
    if (!form.name_en.trim()) {
      errorMessages.name_en = "English display label is required.";
      valid = false;
    }

    if (!form.sort_order.trim()) {
      errorMessages.sort_order = "SortOrder is required.";
      valid = false;
    }


    if (valid) {
      if (!form.name_my.trim()) form.name_my = form.name_en;
      if (!form.name_ch.trim()) form.name_ch = form.name_en;
    }

    const isDuplicateKey = fieldsList.some(
      (item) => item.field_key.toLowerCase() === form.field_key.trim().toLowerCase() && item.id !== editId
    );

    if (isDuplicateKey) {
      errorMessages.field_key = "This field key mapping identifier already exists.";
      valid = false;
    }

    setErrors(errorMessages);

    if (!valid) {
      const missingFields = [];
      if (errorMessages.form_schema_id) missingFields.push("Form Schema Profile selection");
      if (errorMessages.field_key) missingFields.push("Unique Field Database Key");
      if (errorMessages.name_en) missingFields.push("English Text Label");
      if (errorMessages.field_options) missingFields.push("Valid JSON Field Options Array");

      Swal.fire({
        icon: "warning",
        title: "Validation Check Failed",
        html: `Please populate or fix missing configurations:<br><b style="color:#ef4444">${missingFields.join(", ")}</b>`,
      });
    }

    return valid;
  };

  const resetForm = () => {
    setEditId(null);
    setForm(initialFormState());
    setErrors(initialErrorState());
    setFieldOptions([]);
    // setOptionLabel("");
    // setOptionValue("");
  };

  // const addOptionRow = () => {
  //   if (!optionLabel.trim() || !optionValue.trim()) return;
  //   setFieldOptions([...fieldOptions, { label: optionLabel.trim(), value: optionValue.trim() }]);
  //   setOptionLabel("");
  //   setOptionValue("");
  // };

  // const removeOptionRow = (idx: number) => {
  //   setFieldOptions(fieldOptions.filter((_, i) => i !== idx));
  // };

  const handleSubmit = async (e: React.FormEvent<HTMLFormElement>) => {
    e.preventDefault();
    if (!validate()) return;

    const formatOptionalLocalization = (en: string, my: string, ch: string) => {
      return {
        en: en.trim() || null,
        my: my.trim() || null,
        ch: ch.trim() || null,
      };
    };

    let parsedOptions = null;

    // 1. Check the textarea first so your edits actually apply
    if (typeof form.field_options === "string" && form.field_options.trim()) {
      try {
        parsedOptions = JSON.parse(form.field_options.trim());
      } catch (err) {
        parsedOptions = null;
      }
    } 
    // 2. Fall back to existing fieldOptions array if textarea was empty
    else if (Array.isArray(fieldOptions) && fieldOptions.length > 0) {
      parsedOptions = fieldOptions;
    }


    const payload: any = {
      form_schema_id: Number(form.form_schema_id),
      field_key: form.field_key.trim(),
      field_type: form.field_type,
      field_section: form.field_section.trim() || null,
      sort_order: form.sort_order,
      is_required: form.is_required ? 1 : 0,
      is_visible: form.is_visible ? 1 : 0,
      is_searchable: form.is_searchable ? 1 : 0,

      field_label: {
        en: form.name_en.trim(),
        my: form.name_my.trim(),
        ch: form.name_ch.trim()
      },
      field_placeholder: formatOptionalLocalization(form.placeholder_en, form.placeholder_my, form.placeholder_ch),
      field_hint: formatOptionalLocalization(form.hint_en, form.hint_my, form.hint_ch),

      validation_rules: form.is_required ? { required: true } : null,
      conditional_logic: null,
      default_value: null,
      max_file_size_kb: form.field_type === "file" ? (Number(form.max_file_size_kb) || 0) : 0,
      allowed_extensions: form.field_type === "file" && form.allowed_extensions.length > 0 ? form.allowed_extensions : null,
      field_options: parsedOptions,
    };

    try {
      if (editId) {
        await updateMutation.mutateAsync({ id: editId, data: payload });
        Swal.fire({ icon: "success", title: "Form Field updated Successfully.", timer: 3000, showConfirmButton: false });
      } else {
        await createMutation.mutateAsync(payload);
        Swal.fire({ icon: "success", title: "Form Field Created Successfully.", timer: 3000, showConfirmButton: false });
      }
      resetForm();
    } catch (error: any) {
      const serverFeedback = error?.response?.data?.message || "Check network inspect logs for raw database rejection details.";
      Swal.fire("Action Blocked", serverFeedback, "error");
    }
  };

  const pageContainerRef = useRef<HTMLDivElement>(null);

  const handleEdit = (item: any) => {
    setEditId(item.id);
    const parsedOptionsString = item.field_options
      ? JSON.stringify(item.field_options, null, 2)
      : "";
    setForm({
      form_schema_id: String(item.form_schema_id),
      field_key: item.field_key,
      field_type: item.field_type,
      field_section: item.field_section || "",
      sort_order: item.sort_order !== null && item.sort_order !== undefined ? String(item.sort_order) : "",
      is_required: item.is_required === 1 || item.is_required === true,
      is_visible: item.is_visible === 1 || item.is_visible === true,
      is_searchable: item.is_searchable === 1 || item.is_searchable === true,
      name_en: item.field_label?.en || "",
      name_my: item.field_label?.my || "",
      name_ch: item.field_label?.ch || "",
      placeholder_en: item.field_placeholder?.en || "",
      placeholder_my: item.field_placeholder?.my || "",
      placeholder_ch: item.field_placeholder?.ch || "",
      hint_en: item.field_hint?.en || "",
      hint_my: item.field_hint?.my || "",
      hint_ch: item.field_hint?.ch || "",
      max_file_size_kb: item.max_file_size_kb,
      allowed_extensions: item.allowed_extensions || [],
      field_options: parsedOptionsString,
    });
    setFieldOptions(Array.isArray(item.field_options) ? item.field_options : []);
    if (pageContainerRef.current) {
      pageContainerRef.current.scrollTo({ top: 0, behavior: "smooth" });
    }
  };

  const handleDelete = (id: number) => {
    Swal.fire({
      title: "Drop field layout definition?",
      text: "This component logic mapping will be dropped completely.",
      icon: "warning",
      showCancelButton: true,
      confirmButtonColor: "#ef4444",
      confirmButtonText: "Confirm Delete",
    }).then(async (result) => {
      if (result.isConfirmed) {
        try {
          await deleteMutation.mutateAsync(id);
          Swal.fire("Deleted!", "Form structure schema altered successfully.", "success");
        } catch {
          Swal.fire("Process Interrupted", "Server failed to process drop action.", "error");
        }
      }
    });
  };

  return (
    <div style={styles.wrapper}>
      <LeftMenu />
      <div ref={pageContainerRef} style={styles.page}>
        <h1 style={styles.title}>{editId ? "Update Dynamic Form Fields" : "Dynamic Form Fields Core Configuration"}</h1>
        {(permissions.create || editId) && (
          <div style={styles.card}>
            <form onSubmit={handleSubmit} style={styles.form}>

              <div style={styles.formGroup}>
                <label style={styles.label}>
                  Form Schema <span style={{ color: "red" }}>*</span>
                </label>
                <select
                  value={form.form_schema_id}
                  onChange={e => setForm({ ...form, form_schema_id: e.target.value })}
                  style={styles.input}
                  disabled={isLoadingSchemas}
                >
                  <option value="">
                    {isLoadingSchemas ? "Loading schemas..." : "-- Choose Target Master Structure --"}
                  </option>
                  {schemaList.map((schema: FormSchemaType) => (
                    <option key={schema.id} value={schema.id}>
                      {schema.form_title?.en || `Schema Set Reference #${schema.id}`}
                    </option>
                  ))}
                </select>
                {errors.form_schema_id && <span style={styles.error}>{errors.form_schema_id}</span>}
              </div>

              <div style={{ display: "flex", gap: "15px" }}>
                <div style={{ ...styles.formGroup, flex: 1 }}>
                  <label style={styles.label}>Field Key <span style={{ color: "red" }}>*</span></label>
                  <input value={form.field_key} onChange={e => setForm({ ...form, field_key: e.target.value })} style={styles.input} placeholder="e.g., identity_passport_no" />
                  {errors.field_key && <span style={styles.error}>{errors.field_key}</span>}
                </div>

                <div style={{ ...styles.formGroup, flex: 1 }}>
                  <label style={styles.label}>Field Type</label>
                  <select
                    value={form.field_type}
                    onChange={e => setForm({ ...form, field_type: e.target.value })}
                    style={styles.input}
                    disabled={isLoadingFieldTypes}
                  >
                    <option value="">
                      {isLoadingFieldTypes ? "Loading components..." : "-- Choose Database Field Type --"}
                    </option>

                    {/* Safely map across your flat string array */}
                    {fieldTypesList.map((type: string) => (
                      <option key={type} value={type}>
                        {/* capitalizing the first letter makes the dropdown options look clean and premium */}
                        {type.charAt(0).toUpperCase() + type.slice(1).replace("_", " ")}
                      </option>
                    ))}
                  </select>
                </div>
              </div>

              {/* TRANSLATION MAPPING CONTAINER TABS */}
              <div style={styles.tabBar}>
                {(["en", "my", "ch"] as const).map(tab => (
                  <button type="button" key={tab} style={{ ...styles.tabBtn, borderBottom: langTab === tab ? "3px solid #2563eb" : "none", color: langTab === tab ? "#2563eb" : "#475569" }} onClick={() => setLangTab(tab)}>
                    {tab === "en" ? "🇺🇸 English Context" : tab === "my" ? "🇲🇲 Myanmar Context" : "🇨🇳 Chinese Context"}
                  </button>
                ))}
              </div>

              <div style={styles.tabContent}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>Field Label Name ({langTab.toUpperCase()}) <span style={{ color: "red" }}>*</span></label>
                  <input value={langTab === "en" ? form.name_en : langTab === "my" ? form.name_my : form.name_ch} onChange={e => setForm({ ...form, [langTab === "en" ? "name_en" : langTab === "my" ? "name_my" : "name_ch"]: e.target.value })} style={styles.input} />
                  {langTab === "en" && errors.name_en && <span style={styles.error}>{errors.name_en}</span>}
                </div>

                <div style={styles.formGroup}>
                  <label style={styles.label}>Field Placeholder ({langTab.toUpperCase()})</label>
                  <input value={langTab === "en" ? form.placeholder_en : langTab === "my" ? form.placeholder_my : form.placeholder_ch} onChange={e => setForm({ ...form, [langTab === "en" ? "placeholder_en" : langTab === "my" ? "placeholder_my" : "placeholder_ch"]: e.target.value })} style={styles.input} />
                </div>

                <div style={styles.formGroup}>
                  <label style={styles.label}>Field Hint ({langTab.toUpperCase()})</label>
                  <input value={langTab === "en" ? form.hint_en : langTab === "my" ? form.hint_my : form.hint_ch} onChange={e => setForm({ ...form, [langTab === "en" ? "hint_en" : langTab === "my" ? "hint_my" : "hint_ch"]: e.target.value })} style={styles.input} />
                </div>
              </div>

              {/* CONDITIONAL SUB SECTIONS BASED ON SELECTED FIELD TYPE */}
              {/*(form.field_type === "select" || form.field_type === "radio") && (
                <div style={{ ...styles.tabContent, background: "#f0fdf4", borderColor: "#bbf7d0" }}>
                  <h5 style={{ margin: "0 0 8px 0", color: "#16a34a" }}>Build Choice Array Option Objects</h5>
                  <div style={{ display: "flex", gap: "10px", marginBottom: "10px" }}>
                    <input type="text" placeholder="Visible String Text Label" style={styles.input} value={optionLabel} onChange={e => setOptionLabel(e.target.value)} />
                    <input type="text" placeholder="Database Input Row Value" style={styles.input} value={optionValue} onChange={e => setOptionValue(e.target.value)} />
                    <button type="button" style={{ ...styles.button, width: "90px", background: "#16a34a" }} onClick={addOptionRow}>Push Option</button>
                  </div>
                  <ul style={{ paddingLeft: "15px", margin: 0 }}>
                    {fieldOptions.map((opt, idx) => (
                      <li key={idx} style={{ fontSize: "13px", color: "#334155", marginBottom: "4px" }}>
                        Key Column: <code>{opt.value}</code> &rarr; App Rendering Label: <strong>{opt.label}</strong>
                        <span style={{ color: "#ef4444", cursor: "pointer", marginLeft: "10px", fontWeight: "bold" }} onClick={() => removeOptionRow(idx)}>✕ Drop Row</span>
                      </li>
                    ))}
                  </ul>
                </div>
              )*/}

              {form.field_type === "file" && (
                <div style={{ ...styles.tabContent, background: "#f0f9ff", borderColor: "#bae6fd" }}>
                  <h5 style={{ margin: "0 0 8px 0", color: "#0369a1" }}>File Parameters Validation Assignment Rules</h5>
                  <div style={{ display: "flex", gap: "15px" }}>
                    <div style={{ flex: 1 }}>
                      <label style={styles.label}>Max Size Constraint (KB Metrics)</label>
                      <input 
                        type="number" 
                        style={styles.input} 
                        placeholder="e.g., 2048" 
                        value={form.max_file_size_kb || ""} 
                        onChange={e => setForm({ ...form, max_file_size_kb: parseInt(e.target.value) || null })} 
                      />
                    </div>
                    <div style={{ flex: 1 }}>
                <label style={styles.label}>Allowed Suffix Blocks (Split via comma)</label>
                <input 
                  type="text" 
                  style={styles.input} 
                  placeholder="png, pdf, jpeg" 
                  value={Array.isArray(form.allowed_extensions) ? form.allowed_extensions.join(", ") : ""} 
                  onChange={e => setForm({ 
                    ...form, 
                    allowed_extensions: e.target.value.split(",").map(x => x.trim()) 
                  })} 
                />
              </div>
                  </div>
                </div>
              )}

              {/* CHECKBOX LAYOUT CONTROL BOXES SWITCHBOARD */}
              <div style={{ display: "flex", gap: "20px", padding: "4px 0" }}>
                <label style={styles.checkLabel}><input type="checkbox" checked={form.is_required} onChange={e => setForm({ ...form, is_required: e.target.checked })} /> Required</label>
                <label style={styles.checkLabel}><input type="checkbox" checked={form.is_visible} onChange={e => setForm({ ...form, is_visible: e.target.checked })} /> Visible</label>
                <label style={styles.checkLabel}><input type="checkbox" checked={form.is_searchable} onChange={e => setForm({ ...form, is_searchable: e.target.checked })} /> Searchable</label>
              </div>

              <div style={{ display: "flex", gap: "15px" }}>
                <div style={{ ...styles.formGroup, flex: 1 }}>
                  <label style={styles.label}>Field Section</label>
                  <input value={form.field_section} onChange={e => setForm({ ...form, field_section: e.target.value })} style={styles.input} placeholder="e.g., collateral_homeloan_info" />
                </div>
                <div style={{ ...styles.formGroup, flex: 1 }}>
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
             {(form.field_type === "checkbox" || form.field_type === "checkbox_group" || form.field_type === "radio" || form.field_type === "select") && (
              <div style={styles.formGroup}>
                <label style={styles.label}>Field Options (Raw JSON Array View)</label>
                <textarea
                  value={form.field_options}
                  onChange={(e) => setForm({ ...form, field_options: e.target.value })}
                  style={{
                    ...styles.input,
                    height: "140px",
                    fontFamily: "monospace",
                    borderColor: errors.field_options ? "red" : "#cbd5e1",
                    backgroundColor: "#f8fafc",
                  }}
                  placeholder={`[\n  "Manufacturing",\n  "Production",\n  "Sales",\n  "Service",\n  "Other"\n]`}
                />
              </div>
            )}

              <div style={{ display: "flex", gap: "10px", marginTop: "10px" }}>
                <button type="submit" style={styles.button}>{editId ? "Update From Field" : "Create Form Field"}</button>
                <button type="button" onClick={resetForm} style={{ ...styles.button, background: "#6b7280" }}>Cancel</button>
              </div>
            </form>
          </div>
        )}

        {/* METRICS TRACKING DATA DIRECTORY GRID DATATABLE */}
        {(permissions.read) && (
          <div style={styles.tableCard}>
            {/* Search bar */}
            <div style={styles.tableToolbar}>
              <input
                type="text"
                placeholder="Search by Form Schema, Field Key, Type, Section, Label, or Required Status"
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
              <p>Loading database structural field mapping instances...</p>
            ) : (
              <>
                <table style={styles.table}>
                  <thead>
                    <tr>
                      <th style={styles.tableheader}>No.</th>
                      <th style={{ ...styles.tableheader, ...styles.sortableHeader }} onClick={() => handleSort("form_schema_name")}>
                        <span style={styles.headerContent}>Form Schema {getSortIcon("form_schema_name")}</span>
                      </th>
                      <th style={{ ...styles.tableheader, ...styles.sortableHeader }} onClick={() => handleSort("field_key")}>
                        <span style={styles.headerContent}>Field Key {getSortIcon("field_key")}</span>
                      </th>
                      <th style={{ ...styles.tableheader, ...styles.sortableHeader }} onClick={() => handleSort("field_type")}>
                        <span style={styles.headerContent}>Field Type {getSortIcon("field_type")}</span>
                      </th>
                      <th style={{ ...styles.tableheader, ...styles.sortableHeader }} onClick={() => handleSort("name_en")}>
                        <span style={styles.headerContent}>Field Name {getSortIcon("name_en")}</span>
                      </th>
                      <th style={{ ...styles.tableheader, ...styles.sortableHeader }} onClick={() => handleSort("field_section")}>
                        <span style={styles.headerContent}>FieldSection {getSortIcon("field_section")}</span>
                      </th>
                      <th style={{ ...styles.tableheader, ...styles.sortableHeader }} onClick={() => handleSort("sort_order")}>
                        <span style={styles.headerContent}>Sort Order {getSortIcon("sort_order")}</span>
                      </th>
                      <th style={{ ...styles.tableheader, ...styles.sortableHeader }} onClick={() => handleSort("is_required")}>
                        <span style={styles.headerContent}>Is Required {getSortIcon("is_required")}</span>
                      </th>
                      <th style={styles.tableheader}>Actions</th>
                    </tr>
                  </thead>
                  <tbody>
                    {paginatedData.map((item, index) => (
                      <tr key={item.id}>
                        <td style={styles.tableCell}>{fromRecord + index}</td>
                        <td style={styles.tableCell}>
                          {schemaList.find(
                            (schema: FormSchemaType) => schema.id === item.form_schema_id
                          )?.form_title?.en || `#${item.form_schema_id}`}
                        </td>
                        <td style={styles.tableCell}><code>{item.field_key}</code></td>
                        <td style={styles.tableCell}><span style={styles.badge}>{item.field_type}</span></td>
                        <td style={styles.tableCell}>{item.field_label?.en}</td>
                        <td style={styles.tableCell}>{item.field_section || "root_layout"}</td>
                        <td style={styles.tableCell}>{item.sort_order}</td>
                        <td style={styles.tableCell}>{item.is_required ? "Mandatory" : "Optional"}</td>
                        <td style={styles.tableCell}>
                          {permissions.update && (
                            <button style={styles.editBtn} onClick={() => handleEdit(item)}>Edit</button>
                          )}
                          {permissions.delete && (
                            <button style={styles.deleteBtn} onClick={() => handleDelete(item.id)}>Delete</button>
                          )}
                        </td>
                      </tr>
                    ))}
                  </tbody>
                </table>

                {totalPages > 1 && (
                  <div style={styles.pagination}>
                    <button style={styles.button} disabled={currentPage === 1} onClick={() => setCurrentPage(prev => Math.max(prev - 1, 1))}>Prev</button>
                    <span style={styles.pageInfo}>
                Page {currentPage} / {totalPages}
              </span>
                    <button style={styles.button} disabled={currentPage === totalPages} onClick={() => setCurrentPage(prev => Math.min(prev + 1, totalPages))}>Next</button>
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
  card: { background: "#fff", padding: "20px", borderRadius: "12px", maxWidth: "700px", boxShadow: "0 2px 10px rgba(0,0,0,0.05)" },
  form: { display: "flex", flexDirection: "column", gap: "10px" },
  formGroup: { display: "flex", flexDirection: "column", gap: "4px" },
  label: { fontWeight: "600", fontSize: "12px" },
  checkLabel: { display: "flex", alignItems: "center", gap: "6px", fontSize: "14px", color: "#334155", fontWeight: "500", cursor: "pointer" },
  input: { padding: "8px 10px", border: "1px solid #cbd5e1", borderRadius: "6px", fontSize: "12px" },
  error: { color: "red", fontSize: "12px", marginTop: "2px" },
  button: { padding: "8px 16px", background: "#2563eb", color: "#fff", border: "none", borderRadius: "6px", cursor: "pointer", fontWeight: "600", fontSize: "12px" },
  tableCard: { marginTop: "30px", background: "#fff", padding: "20px", borderRadius: "12px", boxShadow: "0 2px 10px rgba(0,0,0,0.05)" },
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
  badge: { background: "#e0f2fe", color: "#0369a1", padding: "3px 8px", borderRadius: "4px", fontSize: "12px", fontWeight: "600" },
  editBtn: {
    background: "orange",
    color: "#fff",
    border: "none",
    padding: "4px 8px",
    borderRadius: "4px",
    marginRight: "5px",
    cursor: "pointer",
  },

  deleteBtn: {
    background: "red",
    color: "#fff",
    border: "none",
    padding: "4px 8px",
    borderRadius: "4px",
    cursor: "pointer",
  },
  tabBar: { display: "flex", gap: "15px", borderBottom: "1px solid #e2e8f0", marginTop: "10px" },
  tabBtn: { padding: "8px 12px", background: "none", border: "none", cursor: "pointer", fontWeight: "600", fontSize: "13px" },
  tabContent: { background: "#f8fafc", padding: "15px", borderRadius: "8px", border: "1px solid #e2e8f0", display: "flex", flexDirection: "column", gap: "10px" },
  pagination: { display: "flex", justifyContent: "center", alignItems: "center", gap: "10px", marginTop: "20px" },
  pageButton: { padding: "8px 16px", border: "none", borderRadius: "6px", cursor: "pointer", background: "#2563eb", color: "#fff", fontWeight: "500" },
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
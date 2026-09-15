import { useMemo, useState, useEffect , useRef} from "react";
import LeftMenu from "../components/LeftMenu";
import type { JobCareerType } from "../interfaces/JobCareerType";
import CKEditorComponent from "../components/CKEditorComponent";
import Swal from "sweetalert2";
import { useGetAllCategoriesQuery } from "../hooks/useCategory";
import { useGetAllMenusQuery } from "../hooks/useMenu";
import { useGetAllMenuItemsQuery } from "../hooks/useMenuItem";
import { useGetAllDepartmentsQuery } from "../hooks/useDepartments";
import { useGetOnlyBranchType } from "../hooks/useBranch";
import { useGetBenefitsDropdownQuery } from "../hooks/useBenefit";
import { useGetRBACMenuQuery } from "../hooks/useRbacMenu";
import { FaSort, FaSortUp, FaSortDown } from "react-icons/fa";
import Select, { components } from "react-select";
import {
  useGetJobCareersQuery,
  useCreateJobCareerMutation,
  useUpdateJobCareerMutation,
  useDeleteJobCareerMutation,
  useGetJobPosition,
  useGetJobStatus,
  useGetJobTypes
} from "../hooks/useJobCareer";
import { usePagination } from "../hooks/usePagination";
type SortField = "job_title_en" | "job_type" | "menu_name" | "menu_item_name" | "category_name" | "status" | "valid_from" | "valid_to" | "department_name" | "job_position";
type SortDirection = "asc" | "desc" | null;

interface SortState {
  field: SortField | null;
  direction: SortDirection;
}

export default function JobCareer() {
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

    return allItems.find((i: any) => i.path === '/jobcareer')?.permissions
      || { create: false, read: false, update: false, delete: false };
  }, [rbacData, rbacLoading]);

  const [form, setForm] = useState({
    category_id: "",
    menu_id: "",
    menu_item_id: "",
    job_title_en: "",
    job_title_my: "",
    job_description_en: "",
    job_description_my: "",
    job_requirement_en: "",
    job_requirement_my: "",
    job_type: "",
    department_id: "",
    branch_id: "",
    status: "",
    salary_status_en: "",
    salary_status_my: "",
    valid_from: "",
    valid_to: "",
    job_position: "",
    required_skills_en: "",
    required_skills_my: "",
    benefit_ids: [] as number[],
  });

  const [editId, setEditId] = useState<number | null>(null);
  const [searchQuery, setSearchQuery] = useState("");
  const [sort, setSort] = useState<SortState>({ field: null, direction: null });
  const [currentPage, setCurrentPage] = useState(1);
  const [isBenefitDropdownOpen, setIsBenefitDropdownOpen] = useState(false);

  const { data, isLoading } = useGetJobCareersQuery(currentPage);
  const { data: categoriesData } = useGetAllCategoriesQuery();
  const { data: departmentsData } = useGetAllDepartmentsQuery();
  const { data: branchesData } = useGetOnlyBranchType();
  const { data: menus = [] } = useGetAllMenusQuery();
  const { data: menuItems = [] } = useGetAllMenuItemsQuery();
  const { data: jobPosition = [] } = useGetJobPosition();
  const { data: jobStatus = [] } = useGetJobStatus();
  const { data: jobTypes = [] } = useGetJobTypes();
  const { data: benefitsData } = useGetBenefitsDropdownQuery();

  const { mutateAsync: createJobCareer } = useCreateJobCareerMutation();
  const { mutateAsync: updateJobCareer } = useUpdateJobCareerMutation();
  const { mutateAsync: deleteJobCareer } = useDeleteJobCareerMutation();

  const categories = Array.isArray(categoriesData?.data) ? categoriesData.data : [];
  const departments = Array.isArray(departmentsData?.data) ? departmentsData.data : Array.isArray(departmentsData) ? departmentsData : [];
  const branches = Array.isArray(branchesData?.data) ? branchesData.data : Array.isArray(branchesData) ? branchesData : [];
  const benefits = Array.isArray(benefitsData?.data) ? benefitsData.data : Array.isArray(benefitsData) ? benefitsData : [];

  const jobCareers = data ?? [];
  const PAGE_SIZE = 10;

  const processedJobs = useMemo(() => {
    let list = [...jobCareers];

    const q = searchQuery.trim().toLowerCase();

    if (q) {
      list = list.filter((item) =>
        [
          item.job_title_en,
          item.job_type,
          item.menu?.title_en,
          item.menu_item?.title_en,
          item.category?.name_en,
          item.department?.name_en,
          item.status,
          item.job_position,
        ]
          .filter(Boolean)
          .some((value) =>
            String(value).toLowerCase().includes(q)
          )
      );
    }

    if (sort.field && sort.direction) {
      list.sort((a, b) => {
        let aVal: any = "";
        let bVal: any = "";

        switch (sort.field) {
          case "job_title_en":
            aVal = a.job_title_en ?? "";
            bVal = b.job_title_en ?? "";
            break;

          case "job_type":
            aVal = a.job_type ?? "";
            bVal = b.job_type ?? "";
            break;

          case "menu_name":
            aVal = a.menu?.name_en ?? "";
            bVal = b.menu?.name_en ?? "";
            break;

          case "menu_item_name":
            aVal = a.menu_item?.title_en ?? "";
            bVal = b.menu_item?.title_en ?? "";
            break;

          case "category_name":
            aVal = a.category?.name_en ?? "";
            bVal = b.category?.name_en ?? "";
            break;

          case "department_name":
            aVal = a.department?.name_en ?? "";
            bVal = b.department?.name_en ?? "";
            break;

          case "status":
            aVal = a.status ?? "";
            bVal = b.status ?? "";
            break;

          case "valid_from":
            aVal = a.valid_from ?? "";
            bVal = b.valid_from ?? "";
            break;

          case "valid_to":
            aVal = a.valid_to ?? "";
            bVal = b.valid_to ?? "";
            break;

          case "job_position":
            aVal = a.job_position ?? "";
            bVal = b.job_position ?? "";
            break;
        }

        if (typeof aVal === "number" && typeof bVal === "number") {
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
  }, [jobCareers, searchQuery, sort, menus, menuItems, categories, departments]);

  const { paginatedItems: paginatedData, totalPages, from } = usePagination(
      processedJobs,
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

  const [errors, setErrors] = useState<Record<string, string>>({
    job_title_en: "",
    job_description_en: "",
    job_requirement_en: "",
    job_type: "",
    status: "",
    valid_from: "",
    valid_to: "",
    job_position: "",
    required_skills_en: "",
  });

  useEffect(() => {
    const handleOutsideClick = () => {
      setIsBenefitDropdownOpen(false);
    };
    if (isBenefitDropdownOpen) {
      window.addEventListener("click", handleOutsideClick);
    }
    return () => {
      window.removeEventListener("click", handleOutsideClick);
    };
  }, [isBenefitDropdownOpen]);

  const resetForm = () => {
    setEditId(null);
    setIsBenefitDropdownOpen(false);
    setForm({
      category_id: "",
      menu_id: "",
      menu_item_id: "",
      job_title_en: "",
      job_title_my: "",
      job_description_en: "",
      job_description_my: "",
      job_requirement_en: "",
      job_requirement_my: "",
      job_type: "",
      department_id: "",
      branch_id: "",
      status: "",
      salary_status_en: "",
      salary_status_my: "",
      valid_from: "",
      valid_to: "",
      job_position: "",
      required_skills_en: "",
      required_skills_my: "",
      benefit_ids: [],
    });
    clearErrors();
  };

  const clearErrors = () => {
    setErrors({
      job_title_en: "",
      job_description_en: "",
      job_requirement_en: "",
      job_type: "",
      status: "",
      valid_from: "",
      valid_to: "",
      job_position: "",
      required_skills_en: "",
    });
  };

  const handleBenefitToggle = (benefitId: number) => {
    setForm((prev) => {
      const alreadySelected = prev.benefit_ids.includes(benefitId);
      return {
        ...prev,
        benefit_ids: alreadySelected
          ? prev.benefit_ids.filter((id) => id !== benefitId)
          : [...prev.benefit_ids, benefitId],
      };
    });
  };

  const handleServerError = (err: any) => {
    const serverErrors = err?.response?.data?.errors || err?.data?.errors || err?.errors;
    if (serverErrors && typeof serverErrors === "object" && !Array.isArray(serverErrors)) {
      const formattedErrors: Record<string, string> = {};
      Object.keys(serverErrors).forEach((key) => {
        const errorVal = serverErrors[key];
        formattedErrors[key] = Array.isArray(errorVal) ? errorVal[0] : String(errorVal);
      });
      setErrors((prev) => ({ ...prev, ...formattedErrors }));
    } else {
      const errorString = err?.data?.message || err?.response?.data?.message || err?.message || JSON.stringify(err) || "Server Error Happen";
      Swal.fire({
        icon: "error",
        title: "Server Error",
        text: errorString,
        confirmButtonColor: "#2563eb",
      });
    }
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    clearErrors();

    // 1. Validation Logic
    const newErrors: Record<string, string> = {};
    if (!form.job_title_en) newErrors.job_title_en = "Job Title is required";
    if (!form.job_type) newErrors.job_type = "Job Type is required";
    if (!form.status) newErrors.status = "Status is required";
    if (!form.valid_from) newErrors.valid_from = "Valid from date is required";
    if (!form.valid_to) newErrors.valid_to = "Valid to date is required";
    if (!form.job_position) newErrors.job_position = "Job position is required";
    if (!form.required_skills_en) newErrors.required_skills_en = "Required skills is required";

    if (Object.keys(newErrors).length > 0) {
      setErrors(newErrors);
      return;
    }

    // 2. FormData Construction
    const formData = new FormData();
    formData.append("job_title_en", form.job_title_en);
    formData.append("job_title_my", form.job_title_my || "");
    formData.append("job_description_en", form.job_description_en);
    formData.append("job_description_my", form.job_description_my || "");
    formData.append("job_requirement_en", form.job_requirement_en);
    formData.append("job_requirement_my", form.job_requirement_my || "");
    formData.append("job_type", form.job_type);
    formData.append("status", form.status);
    formData.append("salary_status_en", form.salary_status_en || "");
    formData.append("salary_status_my", form.salary_status_my || "");
    formData.append("valid_from", form.valid_from);
    formData.append("valid_to", form.valid_to);
    formData.append("job_position", form.job_position);
    formData.append("required_skills_en", form.required_skills_en);
    formData.append("required_skills_my", form.required_skills_my || "");

    if (form.category_id) formData.append("category_id", String(form.category_id));
    if (form.menu_id) formData.append("menu_id", String(form.menu_id));
    if (form.menu_item_id) formData.append("menu_item_id", String(form.menu_item_id));
    if (form.department_id) formData.append("department_id", String(form.department_id));
    if (form.branch_id) formData.append("branch_id", String(form.branch_id));

    // 3. Benefit IDs Handling (Correct Laravel Format)
    if (form.benefit_ids && form.benefit_ids.length > 0) {
      form.benefit_ids.forEach((id: number, index: number) => {
        formData.append(`benefit_ids[${index}]`, id.toString());
      });
    } else {
      formData.append("benefit_ids", ""); // Clear existing benefits
    }

    try {
      if (editId) {
        formData.append("_method", "PUT");
        await updateJobCareer({ id: editId, data: formData });
      } else {
        await createJobCareer(formData);
      }
      resetForm();
    } catch (err: any) {
      handleServerError(err);
    }
  };
  const pageContainerRef = useRef<HTMLDivElement>(null);
  const handleEdit = (item: any) => {
    setEditId(item.id!);
    clearErrors();

    // Extract Benefit IDs
    let existingBenefitIds: number[] = [];
    if (Array.isArray(item.benefits)) {
      existingBenefitIds = item.benefits.map((b: any) => Number(b.id));
    } else if (item.benefit_ids) {
      try {
        const parsed = typeof item.benefit_ids === 'string' ? JSON.parse(item.benefit_ids) : item.benefit_ids;
        existingBenefitIds = Array.isArray(parsed) ? parsed.map(Number) : [];
      } catch {
        existingBenefitIds = [];
      }
    }

    setForm({
      category_id: item.category_id ? String(item.category_id) : "",
      menu_id: item.menu_id ? String(item.menu_id) : "",
      menu_item_id: item.menu_item_id ? String(item.menu_item_id) : "",
      job_title_en: item.job_title_en || "",
      job_title_my: item.job_title_my || "",
      job_description_en: item.job_description_en || "",
      job_description_my: item.job_description_my || "",
      job_requirement_en: item.job_requirement_en || "",
      job_requirement_my: item.job_requirement_my || "",
      job_type: item.job_type || "",
      department_id: item.department_id ? String(item.department_id) : "",
      branch_id: item.branch_id ? String(item.branch_id) : "",
      status: item.status || "",
      salary_status_en: item.salary_status_en || "",
      salary_status_my: item.salary_status_my || "",
      valid_from: item.valid_from ? item.valid_from.substring(0, 10) : "",
      valid_to: item.valid_to ? item.valid_to.substring(0, 10) : "",
      job_position: item.job_position || "",
      required_skills_en: item.required_skills_en || "",
      required_skills_my: item.required_skills_my || "",
      benefit_ids: existingBenefitIds,
    });

     if (pageContainerRef.current) {
    pageContainerRef.current.scrollTo({ top: 0, behavior: "smooth" });
  }
  };

  const handleDeleteClick = (item: JobCareerType) => {
    Swal.fire({
      title: "Are you sure?",
      text: `Do you really want to delete "${item.job_title_en || "this job vacancy"}"?`,
      icon: "warning",
      showCancelButton: true,
      confirmButtonColor: "#ef4444",
      cancelButtonColor: "#6b7280",
      confirmButtonText: "Yes, delete it!",
    }).then((result) => {
      if (result.isConfirmed && item.id !== undefined) {
        deleteJobCareer(item.id);
      }
    });
  };

  return (
    <div style={styles.wrapper}>
      <LeftMenu />

      <div ref={pageContainerRef} style={styles.page}>
        <h1 style={styles.title}>
          {editId ? "Update Job Career Management" : "Job Career Management"}
        </h1>
        {(permissions.create || editId) && (
          <div style={styles.card}>
            <form onSubmit={handleSubmit} style={styles.form}>

              {/* ROW 1 */}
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
              </div>

              {/* ROW 2 */}
              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>Menu Item</label>
                  <select
                    value={form.menu_item_id}
                    onChange={(e) => setForm({ ...form, menu_item_id: e.target.value })}
                    style={styles.input}
                  >
                    <option value="">Select Menu Item</option>
                    {menuItems
                      .filter((mi: any) => !form.menu_id || String(mi.menu_id) === String(form.menu_id))
                      .map((mi: any) => (
                        <option key={mi.id} value={mi.id}>{mi.name_en || mi.title_en || mi.name}</option>
                      ))}
                  </select>
                </div>

                <div style={styles.formGroup}>
                  <label style={styles.label}>Job Type <span style={{ color: "red" }}>*</span></label>
                  <select
                    value={form.job_type}
                    onChange={(e) => setForm({ ...form, job_type: e.target.value })}
                    style={{ ...styles.input, borderColor: errors.job_type ? "red" : "#ccc" }}
                  >
                    <option value="">Select Types</option>
                    {jobTypes.map((d: string, i: number) => (
                      <option key={i} value={d}>{d.replace('_', ' ')}</option>
                    ))}
                  </select>
                  {errors.job_type && <span style={styles.error}>{errors.job_type}</span>}
                </div>
              </div>

              {/* ROW 3 */}
              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>Job Title (EN) <span style={{ color: "red" }}>*</span></label>
                  <input
                    value={form.job_title_en}
                    onChange={(e) => setForm({ ...form, job_title_en: e.target.value })}
                    style={{ ...styles.input, borderColor: errors.job_title_en ? "red" : "#ccc" }}
                  />
                  {errors.job_title_en && <span style={styles.error}>{errors.job_title_en}</span>}
                </div>

                <div style={styles.formGroup}>
                  <label style={styles.label}>Job Title (MY)</label>
                  <input
                    value={form.job_title_my}
                    onChange={(e) => setForm({ ...form, job_title_my: e.target.value })}
                    style={styles.input}
                  />
                </div>
              </div>

              {/* ROW 4 */}
              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>Department</label>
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
                </div>

                <div style={styles.formGroup}>
                    <label style={styles.label}>Branch</label>
                    <Select
                      options={branches.map((b: any) => ({ 
                        value: b.id, 
                        label: b.name_en || b.title_en || b.name 
                      }))}
                      value={
                        branches.find((b: any) => String(b.id) === String(form.branch_id))
                          ? {
                              value: form.branch_id,
                              label: branches.find((b: any) => String(b.id) === String(form.branch_id))?.name_en ||
                                    branches.find((b: any) => String(b.id) === String(form.branch_id))?.title_en ||
                                    branches.find((b: any) => String(b.id) === String(form.branch_id))?.name,
                            }
                          : null
                      }
                      onChange={(selected: any) =>
                        setForm({ ...form, branch_id: selected ? String(selected.value) : "" })
                      }
                      placeholder="search branch"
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

              {/* ROW 5 */}
              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>Status <span style={{ color: "red" }}>*</span></label>
                  <select
                    value={form.status}
                    onChange={(e) => setForm({ ...form, status: e.target.value })}
                    style={{ ...styles.input, borderColor: errors.status ? "red" : "#ccc" }}
                  >
                    <option value="">Select Status</option>
                    {jobStatus.map((d: string, i: number) => (
                      <option key={i} value={d}>{d.replace('_', ' ')}</option>
                    ))}
                  </select>
                  {errors.status && <span style={styles.error}>{errors.status}</span>}
                </div>

                <div style={styles.formGroup}>
                  <label style={styles.label}>Salary Status (EN)</label>
                  <input
                    value={form.salary_status_en}
                    placeholder="e.g. Negotiable"
                    onChange={(e) => setForm({ ...form, salary_status_en: e.target.value })}
                    style={styles.input}
                  />
                </div>
              </div>

              {/* ROW 6 */}
              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>Salary Status (MY)</label>
                  <input
                    value={form.salary_status_my}
                    onChange={(e) => setForm({ ...form, salary_status_my: e.target.value })}
                    style={styles.input}
                  />
                </div>
                <div style={styles.formGroup}>
                  <label style={styles.label}>Job Position <span style={{ color: "red" }}>*</span></label>
                  <select
                    value={form.job_position}
                    onChange={(e) => setForm({ ...form, job_position: e.target.value })}
                    style={{ ...styles.input, borderColor: errors.job_position ? "red" : "#ccc" }}
                  >
                    <option value="">Select Job Position</option>
                    {jobPosition.map((d: string, i: number) => (
                      <option key={i} value={d}>{d.replace('_', ' ')}</option>
                    ))}
                  </select>
                  {errors.job_position && <span style={styles.error}>{errors.job_position}</span>}
                </div>
              </div>

              {/* ROW 7 */}
              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>Valid From <span style={{ color: "red" }}>*</span></label>
                  <input
                    type="date"
                    value={form.valid_from}
                    onChange={(e) => setForm({ ...form, valid_from: e.target.value })}
                    style={{ ...styles.input, borderColor: errors.valid_from ? "red" : "#ccc" }}
                  />
                  {errors.valid_from && <span style={styles.error}>{errors.valid_from}</span>}
                </div>

                <div style={styles.formGroup}>
                  <label style={styles.label}>Valid To <span style={{ color: "red" }}>*</span></label>
                  <input
                    type="date"
                    value={form.valid_to}
                    onChange={(e) => setForm({ ...form, valid_to: e.target.value })}
                    style={{ ...styles.input, borderColor: errors.valid_to ? "red" : "#ccc" }}
                  />
                  {errors.valid_to && <span style={styles.error}>{errors.valid_to}</span>}
                </div>
              </div>

              {/* BENEFITS DROPDOWN */}
              <div style={styles.formGroup}>
                <label style={styles.label}>Select Job Benefits</label>
                <div style={styles.dropdownWrapper}>
                  <div
                    style={styles.dropdownSelector}
                    onClick={(e) => {
                      e.stopPropagation();
                      setIsBenefitDropdownOpen(!isBenefitDropdownOpen);
                    }}
                  >
                    {form.benefit_ids.length === 0 ? (
                      <span style={{ color: "#9ca3af" ,fontSize: "12px",}}>Choose options...</span>
                    ) : (
                      <div style={{ ...styles.tagContainer, fontSize: "12px" }}>
                        {form.benefit_ids.map((id) => {
                          const target = benefits.find((b: any) => String(b.id) === String(id));
                          return (
                            <span key={id} style={styles.tagBadge}>
                              {target?.title?.en || target?.title || `Benefit #${id}`}
                              <button
                                type="button"
                                onClick={(e) => {
                                  e.stopPropagation();
                                  handleBenefitToggle(Number(id));
                                }}
                                style={styles.tagRemoveBtn}
                              >
                                &times;
                              </button>
                            </span>
                          );
                        })}
                      </div>
                    )}
                    <span style={{ ...styles.dropdownArrow, transform: isBenefitDropdownOpen ? "rotate(0deg)" : "rotate(180deg)" }}>▼</span>
                  </div>

                  {isBenefitDropdownOpen && (
                    <div style={styles.dropdownMenu} onClick={(e) => e.stopPropagation()}>
                      {benefits.length === 0 ? (
                        <div style={{ padding: "10px", color: "#6b7280", fontSize: "12px" }}>No benefits setup found.</div>
                      ) : (
                        benefits.map((b: any) => {
                          const isChecked = form.benefit_ids.some((id) => String(id) === String(b.id));
                          return (
                            <div
                              key={b.id}
                              style={{ ...styles.dropdownItem, fontSize: "12px",background: isChecked ? "#eff6ff" : "transparent" }}
                              onClick={() => handleBenefitToggle(Number(b.id))}
                            >
                              <input type="checkbox" checked={isChecked} readOnly style={{ cursor: "pointer" }} />
                              <span style={{ fontSize: "12px" }}>{b.title?.en || b.title || `Benefit #${b.id}`}</span>
                            </div>
                          );
                        })
                      )}
                    </div>
                  )}
                </div>
              </div>

              {/* CKEDITORS: Required Skills */}
              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>Required Skills (EN) <span style={{ color: "red" }}>*</span></label>
                  <CKEditorComponent
                    key={`skills-en-${editId}`}
                    value={form.required_skills_en}
                    onChange={(v) => setForm((prev) => ({ ...prev, required_skills_en: v }))}
                  />
                  {errors.required_skills_en && <span style={styles.error}>{errors.required_skills_en}</span>}
                </div>

                <div style={styles.formGroup}>
                  <label style={styles.label}>Required Skills (MY)</label>
                  <CKEditorComponent
                    key={`skills-my-${editId}`}
                    value={form.required_skills_my}
                    onChange={(v) => setForm((prev) => ({ ...prev, required_skills_my: v }))}
                  />
                </div>
              </div>

              {/* CKEDITORS: Job Description */}
              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>Job Description (EN) <span style={{ color: "red" }}>*</span></label>
                  <CKEditorComponent
                    key={`desc-en-${editId}`}
                    value={form.job_description_en}
                    onChange={(v) => setForm((prev) => ({ ...prev, job_description_en: v }))}
                  />
                  {errors.job_description_en && <span style={styles.error}>{errors.job_description_en}</span>}
                </div>

                <div style={styles.formGroup}>
                  <label style={styles.label}>Job Description (MY)</label>
                  <CKEditorComponent
                    key={`desc-my-${editId}`}
                    value={form.job_description_my}
                    onChange={(v) => setForm((prev) => ({ ...prev, job_description_my: v }))}
                  />
                </div>
              </div>

              {/* CKEDITORS: Job Requirement */}
              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>Job Requirement (EN) <span style={{ color: "red" }}>*</span></label>
                  <CKEditorComponent
                    key={`req-en-${editId}`}
                    value={form.job_requirement_en}
                    onChange={(v) => setForm((prev) => ({ ...prev, job_requirement_en: v }))}
                  />
                  {errors.job_requirement_en && <span style={styles.error}>{errors.job_requirement_en}</span>}
                </div>

                <div style={styles.formGroup}>
                  <label style={styles.label}>Job Requirement (MY)</label>
                  <CKEditorComponent
                    key={`req-my-${editId}`}
                    value={form.job_requirement_my}
                    onChange={(v) => setForm((prev) => ({ ...prev, job_requirement_my: v }))}
                  />
                </div>
              </div>

              <div style={{ display: "flex", gap: "12px", marginTop: "10px" }}>
                <button type="submit" style={styles.button}>
                  {editId ? "Update Job" : "Create Job"}
                </button>
                <button type="button" onClick={resetForm} style={{ ...styles.button, background: "#6b7280" }}>
                  Cancel
                </button>
              </div>
            </form>
          </div>
        )}

        {/* TABLE */}
        {(permissions.read) && (
          <>
            <div style={styles.tableCard}>
              {/* Search bar */}
              <div style={styles.tableToolbar}>
                <input
                  type="text"
                  placeholder="Search by job title,menu, menu item, category..."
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
                      <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("job_title_en")}>
                        <span style={styles.headerContent}>Job Title EN {getSortIcon("job_title_en")}</span>
                      </th>
                      <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("job_type")}>
                        <span style={styles.headerContent}>Job Type {getSortIcon("job_type")}</span>
                      </th>
                      <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("department_name")}>
                        <span style={styles.headerContent}>Department {getSortIcon("department_name")}</span>
                      </th>
                      <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("menu_name")}>
                        <span style={styles.headerContent}>Menu {getSortIcon("menu_name")}</span>
                      </th>
                      <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("menu_item_name")}>
                        <span style={styles.headerContent}>MenuItem {getSortIcon("menu_item_name")}</span>
                      </th>
                      <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("category_name")}>
                        <span style={styles.headerContent}>Category {getSortIcon("category_name")}</span>
                      </th>
                      <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("job_position")}>
                        <span style={styles.headerContent}>Job Position {getSortIcon("job_position")}</span>
                      </th>
                      <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("valid_from")}>
                        <span style={styles.headerContent}>Valid From {getSortIcon("valid_from")}</span>
                      </th>
                      <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("valid_to")}>
                        <span style={styles.headerContent}>Valid To {getSortIcon("valid_to")}</span>
                      </th>
                      <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("status")}>
                        <span style={styles.headerContent}>Status {getSortIcon("status")}</span>
                      </th>
                      <th style={styles.tableHeader}>Action</th>
                    </tr>
                  </thead>
                  <tbody>
                    {paginatedData.map((item: any, index: number) => (
                      <tr key={item.id}>
                        <td style={styles.tableCell}>{from + index}</td>
                        <td style={styles.tableCell}>{item.job_title_en || "-"}</td>
                        <td style={styles.tableCell}>{item.job_type || "-"}</td>
                        <td style={styles.tableCell}>
                          {departments.find((d: any) => String(d.id) === String(item.department_id))?.name_en || "-"}
                        </td>
                        <td style={styles.tableCell}>
                          {menus.find((d: any) => String(d.id) === String(item.menu_id))?.name_en || "-"}</td>
                        <td style={styles.tableCell}>
                          {menuItems.find((d: any) => String(d.id) === String(item.menu_item_id))?.title_en || "-"}</td>
                        <td style={styles.tableCell} dangerouslySetInnerHTML={{ __html: item.category?.name_en || "-" }} />
                        <td style={styles.tableCell}>{item.job_position || "-"}</td>
                        <td style={styles.tableCell}>{item.valid_from ? item.valid_from.substring(0, 10) : "-"}</td>
                        <td style={styles.tableCell}>{item.valid_to ? item.valid_to.substring(0, 10) : "-"}</td>
                         <td style={styles.tableCell}>
                          <span style={{
                            padding: "4px 8px",
                            borderRadius: "4px",
                            fontSize: "12px",
                            fontWeight: "bold",
                            background: item.status === "open" ? "#d1fae5" : item.status === "closed" ? "#fee2e2" : "#fef3c7",
                            color: item.status === "open" ? "#065f46" : item.status === "closed" ? "#991b1b" : "#92400e"
                          }}>
                            {item.status}
                          </span>
                        </td>
                        <td style={styles.tableCell}>
                          <div style={styles.actionWrapper}>
                          {permissions.update && (
                            <button style={styles.editBtn} onClick={() => handleEdit(item)}>Edit</button>
                          )}
                          {permissions.delete && (
                            <button style={styles.deleteBtn} onClick={() => handleDeleteClick(item)}>Delete</button>
                          )}
                          </div>
                        </td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              )}
            </div>

            {/* PAGINATION */}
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
  pageButton: { padding: "4px 8px", border: "none", borderRadius: "4px", cursor: "pointer", background: "#2563eb", color: "#fff", fontWeight: "600", fontSize: "12px" },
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
  dropdownWrapper: { position: "relative" },
  dropdownSelector: { display: "flex", justifyContent: "space-between", alignItems: "center", minHeight: "38px", padding: "6px 12px", borderRadius: "6px", border: "1px solid #ccc", cursor: "pointer", background: "#fff" },
  dropdownArrow: { fontSize: "10px", color: "#6b7280", transition: "transform 0.2s" },
  dropdownMenu: { position: "absolute", top: "100%", left: 0, right: 0, zIndex: 10, background: "#fff", border: "1px solid #ccc", borderRadius: "6px", marginTop: "4px", maxHeight: "200px", overflowY: "auto", boxShadow: "0 4px 6px rgba(0,0,0,0.05)" },
  dropdownItem: { display: "flex", alignItems: "center", gap: "8px", padding: "8px 12px", cursor: "pointer", fontSize: "12px", transition: "background 0.15s" },
  actionWrapper: {
    display: "flex",
    alignItems: "center",
    gap: "6px", // Space between Edit and Delete buttons
  },
}
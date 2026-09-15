import { useMemo, useRef, useState } from "react";
import LeftMenu from "../components/LeftMenu";
import type { BranchType } from "../interfaces/BranchType";
import Swal from "sweetalert2";
import { useGetRBACMenuQuery } from "../hooks/useRbacMenu";
import { FaSort, FaSortUp, FaSortDown } from "react-icons/fa";
import { usePagination } from "../hooks/usePagination";
import { useGetAllRegionStateQuery } from "../hooks/useRegionState";
import { useGetAllDistinctQuery } from "../hooks/useDistinct";
import { useGetAllTownshipQuery } from "../hooks/useTownship";
import { useGetAllCityQuery } from "../hooks/useCity";
import { useGetAllDepartmentsQuery } from "../hooks/useDepartments";
import Select, { components } from "react-select";
import {
  useGetBranchesQuery,
  useCreateBranchMutation,
  useUpdateBranchMutation,
  useDeleteBranchMutation,
  useGetBranchType,
  useGetBranchStatus,
} from "../hooks/useBranch";

type SortField = "name_en" | "address_en" | "type" | "status";
type SortDirection = "asc" | "desc" | null;

interface SortState {
  field: SortField | null;
  direction: SortDirection;
}

export default function Branch() {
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

    return allItems.find((i: any) => i.path === '/branch')?.permissions
      || { create: false, read: false, update: false, delete: false };
  }, [rbacData, rbacLoading]);

  const [form, setForm] = useState({
    department_id: "",
    type: "",
    name_en: "",
    name_my: "",
    name_ch: "",
    address_en: "",
    address_my: "",
    address_ch: "",
    region_state_id: "",
    distinct_id: "",
    township_id: "",
    city_id: "",
    phone_numbers: "",
    latitude: "",
    longitude: "",
    opening_hours: "",
    status: "",
    embed_map_src:"",
    shared_map_url:"",
  });

  const [editId, setEditId] = useState<number | null>(null);
  const [detailData, setDetailData] = useState<BranchType | null>(null);
  const [searchQuery, setSearchQuery] = useState("");
  const [sort, setSort] = useState<SortState>({ field: null, direction: null });
  const [currentPage, setCurrentPage] = useState(1);
  const PAGE_SIZE = 10;
  const { data, isLoading } = useGetBranchesQuery(currentPage);

  const { data: regions = [] } = useGetAllRegionStateQuery();
  const { data: districts = [] } = useGetAllDistinctQuery();
  const { data: townships = [] } = useGetAllTownshipQuery();
  const { data: cities = [] } = useGetAllCityQuery();
  const { data: departments = [] } = useGetAllDepartmentsQuery();
  const { data: branchStatus = [] } = useGetBranchStatus();
  const { data: branchType = [] } = useGetBranchType();
  const { mutateAsync: createBranch } = useCreateBranchMutation();
  const { mutateAsync: updateBranch } = useUpdateBranchMutation();
  const { mutateAsync: deleteBranch } = useDeleteBranchMutation();

  const branches = Array.isArray(data) ? data : data?.data || [];

  const processedBranches = useMemo(() => {
    let list = [...branches];
    const q = searchQuery.trim().toLowerCase();

    if (q) {
      list = list.filter((item) =>
        [
          item.name_en,
          item.address_en,
          item.type,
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
          case "name_en":
            aVal = a.name_en ?? "";
            bVal = b.name_en ?? "";
            break;

          case "address_en":
            aVal = a.address_en ?? "";
            bVal = b.address_en ?? "";
            break;

          case "type":
            aVal = a.type ?? "";
            bVal = b.type ?? "";
            break;

          case "status":
            aVal = a.status ?? "";
            bVal = b.status ?? "";
            break;
        }

        return sort.direction === "asc"
          ? String(aVal).localeCompare(String(bVal))
          : String(bVal).localeCompare(String(aVal));
      });
    }

    return list;
  }, [branches, searchQuery, sort]);

   const { paginatedItems: paginatedData, totalPages, from } = usePagination(
    processedBranches,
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

  const [errors, setErrors] = useState<Record<string, string>>({
    department_id: "",
    name_en: "",
    name_my: "",
    name_ch: "",
    type: "",
    address_en: "",
    address_my: "",
    address_ch: "",
    region_state_id: "",
    distinct_id: "",
    township_id: "",
    city_id: "",
    latitude: "",
    longitude: "",
    opening_hours: "",
    phone_numbers: "",
  });

  //RESET 
  const resetForm = () => {
    setEditId(null);
    setForm({
      department_id: "",
      type: "",
      name_en: "",
      name_my: "",
      name_ch: "",
      address_en: "",
      address_my: "",
      address_ch: "",
      region_state_id: "",
      distinct_id: "",
      township_id: "",
      city_id: "",
      phone_numbers: "",
      latitude: "",
      longitude: "",
      opening_hours: "",
      status: "",
      embed_map_src:"",
      shared_map_url:"",
    });

    clearErrors();
  };

  const clearErrors = () => {
    setErrors({
      department_id: "",
      name_en: "",
      name_my: "",
      name_ch: "",
      type: "",
      address_en: "",
      address_my: "",
      address_ch: "",
      region_state_id: "",
      distinct_id: "",
      township_id: "",
      city_id: "",
      latitude: "",
      longitude: "",
      opening_hours: "",
      phone_numbers: "",
      embed_map_src:"",
      shared_map_url:""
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

  // SUBMIT 
  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    clearErrors();

    let hasClientError = false;
    const clientErrors: Record<string, string> = {};

    if (!form.type) { clientErrors.type = "Type is required."; hasClientError = true; }
    if (!form.name_en?.trim()) { clientErrors.name_en = "Branch Name (EN) is required."; hasClientError = true; }
    if (!form.address_en?.trim()) { clientErrors.address_en = "Address (EN) is required."; hasClientError = true; }
    if (!form.region_state_id) { clientErrors.region_state_id = "Region/State is required."; hasClientError = true; }
    if (!form.distinct_id) { clientErrors.distinct_id = "District is required."; hasClientError = true; }
    if (!form.township_id) { clientErrors.township_id = "Township is required."; hasClientError = true; }
    if (!form.city_id) { clientErrors.city_id = "City is required."; hasClientError = true; }
    if (!form.latitude?.trim()) { clientErrors.latitude = "Latitude is required."; hasClientError = true; }
    if (!form.longitude?.trim()) { clientErrors.longitude = "Longitude is required."; hasClientError = true; }
    if (!form.opening_hours?.trim()) { clientErrors.opening_hours = "Opening Hours is required."; hasClientError = true; }
    if (!form.status) { clientErrors.status = "Status is required."; hasClientError = true; }

    if (hasClientError) {
      setErrors((prev) => ({ ...prev, ...clientErrors }));
      window.scrollTo({ top: 0, behavior: "smooth" });
      return;
    }

    const payload: any = {
      department_id: Number(form.department_id) || null,
      type: form.type,
      name_en: form.name_en,
      name_my: form.name_my || null,
      name_ch: form.name_ch || null,
      address_en: form.address_en,
      address_my: form.address_my || null,
      address_ch: form.address_ch || null,
      city_id: Number(form.city_id),
      township_id: Number(form.township_id),
      region_state_id: Number(form.region_state_id),
      distinct_id: Number(form.distinct_id),
      latitude: Number(form.latitude),
      longitude: Number(form.longitude),
      phone_numbers: form.phone_numbers || null,
      status: form.status,
      opening_hours: form.opening_hours,
      embed_map_src: form.embed_map_src || null,
      shared_map_url: form.shared_map_url || null
    };

    try {
      if (editId) {
        await updateBranch({ id: editId, ...payload });
        resetForm();
      } else {
        await createBranch(payload);
        resetForm();
      }
    } catch (err: any) {
      handleServerError(err);
    }
  };

  const pageContainerRef = useRef<HTMLDivElement>(null);

  //  EDIT (Scroll to top & Title text dynamic switch) 
  const handleEdit = (item: BranchType) => {
    setEditId(item.id);
    clearErrors();

    let hoursString = "";
    if (item.opening_hours) {
      if (typeof item.opening_hours === "object") {
        hoursString = (item.opening_hours as any).en || "";
      } else {
        hoursString = String(item.opening_hours);
      }
    }

    setForm({
      department_id: String(item.department_id || ""),
      type: item.type || "",
      name_en: item.name_en || "",
      name_my: item.name_my || "",
      name_ch: item.name_ch || "",
      address_en: item.address_en || "",
      address_my: item.address_my || "",
      address_ch: item.address_ch || "",
      region_state_id: String(item.region_state_id || ""),
      distinct_id: String(item.distinct_id || ""),
      township_id: String(item.township_id || ""),
      city_id: String(item.city_id || ""),
      phone_numbers: item.phone_numbers || "",
      latitude: String(item.latitude || ""),
      longitude: String(item.longitude || ""),
      opening_hours: hoursString,
      status: item.status || "",
      shared_map_url: item.shared_map_url || "",
      embed_map_src: item.embed_map_src || ""
    });

   if (pageContainerRef.current) {
    pageContainerRef.current.scrollTo({ top: 0, behavior: "smooth" });
  }
  };

  const handleDeleteClick = (item: BranchType) => {
    Swal.fire({
      title: "Are you sure?",
      text: `Do you really want to delete "${item.name_en || "this branch"}"?`,
      icon: "warning",
      showCancelButton: true,
      confirmButtonColor: "#ef4444",
      confirmButtonText: "Yes, delete it!",
      cancelButtonText: "Cancel"
    }).then((result) => {
      if (result.isConfirmed) {
        deleteBranch(item.id);
      }
    });
  };
return (
    <div style={styles.wrapper}>
      <LeftMenu />

      <div ref={pageContainerRef} style={styles.page}>
        <h1 style={styles.title}>
          {editId ? "Update Branch/Service Management" : "Branch/Service Management"}
        </h1>

        {(permissions.create || editId) && (
          <div style={styles.card}>
            <form onSubmit={handleSubmit} style={styles.form}>

              {/* ROW 1: Department & Type */}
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
                  {errors.department_id && <span style={styles.error}>{errors.department_id}</span>}
                </div>

                <div style={styles.formGroup}>
                  <label style={styles.label}>Service Type <span style={{ color: "red" }}>*</span></label>
                  <select
                    value={form.type}
                    onChange={(e) => setForm({ ...form, type: e.target.value })}
                    style={{ ...styles.input, borderColor: errors.type ? "red" : "#ccc" }}
                  >
                    <option value="">Select Type</option>
                    {branchType.map((d: string, i: number) => (
                      <option key={i} value={d}>
                        {d.replace('_', ' ')}
                      </option>
                    ))}
                  </select>
                  {errors.type && <span style={styles.error}>{errors.type}</span>}
                </div>
              </div>

              {/* ROW 2: Branch Name EN & Branch Name MY */}
              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>Branch/Service Name EN <span style={{ color: "red" }}>*</span></label>
                  <input
                    value={form.name_en}
                    onChange={(e) => setForm({ ...form, name_en: e.target.value })}
                    style={styles.input}
                  />
                  {errors.name_en && <span style={styles.error}>{errors.name_en}</span>}
                </div>

                <div style={styles.formGroup}>
                  <label style={styles.label}>Branch/Service Name MY</label>
                  <input
                    value={form.name_my}
                    onChange={(e) => setForm({ ...form, name_my: e.target.value })}
                    style={styles.input}
                  />
                  {errors.name_my && <span style={styles.error}>{errors.name_my}</span>}
                </div>
              </div>

              {/* ROW 3: Branch Name CH & Address EN */}
              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>Branch/Service Name CH</label>
                  <input
                    value={form.name_ch}
                    onChange={(e) => setForm({ ...form, name_ch: e.target.value })}
                    style={styles.input}
                  />
                  {errors.name_ch && <span style={styles.error}>{errors.name_ch}</span>}
                </div>

                <div style={styles.formGroup}>
                  <label style={styles.label}>Address EN <span style={{ color: "red" }}>*</span></label>
                  <input
                    value={form.address_en}
                    onChange={(e) => setForm({ ...form, address_en: e.target.value })}
                    style={{ ...styles.input, borderColor: errors.address_en ? "red" : "#ccc" }}
                  />
                  {errors.address_en && <span style={styles.error}>{errors.address_en}</span>}
                </div>
              </div>

              {/* ROW 4: Address MY & Address CH */}
              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>Address MY</label>
                  <input
                    value={form.address_my}
                    onChange={(e) => setForm({ ...form, address_my: e.target.value })}
                    style={styles.input}
                  />
                  {errors.address_my && <span style={styles.error}>{errors.address_my}</span>}
                </div>

                <div style={styles.formGroup}>
                  <label style={styles.label}>Address CH</label>
                  <input
                    value={form.address_ch}
                    onChange={(e) => setForm({ ...form, address_ch: e.target.value })}
                    style={styles.input}
                  />
                  {errors.address_ch && <span style={styles.error}>{errors.address_ch}</span>}
                </div>
              </div>

              <div style={styles.row}>
                  {/* Region / State */}
                  <div style={styles.formGroup}>
                    <label style={styles.label}>Region / State <span style={{ color: "red" }}>*</span></label>
                    <Select
                      options={regions.map((r: any) => ({ value: r.id, label: r.name_en }))}
                      value={
                        regions.find((r: any) => String(r.id) === String(form.region_state_id))
                          ? {
                              value: form.region_state_id,
                              label: regions.find((r: any) => String(r.id) === String(form.region_state_id))?.name_en,
                            }
                          : null
                      }
                      onChange={(selected: any) =>
                        setForm({
                          ...form,
                          region_state_id: selected ? String(selected.value) : "",
                          distinct_id: "",
                          township_id: "",
                          city_id: "",
                        })
                      }
                      placeholder="Select Region"
                      isSearchable={true}
                      components={{ DropdownIndicator, IndicatorSeparator: null }}
                      styles={{
                        control: (provided) => ({
                          ...provided,
                          fontSize: "12px",
                          borderColor: errors.region_state_id ? "red" : "#ccc",
                        }),
                        option: (provided) => ({ ...provided, fontSize: "12px" }),
                        placeholder: (provided) => ({ ...provided, fontSize: "12px" }),
                        singleValue: (provided) => ({ ...provided, fontSize: "12px" }),
                        menu: (provided) => ({ ...provided, zIndex: 9999 }),
                      }}
                    />
                    {errors.region_state_id && <span style={styles.error}>{errors.region_state_id}</span>}
                  </div>

                  {/* Districts */}
                  <div style={styles.formGroup}>
                    <label style={styles.label}>Districts <span style={{ color: "red" }}>*</span></label>
                    <Select
                      options={districts
                        .filter((d: any) => String(d.regions_state_id) === String(form.region_state_id))
                        .map((d: any) => ({ value: d.id, label: d.name_en }))}
                      value={
                        districts.find((d: any) => String(d.id) === String(form.distinct_id))
                          ? {
                              value: form.distinct_id,
                              label: districts.find((d: any) => String(d.id) === String(form.distinct_id))?.name_en,
                            }
                          : null
                      }
                      onChange={(selected: any) =>
                        setForm({
                          ...form,
                          distinct_id: selected ? String(selected.value) : "",
                          township_id: "",
                          city_id: "",
                        })
                      }
                      placeholder="Select District"
                      isSearchable={true}
                      components={{ DropdownIndicator, IndicatorSeparator: null }}
                      styles={{
                        control: (provided) => ({
                          ...provided,
                          fontSize: "12px",
                          borderColor: errors.distinct_id ? "red" : "#ccc",
                        }),
                        option: (provided) => ({ ...provided, fontSize: "12px" }),
                        placeholder: (provided) => ({ ...provided, fontSize: "12px" }),
                        singleValue: (provided) => ({ ...provided, fontSize: "12px" }),
                        menu: (provided) => ({ ...provided, zIndex: 9999 }),
                      }}
                    />
                    {errors.distinct_id && <span style={styles.error}>{errors.distinct_id}</span>}
                  </div>
                </div>

                {/* ROW 6: Township & City */}
                <div style={styles.row}>
                  {/* Township */}
                  <div style={styles.formGroup}>
                    <label style={styles.label}>Township <span style={{ color: "red" }}>*</span></label>
                    <Select
                      options={townships
                        .filter((t: any) => String(t.distinct_id) === String(form.distinct_id))
                        .map((t: any) => ({ value: t.id, label: t.name_en }))}
                      value={
                        townships.find((t: any) => String(t.id) === String(form.township_id))
                          ? {
                              value: form.township_id,
                              label: townships.find((t: any) => String(t.id) === String(form.township_id))?.name_en,
                            }
                          : null
                      }
                      onChange={(selected: any) =>
                        setForm({
                          ...form,
                          township_id: selected ? String(selected.value) : "",
                          city_id: "",
                        })
                      }
                      placeholder="Select Township"
                      isSearchable={true}
                      components={{ DropdownIndicator, IndicatorSeparator: null }}
                      styles={{
                        control: (provided) => ({
                          ...provided,
                          fontSize: "12px",
                          borderColor: errors.township_id ? "red" : "#ccc",
                        }),
                        option: (provided) => ({ ...provided, fontSize: "12px" }),
                        placeholder: (provided) => ({ ...provided, fontSize: "12px" }),
                        singleValue: (provided) => ({ ...provided, fontSize: "12px" }),
                        menu: (provided) => ({ ...provided, zIndex: 9999 }),
                      }}
                    />
                    {errors.township_id && <span style={styles.error}>{errors.township_id}</span>}
                  </div>

                  {/* City */}
                  <div style={styles.formGroup}>
                    <label style={styles.label}>City <span style={{ color: "red" }}>*</span></label>
                    <Select
                      options={cities
                        .filter((c: any) => String(c.township_id) === String(form.township_id))
                        .map((c: any) => ({ value: c.id, label: c.name_en }))}
                      value={
                        cities.find((c: any) => String(c.id) === String(form.city_id))
                          ? {
                              value: form.city_id,
                              label: cities.find((c: any) => String(c.id) === String(form.city_id))?.name_en,
                            }
                          : null
                      }
                      onChange={(selected: any) =>
                        setForm({
                          ...form,
                          city_id: selected ? String(selected.value) : "",
                        })
                      }
                      placeholder="Select City"
                      isSearchable={true}
                      components={{ DropdownIndicator, IndicatorSeparator: null }}
                      styles={{
                        control: (provided) => ({
                          ...provided,
                          fontSize: "12px",
                          borderColor: errors.city_id ? "red" : "#ccc",
                        }),
                        option: (provided) => ({ ...provided, fontSize: "12px" }),
                        placeholder: (provided) => ({ ...provided, fontSize: "12px" }),
                        singleValue: (provided) => ({ ...provided, fontSize: "12px" }),
                        menu: (provided) => ({ ...provided, zIndex: 9999 }),
                      }}
                    />
                    {errors.city_id && <span style={styles.error}>{errors.city_id}</span>}
                  </div>
                </div>

              {/* ROW 7: Latitude & Longitude */}
              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>Latitude <span style={{ color: "red" }}>*</span></label>
                  <input
                    type="number"
                    step="any"
                    value={form.latitude}
                    onChange={(e) => setForm({ ...form, latitude: e.target.value })}
                    style={{ ...styles.input, borderColor: errors.latitude ? "red" : "#ccc" }}
                  />
                  {errors.latitude && <span style={styles.error}>{errors.latitude}</span>}
                </div>

                <div style={styles.formGroup}>
                  <label style={styles.label}>Longitude <span style={{ color: "red" }}>*</span></label>
                  <input
                    type="number"
                    step="any"
                    value={form.longitude}
                    onChange={(e) => setForm({ ...form, longitude: e.target.value })}
                    style={{ ...styles.input, borderColor: errors.longitude ? "red" : "#ccc" }}
                  />
                  {errors.longitude && <span style={styles.error}>{errors.longitude}</span>}
                </div>
              </div>

              {/* ROW 8: Opening Hours & Phone Number */}
              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>Opening Hours <span style={{ color: "red" }}>*</span></label>
                  <input
                    value={form.opening_hours}
                    placeholder="e.g. 9:00 AM to 4:00 PM"
                    onChange={(e) => setForm({ ...form, opening_hours: e.target.value })}
                    style={{ ...styles.input, borderColor: errors.opening_hours ? "red" : "#ccc" }}
                  />
                  {errors.opening_hours && <span style={styles.error}>{errors.opening_hours}</span>}
                </div>

                <div style={styles.formGroup}>
                  <label style={styles.label}>Phone Number</label>
                  <input
                    value={form.phone_numbers}
                    onChange={(e) => setForm({ ...form, phone_numbers: e.target.value })}
                    style={styles.input}
                  />
                  {errors.phone_numbers && <span style={styles.error}>{errors.phone_numbers}</span>}
                </div>
              </div>

              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>Embed Map Src</label>
                  <input
                    value={form.embed_map_src}
                    onChange={(e) => setForm({ ...form, embed_map_src: e.target.value })}
                    style={styles.input}
                  />
                </div>

                <div style={styles.formGroup}>
                  <label style={styles.label}>Shared Map Url</label>
                  <input
                    value={form.shared_map_url}
                    onChange={(e) => setForm({ ...form, shared_map_url: e.target.value })}
                    style={styles.input}
                  />
                </div>
              </div>

              {/* STATUS */}
              <div style={styles.row}>
                <div style={styles.formGroup}>
                  <label style={styles.label}>Status <span style={{ color: "red" }}>*</span></label>
                  <select
                    value={form.status}
                    onChange={(e) => setForm({ ...form, status: e.target.value })}
                    style={{ ...styles.input, borderColor: errors.status ? "red" : "#ccc" }}
                  >
                    <option value="">Select Status</option>
                    {branchStatus.map((d: string, j: number) => (
                      <option key={j} value={d}>
                        {d.replace('_', ' ')}
                      </option>
                    ))}
                  </select>
                  {errors.status && <span style={styles.error}>{errors.status}</span>}
                </div>
              </div>

              <div style={{ display: "flex", gap: "12px", marginTop: "10px" }}>
                <button type="submit" style={styles.button}>
                  {editId ? "Update Branch/Service" : "Create Branch/Service"}
                </button>
                <button type="button" onClick={resetForm} style={{ ...styles.button, background: "#6b7280" }}>
                  Cancel
                </button>
              </div>
            </form>
          </div>
        )}

        {/* DETAIL MODAL */}
        {detailData && (
          <div style={styles.overlay}>
            <div style={styles.detailModal}>
              <h2 style={{ marginBottom: 20 }}>Branch / Service Detail</h2>

              <table style={{ width: "100%" }}>
                <tbody>
                  <tr>
                    <td><b>Department</b></td>
                    <td>
                      {departments.find(
                        (d: any) => d.id === detailData.department_id
                      )?.name_en || "-"}
                    </td>
                  </tr>

                  <tr>
                    <td><b>Type</b></td>
                    <td>{detailData.type || "-"}</td>
                  </tr>

                  <tr>
                    <td><b>Name (EN)</b></td>
                    <td>{detailData.name_en || "-"}</td>
                  </tr>

                  <tr>
                    <td><b>Name (MY)</b></td>
                    <td>{detailData.name_my || "-"}</td>
                  </tr>

                  <tr>
                    <td><b>Name (CH)</b></td>
                    <td>{detailData.name_ch || "-"}</td>
                  </tr>

                  <tr>
                    <td><b>Address (EN)</b></td>
                    <td>{detailData.address_en || "-"}</td>
                  </tr>

                  <tr>
                    <td><b>Address (MY)</b></td>
                    <td>{detailData.address_my || "-"}</td>
                  </tr>

                  <tr>
                    <td><b>Address (CH)</b></td>
                    <td>{detailData.address_ch || "-"}</td>
                  </tr>

                  <tr>
                    <td><b>Region / State</b></td>
                    <td>
                      {regions.find(
                        (r: any) => r.id === detailData.region_state_id
                      )?.name_en || "-"}
                    </td>
                  </tr>

                  <tr>
                    <td><b>District</b></td>
                    <td>
                      {districts.find(
                        (d: any) => d.id === detailData.distinct_id
                      )?.name_en || "-"}
                    </td>
                  </tr>

                  <tr>
                    <td><b>Township</b></td>
                    <td>
                      {townships.find(
                        (t: any) => t.id === detailData.township_id
                      )?.name_en || "-"}
                    </td>
                  </tr>

                  <tr>
                    <td><b>City</b></td>
                    <td>
                      {cities.find(
                        (c: any) => c.id === detailData.city_id
                      )?.name_en || "-"}
                    </td>
                  </tr>

                  <tr>
                    <td><b>Phone</b></td>
                    <td>{detailData.phone_numbers || "-"}</td>
                  </tr>

                  <tr>
                    <td><b>Latitude</b></td>
                    <td>{detailData.latitude || "-"}</td>
                  </tr>

                  <tr>
                    <td><b>Longitude</b></td>
                    <td>{detailData.longitude || "-"}</td>
                  </tr>

                  <tr>
                    <td><b>Opening Hours</b></td>
                    <td>
                      {typeof detailData.opening_hours === "object"
                        ? detailData.opening_hours
                        : detailData.opening_hours || "-"}
                    </td>
                  </tr>

                  <tr>
                    <td><b>Embed Map Src</b></td>
                    <td>{detailData.embed_map_src || "-"}</td>
                  </tr>

                 <tr>
                    <td><b>Shared Map Url</b></td>
                    <td>
                        {detailData.shared_map_url ? (
                            <a 
                                href={detailData.shared_map_url} 
                                target="_blank" 
                                rel="noopener noreferrer"
                                style={{ color: 'blue', textDecoration: 'underline' }}
                            >
                                {detailData.shared_map_url}
                            </a>
                        ) : (
                            "-"
                        )}
                    </td>
                </tr>

                  <tr>
                    <td><b>Status</b></td>
                    <td>{detailData.status || "-"}</td>
                  </tr>
                </tbody>
              </table>

              <div
                style={{
                  display: "flex",
                  justifyContent: "flex-end",
                  marginTop: 20,
                }}
              >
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

        {/* TABLE VIEW */}
        {permissions.read && (
          <div style={styles.tableCard}>
            {/* Search bar */}
            <div style={styles.tableToolbar}>
              <input
                type="text"
                placeholder="Search by branch,address..."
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
                      <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("name_en")}>
                        <span style={styles.headerContent}>Branch/Service{getSortIcon("name_en")}</span>
                      </th>
                      <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("address_en")}>
                        <span style={styles.headerContent}>Address{getSortIcon("address_en")}</span>
                      </th>
                      <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("type")}>
                        <span style={styles.headerContent}>Service Type{getSortIcon("type")}</span>
                      </th>
                      <th style={{ ...styles.tableHeader, ...styles.sortableHeader }} onClick={() => handleSort("status")}>
                        <span style={styles.headerContent}>Status{getSortIcon("status")}</span>
                      </th>
                      <th style={styles.tableHeader}>Action</th>
                    </tr>
                  </thead>
                  <tbody>
                    {paginatedData.map((item: BranchType, index: number) => (
                      <tr key={item.id}>
                        <td style={styles.tableCell}>{from + index}</td>
                        <td style={styles.tableCell}>{item.name_en || "-"}</td>
                        <td style={styles.tableCell}>{item.address_en || "-"}</td>
                        <td style={styles.tableCell}>{item.type || "-"}</td>
                        <td style={styles.tableCell}>{item.status}</td>
                        <td style={styles.tableCell}>
                          <div style={styles.actionWrapper}>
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
                            <button style={styles.deleteBtn} onClick={() => handleDeleteClick(item)}>Delete</button>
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
                      style={styles.pageBtn}
                      disabled={currentPage === 1}
                      onClick={() => setCurrentPage((prev) => prev - 1)}
                    >
                      Prev
                    </button>

                    <span style={styles.pageInfo}>
                      Page {currentPage} of {totalPages}
                    </span>

                    <button
                      style={styles.pageBtn}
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

const styles: Record<string, any> = {
  wrapper: { display: "flex", height: "100vh", overflow: "hidden", background: "#f1f5f9", fontFamily: "sans-serif" },
  page: { flex: 1, padding: "20px", height: "100vh", overflowY: "auto", boxSizing: "border-box" },
  title: { marginBottom: "15px", fontSize: "22px", fontWeight: "bold", color: "#1e293b" },
  card: { background: "#fff", padding: "15px", borderRadius: "12px", boxShadow: "0 2px 10px rgba(0,0,0,0.05)", marginBottom: "20px" },
  form: { display: "flex", flexDirection: "column", gap: "10px" },
  label: { fontWeight: "600", fontSize: "12px" },
  input: { padding: "8px 10px", border: "1px solid #cbd5e1", borderRadius: "6px", fontSize: "12px" },
  row: { display: "grid", gridTemplateColumns: "1fr 1fr", gap: "15px" },
  formGroup: { display: "flex", flexDirection: "column", gap: "6px" },
  error: { color: "red", fontSize: "12px", marginTop: "2px" },
  button: { padding: "8px 16px", background: "#2563eb", color: "#fff", border: "none", borderRadius: "6px", cursor: "pointer", fontWeight: "600", fontSize: "12px" },
  dropdownWrapper: { position: "relative" },
  dropdownSelector: { display: "flex", justifyContent: "space-between", alignItems: "center", minHeight: "38px", padding: "6px 12px", borderRadius: "6px", border: "1px solid #ccc", cursor: "pointer", background: "#fff" },
  tagContainer: { display: "flex", flexWrap: "wrap", gap: "6px" },
  tagBadge: { display: "inline-flex", alignItems: "center", gap: "4px", background: "#3b82f6", color: "#fff", padding: "2px 8px", borderRadius: "4px", fontSize: "13px" },
  tagRemoveBtn: { background: "none", border: "none", color: "#fff", cursor: "pointer", fontSize: "16px", padding: 0, marginLeft: "2px" },
  dropdownArrow: { fontSize: "10px", color: "#6b7280", transition: "transform 0.2s" },
  dropdownMenu: { position: "absolute", top: "100%", left: 0, right: 0, zIndex: 10, background: "#fff", border: "1px solid #ccc", borderRadius: "6px", marginTop: "4px", maxHeight: "200px", overflowY: "auto", boxShadow: "0 4px 6px rgba(0,0,0,0.05)" },
  dropdownItem: { display: "flex", alignItems: "center", gap: "8px", padding: "8px 12px", cursor: "pointer", fontSize: "14px", transition: "background 0.15s" },
  tableCard: { marginTop: "30px", background: "#fff", padding: "20px", borderRadius: "12px" },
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
  editBtn: { background: "orange", color: "#fff", border: "none", borderRadius: "4px",  padding: "4px 8px", marginRight: "5px", cursor: "pointer" },
  deleteBtn: { background: "red", color: "#fff", border: "none", borderRadius: "4px", padding: "4px 8px", cursor: "pointer" },
  pagination: { display: "flex", justifyContent: "center", alignItems: "center", gap: "10px", marginTop: "15px" },
  pageBtn:  { padding: "4px 8px", border: "none", borderRadius: "4px", cursor: "pointer", background: "#2563eb", color: "#fff", fontWeight: "600", fontSize: "12px" },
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
    padding: "30px",
    color: "#9ca3af",
    fontSize: "14px",
  },

  overlay: {
  position: "fixed",
  inset: 0,
  background: "rgba(0,0,0,0.45)",
  display: "flex",
  justifyContent: "center",
  alignItems: "center",
  zIndex: 999,
},

detailModal: {
  background: "#fff",
  width: "700px",
  maxHeight: "85vh",
  overflowY: "auto",
  borderRadius: "10px",
  padding: "24px",
},

detailBtn: {
  background: "#2563eb",
  color: "#fff",
  border: "none",
  borderRadius: "4px",
  padding: "4px 8px",
  cursor: "pointer",
  marginRight: "5px",
},

cancelBtn: {
  background: "#6b7280",
  color: "#fff",
  border: "none",
  borderRadius: "4px",
  padding: "4px 8px",
  cursor: "pointer",
},

};
import React, { useState } from "react";
import { useFormFields, useSubmitForm } from "../../Hooks/useLoanForm";
import Swal from "sweetalert2";

const FormRow = ({ label, required, children }) => (
  <div className="grid grid-cols-1 md:grid-cols-[280px_1fr] gap-2 md:gap-6 items-center py-1">
    <label className="text-sm font-bold text-gray-800 text-left md:pr-4">
      {label}
      {required && <span className="text-red-500 ml-1">*</span>}
    </label>
    <div className="w-full flex flex-col gap-1">{children}</div>
  </div>
);

const inputClass =
  "w-full h-11 px-4 text-sm bg-white border border-gray-200 rounded-3xl shadow-sm focus:outline-none focus:border-gray-400 transition";

export default function DynamicLoanForm({
  schemaId,
  lng = "en",
  onSuccessCallback,
}) {
  const {
    data: responseData,
    isLoading,
    isError,
  } = useFormFields(schemaId, lng);

  // Hook instance now controls the whole step sequence
  const submitMutation = useSubmitForm();

  const [formData, setFormData] = useState({
    full_name: "",
    phone: "",
    email: "",
    nrc_number: "",
    date_of_birth: "",
    gender: "male",
    dynamic_data: {},
  });

  const fields = responseData?.data || [];
  const formMeta = fields[0]?.form_schema || {};

  const handleDynamicInputChange = (key, value) => {
    setFormData((prev) => ({
      ...prev,
      dynamic_data: {
        ...prev.dynamic_data,
        [key]: value,
      },
    }));
  };

  const handleSubmit = async (e) => {
    e.preventDefault();

    const result = await Swal.fire({
      title: "Submit Application?",
      text: "Are you sure you want to submit this application?",
      icon: "question",
      showCancelButton: true,
      confirmButtonColor: "#800020",
      cancelButtonColor: "#6b7280",
      confirmButtonText: "Yes, Submit",
      cancelButtonText: "Cancel",
    });

    if (!result.isConfirmed) return;

    submitMutation.mutate(
      { schemaId, formData },
      {
        onSuccess: async (res) => {
          await Swal.fire({
            icon: "success",
            title: "Success!",
            text:
              formMeta.success_msg ||
              "Form and all documents submitted successfully!",
            confirmButtonColor: "#800020",
          });

          setFormData({
            full_name: "",
            phone: "",
            email: "",
            nrc_number: "",
            date_of_birth: "",
            gender: "",
            dynamic_data: {},
          });

          onSuccessCallback?.(res);
        },

        onError: (err) => {
          Swal.fire({
            icon: "error",
            title: "Submission Failed",
            text:
              err?.response?.data?.message ||
              "Something went wrong during submission.",
            confirmButtonColor: "#800020",
          });
        },
      },
    );
  };

  if (isLoading)
    return (
      <div className="text-center py-8 text-gray-500">
        Loading form fields...
      </div>
    );
  if (isError)
    return (
      <div className="text-center py-8 text-red-500">
        Failed to load form setup.
      </div>
    );

  const staticKeys = [
    "full_name",
    "name",
    "applicant_name",
    "phone",
    "applicant_phone",
    "phone_number",
    "email",
    "applicant_email",
    "nrc_number",
    "nrc",
    "date_of_birth",
    "dob",
    "applicant_dob",
    "gender",
    "sme_gender",
  ];

  // We can read the pending state cleanly straight out of the hook context now
  const isFormPending = submitMutation.isPending;

  return (
    <div className="bg-nude">
      <div className="cusContainer mx-auto p-4 md:px-30 my-4">
        <div className="mb-10 text-center">
          <h2 className="text-3xl font-bold text-gray-800 tracking-tight">
            {formMeta.form_title || "Loan Application Form"}
          </h2>
          {formMeta.form_description && (
            <p className="text-sm text-gray-500 mt-2 max-w-xl mx-auto">
              {formMeta.form_description}
            </p>
          )}
        </div>

        <form onSubmit={handleSubmit} className="space-y-4">
          {/* Static Core Front-end Fields */}
          <FormRow label="Full Name" required>
            <input
              type="text"
              required
              placeholder="Enter your full name"
              value={formData.full_name}
              disabled={isFormPending}
              onChange={(e) =>
                setFormData({ ...formData, full_name: e.target.value })
              }
              className={inputClass}
            />
          </FormRow>

          <FormRow label="Phone Number" required>
            <input
              type="text"
              required
              placeholder="Enter your phone number"
              value={formData.phone}
              disabled={isFormPending}
              onChange={(e) =>
                setFormData({ ...formData, phone: e.target.value })
              }
              className={inputClass}
            />
          </FormRow>

          <FormRow label="Email Address">
            <input
              type="email"
              placeholder="Enter your email address"
              value={formData.email}
              disabled={isFormPending}
              onChange={(e) =>
                setFormData({ ...formData, email: e.target.value })
              }
              className={inputClass}
            />
          </FormRow>

          <FormRow label="NRC Number">
            <input
              type="text"
              placeholder="Enter your NRC number"
              value={formData.nrc_number}
              disabled={isFormPending}
              onChange={(e) =>
                setFormData({ ...formData, nrc_number: e.target.value })
              }
              className={inputClass}
            />
          </FormRow>

          <FormRow label="Date of Birth" required>
            <input
              type="date"
              required
              max={new Date().toISOString().split("T")[0]}
              value={formData.date_of_birth}
              disabled={isFormPending}
              onChange={(e) =>
                setFormData({ ...formData, date_of_birth: e.target.value })
              }
              className={inputClass}
            />
          </FormRow>

          <FormRow label="Gender" required>
            <div className="flex items-center gap-6 h-11">
              <div className="flex items-center">
                <input
                  type="radio"
                  id="static_gender_male"
                  name="loan_form_gender"
                  disabled={isFormPending}
                  checked={formData.gender === "male"}
                  onChange={() => setFormData({ ...formData, gender: "male" })}
                  className="h-4 w-4 border-gray-300 text-[#800020] focus:ring-[#800020] cursor-pointer"
                />
                <label
                  htmlFor="static_gender_male"
                  className="ml-2 text-sm text-gray-700 font-medium cursor-pointer">
                  Male
                </label>
              </div>
              <div className="flex items-center">
                <input
                  type="radio"
                  id="static_gender_female"
                  name="loan_form_gender"
                  disabled={isFormPending}
                  checked={formData.gender === "female"}
                  onChange={() =>
                    setFormData({ ...formData, gender: "female" })
                  }
                  className="h-4 w-4 border-gray-300 text-[#800020] focus:ring-[#800020] cursor-pointer"
                />
                <label
                  htmlFor="static_gender_female"
                  className="ml-2 text-sm text-gray-700 font-medium cursor-pointer">
                  Female
                </label>
              </div>
            </div>
          </FormRow>

          {/* Dynamic API Rendered Fields */}
          {fields
            .filter(
              (field) =>
                field.is_visible !== false &&
                !staticKeys.includes(field.field_key),
            )
            .sort((a, b) => a.sort_order - b.sort_order)
            .map((field) => {
              const value = formData.dynamic_data[field.field_key];

              if (field.field_type === "file") {
                return (
                  <FormRow
                    key={field.id}
                    label={field.field_label}
                    required={field.is_required}>
                    <input
                      type="file"
                      required={field.is_required}
                      disabled={isFormPending}
                      onChange={(e) =>
                        handleDynamicInputChange(
                          field.field_key,
                          e.target.files[0],
                        )
                      }
                      className="w-full rounded-3xl text-sm text-gray-500 file:mr-4 file:py-2 file:px-4 file:rounded-3xl file:border-0 file:text-sm file:font-semibold file:bg-[#800020] file:text-white hover:file:bg-[#600018] cursor-pointer"
                    />
                    {field.field_hint && (
                      <span className="text-[11px] text-gray-400 pl-1">
                        {field.field_hint}
                      </span>
                    )}
                  </FormRow>
                );
              }
              if (
                field.field_type === "radio" &&
                Array.isArray(field.field_options)
              ) {
                return (
                  <FormRow
                    key={field.id}
                    label={field.field_label}
                    required={field.is_required}>
                    <div className="flex flex-wrap gap-4 py-2">
                      {field.field_options.map((option, idx) => {
                        // Supports string options or { label, value } object options
                        const optValue =
                          typeof option === "object" ? option.value : option;
                        const optLabel =
                          typeof option === "object" ? option.label : option;

                        return (
                          <label
                            key={idx}
                            className="flex items-center gap-2 cursor-pointer text-sm text-gray-700">
                            <input
                              type="radio"
                              name={field.field_key}
                              value={optValue}
                              checked={value === optValue}
                              disabled={isFormPending}
                              required={field.is_required && !value}
                              onChange={(e) =>
                                handleDynamicInputChange(
                                  field.field_key,
                                  e.target.value,
                                )
                              }
                              className="w-4 h-4 text-[#800020] focus:ring-[#800020] border-gray-300"
                            />
                            <span>{optLabel}</span>
                          </label>
                        );
                      })}
                    </div>
                    {field.field_hint && (
                      <span className="text-[11px] text-gray-400 pl-1">
                        {field.field_hint}
                      </span>
                    )}
                  </FormRow>
                );
              }

              if (
                field.field_type === "checkbox" &&
                Array.isArray(field.field_options)
              ) {
                const selectedOptions = Array.isArray(value) ? value : [];

                const handleCheckboxGroupChange = (option, checked) => {
                  let updatedOptions;
                  if (checked) {
                    updatedOptions = [...selectedOptions, option];
                  } else {
                    updatedOptions = selectedOptions.filter(
                      (item) => item !== option,
                    );
                  }
                  handleDynamicInputChange(field.field_key, updatedOptions);
                };

                return (
                  <FormRow
                    key={field.id}
                    label={field.field_label}
                    required={field.is_required}>
                    <div className="flex flex-wrap gap-4 items-center min-h-[44px]">
                      {field.field_options.map((option, idx) => (
                        <div key={idx} className="flex items-center">
                          <input
                            type="checkbox"
                            id={`${field.field_key}_${idx}`}
                            disabled={isFormPending}
                            checked={selectedOptions.includes(option)}
                            onChange={(e) =>
                              handleCheckboxGroupChange(
                                option,
                                e.target.checked,
                              )
                            }
                            className="h-4 w-4 rounded border-gray-300 text-[#800020] focus:ring-[#800020] cursor-pointer"
                          />
                          <label
                            htmlFor={`${field.field_key}_${idx}`}
                            className="ml-2 text-sm text-gray-700 cursor-pointer">
                            {option}
                          </label>
                        </div>
                      ))}
                    </div>
                    {field.field_hint && (
                      <span className="text-[11px] text-gray-400 pl-1">
                        {field.field_hint}
                      </span>
                    )}
                  </FormRow>
                );
              }

              if (field.field_type === "checkbox") {
                return (
                  <FormRow
                    key={field.id}
                    label={field.field_label}
                    required={field.is_required}>
                    <div className="flex items-center h-11">
                      <input
                        type="checkbox"
                        id={field.field_key}
                        disabled={isFormPending}
                        required={field.is_required}
                        checked={!!value}
                        onChange={(e) =>
                          handleDynamicInputChange(
                            field.field_key,
                            e.target.checked,
                          )
                        }
                        className="h-4 w-4 rounded border-gray-300 text-[#800020] focus:ring-[#800020] cursor-pointer"
                      />
                      {field.field_placeholder && (
                        <label
                          htmlFor={field.field_key}
                          className="ml-2 text-sm text-gray-600 cursor-pointer">
                          {field.field_placeholder}
                        </label>
                      )}
                    </div>
                    {field.field_hint && (
                      <span className="text-[11px] text-gray-400 pl-1">
                        {field.field_hint}
                      </span>
                    )}
                  </FormRow>
                );
              }
              if (
                field.field_type === "select" &&
                Array.isArray(field.field_options)
              ) {
                return (
                  <FormRow
                    key={field.id}
                    label={field.field_label}
                    required={field.is_required}>
                    <select
                      required={field.is_required}
                      disabled={isFormPending}
                      value={value || ""}
                      onChange={(e) =>
                        handleDynamicInputChange(
                          field.field_key,
                          e.target.value,
                        )
                      }
                      className={`${inputClass} cursor-pointer`}>
                      <option value="" disabled>
                        {field.field_placeholder || "Select an option"}
                      </option>
                      {field.field_options.map((option, idx) => {
                        const optValue =
                          typeof option === "object" ? option.value : option;
                        const optLabel =
                          typeof option === "object" ? option.label : option;

                        return (
                          <option key={idx} value={optValue}>
                            {optLabel}
                          </option>
                        );
                      })}
                    </select>
                    {field.field_hint && (
                      <span className="text-[11px] text-gray-400 pl-1">
                        {field.field_hint}
                      </span>
                    )}
                  </FormRow>
                );
              }

              if (field.field_type === "textarea") {
                return (
                  <FormRow
                    key={field.id}
                    label={field.field_label}
                    required={field.is_required}>
                    <textarea
                      rows={4}
                      placeholder={field.field_placeholder || ""}
                      required={field.is_required}
                      disabled={isFormPending}
                      value={value || ""}
                      onChange={(e) =>
                        handleDynamicInputChange(
                          field.field_key,
                          e.target.value,
                        )
                      }
                      className="w-full px-4 py-2.5 text-sm bg-white border border-gray-200 rounded-3xl shadow-sm focus:outline-none focus:border-gray-400 transition"
                    />
                    {field.field_hint && (
                      <span className="text-[11px] text-gray-400 pl-1">
                        {field.field_hint}
                      </span>
                    )}
                  </FormRow>
                );
              }

              return (
                <FormRow
                  key={field.id}
                  label={field.field_label}
                  required={field.is_required}>
                  <input
                    type={
                      field.field_type === "number"
                        ? "number"
                        : field.field_type === "password"
                          ? "password"
                          : "text"
                    }
                    placeholder={field.field_placeholder || ""}
                    required={field.is_required}
                    disabled={isFormPending}
                    value={value || ""}
                    onChange={(e) =>
                      handleDynamicInputChange(field.field_key, e.target.value)
                    }
                    className={inputClass}
                  />
                  {field.field_hint && (
                    <span className="text-[11px] text-gray-400 pl-1">
                      {field.field_hint}
                    </span>
                  )}
                </FormRow>
              );
            })}

          <div className="flex justify-center items-center pt-8">
            <button
              type="submit"
              disabled={isFormPending}
              className="w-fit h-11 bg-[#800020] text-white text-sm font-bold px-10 rounded-3xl hover:bg-[#600018] transition disabled:bg-gray-400 disabled:cursor-not-allowed shadow-sm">
              {submitMutation.isPending
                ? "Processing Application..."
                : "Submit Application"}
            </button>
          </div>
        </form>
      </div>
    </div>
  );
}

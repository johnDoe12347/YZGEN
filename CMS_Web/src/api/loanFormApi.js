// import { apiClient } from "./apiClient";

// export const loanFormApi = {
//   // 1. Fetch available form schemas
//   getFormSchemas: async (lng = "en") => {
//     const response = await apiClient.get("/formschema", { params: { lng } });
//     return response.data;
//   },

//   // 2. Fetch specific fields using a standard path parameters block
//   getFormFields: async (schemaId, lng = "en") => {
//     const response = await apiClient.get(
//       `/formfield/form_schema_id/${schemaId}`,
//       {
//         params: { lng },
//       },
//     );
//     return response.data;
//   },

//   // 3. Form payload submission handler
//   submitForm: async ({ schemaId, formData }) => {
//     // Look up fallback variations of form values safely from components
//     const findValue = (keysArray) => {
//       for (const k of keysArray) {
//         if (formData[k] !== undefined && formData[k] !== null) {
//           return formData[k];
//         }
//       }
//       return "";
//     };

//     // Extract values matching your specified core DB column rules
//     const corePayload = {
//       form_schema_id: Number(schemaId),
//       user_id: formData.user_id || null,
//       full_name: findValue(["full_name", "name", "applicant_name"]),
//       phone: findValue(["phone", "applicant_phone", "phone_number"]),
//       email: findValue(["email", "applicant_email"]) || null,
//       nrc_number: findValue(["nrc_number", "nrc"]) || null,
//       date_of_birth: findValue(["date_of_birth", "dob", "applicant_dob"]),
//       gender: findValue(["gender", "sme_gender"]),
//       status: "pending", // Fixed required default on frontend submission
//     };

//     // Build the dynamic_data object out of remaining fields
//     const coreKeysUsed = [
//       "full_name",
//       "name",
//       "applicant_name",
//       "phone",
//       "applicant_phone",
//       "phone_number",
//       "email",
//       "applicant_email",
//       "nrc_number",
//       "nrc",
//       "date_of_birth",
//       "dob",
//       "applicant_dob",
//       "gender",
//       "sme_gender",
//       "user_id",
//     ];

//     const structuredDynamicData = {};

//     // Capture user inputs from the separate sub-object block, or root extra fields
//     const sourceData = { ...(formData.dynamic_data || {}), ...formData };

//     Object.keys(sourceData).forEach((key) => {
//       if (!coreKeysUsed.includes(key) && key !== "dynamic_data") {
//         structuredDynamicData[key] = sourceData[key];
//       }
//     });

//     // Attach cleaner, finalized dynamic_data to payload block
//     const finalPayload = {
//       ...corePayload,
//       dynamic_data:
//         Object.keys(structuredDynamicData).length > 0
//           ? structuredDynamicData
//           : null,
//     };

//     // Execute POST request to matched routing path
//     const response = await apiClient.post("/formsubmission", finalPayload);

//     return response.data;
//   },
// };

import { apiClient } from "./apiClient";

export const loanFormApi = {
  // 1. Fetch available form schemas
  getFormSchemas: async (lng = "en") => {
    const response = await apiClient.get("/formschema", { params: { lng } });
    return response.data;
  },

  // 2. Fetch specific fields using a standard path parameters block
  getFormFields: async (schemaId, lng = "en") => {
    const response = await apiClient.get(
      `/formfield/form_schema_id/${schemaId}`,
      {
        params: { lng },
      },
    );
    return response.data;
  },

  // 3. Form payload submission handler
  submitForm: async ({ schemaId, formData }) => {
    // Capture user inputs from the separate sub-object block, or root extra fields
    const sourceData = { ...(formData.dynamic_data || {}), ...formData };

    // Look up fallback variations of form values safely from components using sourceData
    const findValue = (keysArray) => {
      for (const k of keysArray) {
        if (sourceData[k] !== undefined && sourceData[k] !== null) {
          return sourceData[k];
        }
      }
      return "";
    };

    // Extract values matching your specified core DB column rules
    const corePayload = {
      form_schema_id: Number(schemaId),
      user_id: formData.user_id || null,
      full_name: findValue(["full_name", "name", "applicant_name"]),
      phone: findValue(["phone", "applicant_phone", "phone_number"]),
      email: findValue(["email", "applicant_email"]) || null,
      nrc_number: findValue(["nrc_number", "nrc"]) || null,
      date_of_birth: findValue(["date_of_birth", "dob", "applicant_dob"]),
      gender: findValue(["gender", "sme_gender"]),
      status: "pending", // Fixed required default on frontend submission
    };

    // Build the dynamic_data object out of remaining fields
    const coreKeysUsed = [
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
      "user_id",
    ];

    const structuredDynamicData = {};

    Object.keys(sourceData).forEach((key) => {
      if (!coreKeysUsed.includes(key) && key !== "dynamic_data") {
        structuredDynamicData[key] = sourceData[key];
      }
    });

    // Attach cleaner, finalized dynamic_data to payload block
    const finalPayload = {
      ...corePayload,
      dynamic_data:
        Object.keys(structuredDynamicData).length > 0
          ? structuredDynamicData
          : null,
    };

    // Execute POST request to matched routing path
    const response = await apiClient.post("/formsubmission", finalPayload);

    return response.data;
  },
  uploadAttachment: async (attachmentFormData) => {
    const response = await apiClient.post(
      "/formsubmissionattachment",
      attachmentFormData,
      {
        headers: {
          "Content-Type": "multipart/form-data",
        },
      },
    );
    return response.data;
  },
};

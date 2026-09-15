import React, { useState } from "react";
import StartLoanSteps from "../Components/LoanForm/StartLoanSteps";
import DynamicLoanForm from "../Components/LoanForm/DynamicLoanForm";
import { useFormSchemas } from "../Hooks/useLoanForm";

const LoanFormSubmission = () => {
  const [selectedSchemaId, setSelectedSchemaId] = useState("");
  const { data: schemaResponse, isLoading } = useFormSchemas("en");
  const schemas = schemaResponse?.data || [];

  return (
    <>
      <StartLoanSteps />
      <div className="bg-nude pb-12">
        {/* Selection Control Container */}
        <div className="max-w-xl mx-auto px-6 pt-10">
          <label className="block font-bold text-[#0F2942] mb-2">
            Select Product Type
          </label>

          <select
            value={selectedSchemaId}
            onChange={(e) => setSelectedSchemaId(e.target.value)}
            className="w-full h-11 px-3 border border-gray-300 rounded-3xl bg-white focus:outline-none "
            disabled={isLoading}>
            <option value="">Choose a Loan Option</option>
            {schemas.map((schema) => (
              <option key={schema.id} value={schema.id}>
                {schema.product_type} ({schema.form_title})
              </option>
            ))}
          </select>
        </div>

        {/* Render form conditionally only when an option is selected */}
        {selectedSchemaId ? (
          <DynamicLoanForm schemaId={selectedSchemaId} lng="en" />
        ) : (
          <div className="text-center py-12 text-gray-400 text-sm">
            Please select a loan type above to view the application
            requirements.
          </div>
        )}
      </div>
    </>
  );
};

export default LoanFormSubmission;

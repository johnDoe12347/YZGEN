import React from "react";

// Mock data structured exactly like an API response payload
const MOCK_LOAN_STEPS = {
  title: "Start Your Loan!",
  steps: [
    {
      id: "step-1",
      iconSrc: "loanFormImg/Line.svg",
      iconAlt: "List icon",
      title: "Submit Loan Request Information",
    },
    {
      id: "step-2",
      iconSrc: "loanFormImg/Vector.svg",
      iconAlt: "Document with lock icon",
      title: "Attached Require Document",
    },
    {
      id: "step-3",
      iconSrc: "loanFormImg/Frame.svg",
      iconAlt: "Hand clicking icon",
      title: "Submit and Processing",
    },
  ],
};

export default function StartLoanSteps() {
  const { title, steps } = MOCK_LOAN_STEPS;

  return (
    <div className="bg-white py-12 px-4 sm:px-6 lg:px-8">
      <div className="cusContainer mx-auto text-center">
        {/* Main Heading */}
        <h2 className="text-2xl sm:text-3xl font-bold text-[#800020] mb-12 tracking-wide">
          {title}
        </h2>

        {/* Steps Grid */}
        <div className="grid grid-cols-1 md:grid-cols-3 items-center justify-center">
          {steps.map((step, index) => (
            <div
              key={step.id}
              className={`flex flex-col items-center justify-center px-6 py-4 relative
                ${
                  index !== steps.length - 1
                    ? "md:border-r-2 border-gray-300/80"
                    : ""
                }
              `}>
              {/* Icon Container */}
              <div className=" flex items-center justify-center mb-5">
                <img
                  src={step.iconSrc}
                  alt={step.iconAlt}
                  className="max-h-full max-w-full object-contain"
                />
              </div>

              {/* Step Description */}
              <p className=" font-bold text-[#0F2942]  leading-relaxed mx-auto">
                {step.title}
              </p>
            </div>
          ))}
        </div>
      </div>
    </div>
  );
}

import React from "react";
import RedButton from "./RedButton";
import { useNavigate } from "react-router-dom";

// Mock data for the 4 easy steps
const steps = [
  {
    stepNumber: 1,
    title: "Provide your Basic Details",
    description: "Provide your basic details to help us know you better.",
    icon: "/loanImg/loanStep1.svg",
  },
  {
    stepNumber: 2,
    title: "Check your Eligibility for the Loan",
    description: "Determine your eligibility to get a Business Loan.",
    icon: "/loanImg/loanStep2.svg",
  },
  {
    stepNumber: 3,
    title: "Submit required Documents",
    description: "Documents as residential proof, income & employment details.",
    icon: "/loanImg/loanStep3.svg",
  },
  {
    stepNumber: 4,
    title: "Profile Verification & Loan is Approved",
    description:
      "All your submitted documents are reviewed & validated by experts.",
    icon: "/loanImg/loanStep4.svg",
  },
];

export default function BusinessLoanSteps() {
  const navigate = useNavigate();
  return (
    <section className="bg-nude py-16 px-4 md:px-8 ">
      <div className="max-w-6xl mx-auto text-center">
        {/* Header Section */}
        <h2 className="text-3xl md:text-4xl lg:text-5xl font-bold text-gray-800 tracking-tight leading-tight">
          Get a Business loan in <br className="sm:hidden" /> 4 easy steps.
        </h2>
        <p className="mt-3 text-sm md:text-base text-gray-600 font-medium max-w-xl mx-auto">
          Start or Expand your Business with Arizona Bank's Exclusive Business
          Loans
        </p>

        {/* Steps Grid */}
        <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-6 mt-12 text-left">
          {steps.map((step) => (
            <div
              key={step.stepNumber}
              className="bg-white p-8 rounded-none shadow-sm flex flex-col justify-between border border-gray-100 transition-all duration-200 hover:shadow-md">
              <div>
                {/* Icon Container */}
                <img src={step.icon} alt="loan img" />
                {/* Step Indicator */}
                <span className="text-xs font-semibold uppercase tracking-wider text-[#800020]/80">
                  Step {step.stepNumber}
                </span>

                {/* Title */}
                <h3 className="text-lg font-bold text-gray-800 mt-3 mb-4 leading-snug min-h-[3.5rem]">
                  {step.title}
                </h3>

                {/* Description */}
                <p className="text-sm md:text-base text-gray-500 leading-relaxed">
                  {step.description}
                </p>
              </div>
            </div>
          ))}
        </div>

        {/* Action Button */}
        <div className="mt-12">
          <RedButton
            text="Apply Loan"
            onClick={() => {
              navigate("/loan-form");
            }}
          />
        </div>
      </div>
    </section>
  );
}

import React from "react";

// Mock array data for the 3 onboarding steps
const steps = [
  {
    stepNumber: 1,
    description:
      "Lorem ipsum dolor sit amet, consectetur adipiscing elit. Urna, tortor tempus.",
    icon: "/smartBankingImg/openingStep1.svg",
  },
  {
    stepNumber: 2,
    description:
      "Lorem ipsum dolor sit amet, consectetur adipiscing elit. Urna, tortor tempus.",
    icon: "/smartBankingImg/openingStep2.svg",
  },
  {
    stepNumber: 3,
    description:
      "Lorem ipsum dolor sit amet, consectetur adipiscing elit. Urna, tortor tempus.",
    icon: "/smartBankingImg/openingStep3.svg",
  },
];

export default function AccountOpeningSteps() {
  return (
    <section className="bg-nude py-16 px-4 md:px-8">
      <div className="cusContainer mx-auto">
        {/* Main Banner Container */}
        <div className="bg-[url('/internetBankingImg/orangeBg.svg')] bg-cover bg-center rounded-none px-6 md:px-12 text-center relative overflow-hidden">
          {/* Banner Main Title */}
          <h2 className="text-2xl md:text-3xl lg:text-3xl pt-20 font-bold text-white tracking-wide ">
            Open O Pay Wallet Account
          </h2>

          {/* Floating Cards Container Grid */}
          <div className="grid grid-cols-1 md:grid-cols-3 gap-6 max-w-5xl mx-auto mt-4 transform translate-y-6 relative z-20">
            {steps.map((step) => (
              <div
                key={step.stepNumber}
                className="bg-white rounded-none p-6 md:p-8 shadow-xl flex flex-col items-center justify-between text-center border border-gray-100 transition-transform duration-200 hover:-translate-y-1">
                <img src={step.icon} alt="opening step image" />
                {/* Step Subtitle Indicator */}
                <h3 className="text-sm font-bold text-[#1E293B] uppercase tracking-wider mb-3">
                  Step {step.stepNumber}
                </h3>

                {/* Description Wording */}
                <p className="text-xs text-gray-500 leading-relaxed max-w-[210px]">
                  {step.description}
                </p>
              </div>
            ))}
          </div>
        </div>
      </div>
    </section>
  );
}

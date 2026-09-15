import React from "react";
import { useNavigate } from "react-router-dom";
import RedButton from "../RedButton";

// Hardcoded fallback data to keep it from breaking if the post response is empty
const defaultSteps = [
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

const TemplateNo34 = ({ blockData, blockDataArray }) => {
  const navigate = useNavigate();

  // 1. Resolve active block object payload cleanly
  const activeBlock = blockData || (blockDataArray && blockDataArray[0]);
  if (!activeBlock) return null;

  // 2. Extract nested database posts array collections securely
  const postsData = activeBlock?.posts || [];

  // 3. Map display items to use database post payloads or fallback to defaults
  const displayItems =
    postsData.length > 0
      ? postsData.map((post, i) => ({
          id: post.id,
          stepNumber: i + 1,
          title: post.title,
          description: post.short_description || post.content,
          icon:
            post.featured_desktop_image ||
            post.featured_mobile_image ||
            `/loanImg/loanStep${(i % 4) + 1}.svg`,
          rawData: post,
        }))
      : defaultSteps;

  // 4. Parse the redirect location from your category configuration schema rules
  const exploreMoreRoute =
    activeBlock?.category?.show_more_label &&
    activeBlock.category.show_more_label !== "-"
      ? `/${activeBlock.category.show_more_label}`
      : "/loan-form";

  return (
    <section className="bg-nude py-16 px-4 md:px-8">
      <div className="max-w-6xl mx-auto text-center">
        {/* Header Section */}
        <h2
          className="text-3xl md:text-4xl lg:text-5xl font-bold text-gray-800 tracking-tight leading-tight"
          dangerouslySetInnerHTML={{
            __html:
              activeBlock?.category?.name ||
              'Get a Business loan in <br class="sm:hidden" /> 4 easy steps.',
          }}
        />
        <p
          className="mt-3 text-sm md:text-base text-gray-600 font-medium max-w-xl mx-auto dynamic-content"
          dangerouslySetInnerHTML={{
            __html:
              activeBlock?.category?.short_description ||
              "Start or Expand your Business with Arizona Bank's Exclusive Business Loans",
          }}
        />

        {/* Steps Grid — Exactly your original layout styling code */}
        <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-6 mt-12 text-left">
          {displayItems.map((step, i) => (
            <div
              key={step.id || step.stepNumber || i}
              onClick={() => {
                if (step.rawData) {
                  navigate(`/post-detail/${step.id}`, { state: step.rawData });
                }
              }}
              className="bg-white p-8 rounded-none shadow-sm flex flex-col justify-between border border-gray-100 transition-all duration-200 hover:shadow-md cursor-pointer">
              <div>
                {/* Icon Container */}
                <img src={step.icon} alt="loan img" />

                {/* Step Indicator */}
                <span className="text-xs font-semibold uppercase tracking-wider text-[#800020]/80">
                  Step {step.stepNumber}
                </span>

                {/* Title */}
                <h3
                  className="text-lg font-bold text-gray-800 mt-3 mb-4 leading-snug min-h-[3.5rem]"
                  dangerouslySetInnerHTML={{ __html: step.title }}
                />

                {/* Description */}
                <p
                  className="text-xs md:text-sm text-gray-500 leading-relaxed dynamic-content"
                  dangerouslySetInnerHTML={{ __html: step.description }}
                />
              </div>
            </div>
          ))}
        </div>

        {/* Action Button */}
        <div className="mt-12">
          <RedButton
            text="Apply Loan"
            onClick={() => {
              navigate(exploreMoreRoute, {
                state: { allData: activeBlock },
              });
            }}
          />
        </div>
      </div>
    </section>
  );
};

export default TemplateNo34;

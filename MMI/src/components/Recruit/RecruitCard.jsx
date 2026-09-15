import React from "react";
import { GoShareAndroid } from "react-icons/go";

export default function RecruitCard({ jobOpenings = [], onApplyClick }) {
  if (jobOpenings.length === 0) {
    return (
      <div className="text-center py-12 text-gray-400 font-medium">
        No active job openings available at this time.
      </div>
    );
  }

  return (
    <div className="cusContainer mx-auto flex flex-col gap-4">
      {jobOpenings.map((job, i) => {
        // --- DATA PARSING SYSTEM ---
        // Your sheet puts everything into job.Title (e.g., "Sale Account ManagerNomad • Yangon • Full-Time")
        const rawTitle = job.Title || "";

        let displayTitle = rawTitle;
        let displayMeta = "MMI Invest • Yangon • Full-Time";

        // Split by the bullet points if they exist in your string
        if (rawTitle.includes("•")) {
          // Finds where the company text begins right before the first bullet point
          // e.g., separates "Sale Account ManagerNomad" from " Yangon • Full-Time"
          const parts = rawTitle.split("•");

          // Fallback clean-up parsing: extract metadata strings cleanly
          displayMeta = rawTitle.substring(rawTitle.search(/[A-Za-z0-9]/));

          // Let's make it look pristine: If it contains "Nomad", split it nicely
          if (rawTitle.includes("Nomad")) {
            displayTitle = rawTitle.split("Nomad")[0].trim();
            displayMeta = "Nomad •" + rawTitle.split("Nomad")[1];
          } else {
            displayTitle = parts[0].trim();
            displayMeta = parts.slice(1).join(" • ").trim();
          }
        }
        const referenceValue = job.JobRef;
        return (
          <div
            key={referenceValue || i}
            className="bg-white border border-gray-100 rounded-lg py-12 px-8 flex flex-col sm:flex-row items-center justify-between hover:shadow-[0_4px_12px_rgba(0,0,0,0.08)] transition-shadow duration-200 gap-4">
            {/* Left Side: Icon & Dynamic Details */}
            <div className="flex items-center gap-5 w-full sm:w-auto">
              <div className="w-16 h-16 flex-shrink-0 relative flex items-center justify-center bg-purple-50 rounded-full">
                <img
                  src="/RecruitImg/job.svg"
                  alt="Job Icon"
                  className="w-8 h-8"
                />
              </div>

              <div className="text-left">
                <h3 className="text-[#1e2a4a] font-bold text-lg leading-snug精密">
                  {displayTitle}
                </h3>
                <p className="text-gray-400 text-sm mt-1 font-medium">
                  {displayMeta}
                </p>
                {referenceValue && (
                  <span className="text-[10px] font-mono bg-gray-50 border border-gray-100 px-2 py-0.5 rounded text-gray-400 mt-1 inline-block">
                    {referenceValue}
                  </span>
                )}
              </div>
            </div>

            {/* Right Side: Action Interfaces */}
            <div className="flex items-center gap-4 w-full sm:w-auto justify-end sm:border-none border-t border-gray-50 pt-3 sm:pt-0">
              <button className="text-gray-400 hover:text-purple-600 p-2 rounded-full transition-colors duration-150 focus:outline-none cursor-pointer">
                <GoShareAndroid className="text-3xl" />
              </button>

              <div className="hidden sm:block h-10 w-[1px] bg-gray-100"></div>

              <button
                className="bg-gradient-to-b from-purple-200 to-purple-300 text-white font-medium text-sm px-7 py-2.5 rounded hover:from-[#ab47bc] hover:to-[#8e24aa] active:scale-98 transition-all duration-150 tracking-wide cursor-pointer"
                onClick={() => onApplyClick && onApplyClick(job)}>
                View Details
              </button>
            </div>
          </div>
        );
      })}
    </div>
  );
}

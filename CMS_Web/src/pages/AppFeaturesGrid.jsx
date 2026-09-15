import React from "react";

// Feature array data to keep the layout DRY
const features = [
  {
    title: "Instant transactions",
    description:
      "Odio euismod lacinia at quis. Amet purus gravida quis blandit turpis.",
    // Lightning icon
    icon: "/smartBankingImg/badge.svg",
  },
  {
    title: "Saving accounts",
    description:
      "Odio euismod lacinia at quis. Amet purus gravida quis blandit turpis.",
    // Piggy bank/wallet icon
    icon: "/smartBankingImg/badge1.svg",
  },
  {
    title: "Mobile banking",
    description:
      "Odio euismod lacinia at quis. Amet purus gravida quis blandit turpis.",
    icon: "/smartBankingImg/badge2.svg",
  },
  {
    title: "Advanced statistics",
    description:
      "Odio euismod lacinia at quis. Amet purus gravida quis blandit turpis.",
    icon: "/smartBankingImg/badge3.svg",
  },
  {
    title: "Virtual cards",
    description:
      "Odio euismod lacinia at quis. Amet purus gravida quis blandit turpis.",
    icon: "/smartBankingImg/badge4.svg",
  },
  {
    title: "Contactless payments",
    description:
      "Odio euismod lacinia at quis. Amet purus gravida quis blandit turpis.",
    icon: "/smartBankingImg/badge5.svg",
  },
];

export default function AppFeaturesGrid() {
  return (
    <section className="bg-nude py-16 px-4 md:px-8 lg:px-16 ">
      <div className="cusContainer mx-auto grid grid-cols-1 lg:grid-cols-12 gap-12 lg:gap-8 items-center">
        {/* Left Side: Mockups Container */}
        <div className="lg:col-span-6 flex items-center justify-center relative min-h-[400px] sm:min-h-[500px]">
          {/* Mockup 1: Main Dashboard (Tilted Left) */}
          <img src="/smartBankingImg/mobileImg.svg" alt="" />
        </div>

        {/* Right Side: Header and Feature Grid */}
        <div className="lg:col-span-6 flex flex-col space-y-8">
          {/* Main Typography Header */}
          <div className="space-y-2">
            <h2 className="text-4xl sm:text-5xl font-extrabold text-zinc-900 tracking-tight leading-none">
              One app.
              <br />
              One banking.
            </h2>
          </div>

          {/* Feature Grid layout */}
          <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
            {features.map((item, idx) => (
              <div
                key={idx}
                className="bg-[#FFFDF6]/60 hover:bg-[#FFFDF6] p-5 rounded-2xl border border-orange-100/30 shadow-xs flex flex-col space-y-2.5 transition-all duration-300 hover:shadow-md group">
                {/* Micro Red Circular Icon Frame */}
                <img src={item.icon} alt="" className="w-10 h-10" />

                {/* Feature Title */}
                <h3 className="font-bold text-zinc-800 text-sm tracking-tight pt-1">
                  {item.title}
                </h3>

                {/* Description Body */}
                <p className="text-xs text-zinc-500 leading-relaxed font-light">
                  {item.description}
                </p>
              </div>
            ))}
          </div>
        </div>
      </div>
    </section>
  );
}

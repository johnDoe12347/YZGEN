import React from "react";

export default function AchievementTimeline() {
  const achievements = [
    {
      id: "#1",
      label: "Reward",
      title: "Odio euismod lacinia at quis.",
      desc: "Amet purus gravida quis blandit turpis.",
    },
    {
      id: "#2",
      label: "Reward",
      title: "Odio euismod lacinia at quis.",
      desc: "Amet purus gravida quis blandit turpis.",
    },
    {
      id: "#3",
      label: "Reward",
      title: "Odio euismod lacinia at quis.",
      desc: "Amet purus gravida quis blandit turpis.",
    },
    {
      id: "#4",
      label: "Reward",
      title: "Odio euismod lacinia at quis.",
      desc: "Amet purus gravida quis blandit turpis.",
    },
    {
      id: "#5",
      label: "Reward",
      title: "Odio euismod lacinia at quis.",
      desc: "Amet purus gravida quis blandit turpis.",
    },
    {
      id: "#6",
      label: " Reward",
      title: "Odio euismod lacinia at quis.",
      desc: "Amet purus gravida quis blandit turpis.",
    },
  ];

  // Helper arrays separating items dynamically into staggered rows
  const topRowItems = achievements.filter((_, idx) => idx % 2 === 0);
  const bottomRowItems = achievements.filter((_, idx) => idx % 2 !== 0);

  return (
    <section className="bg-nude py-20 px-4 select-none overflow-hidden min-h-screen flex items-center justify-center">
      <div className="max-w-6xl w-full flex flex-col items-center">
        {/* Decorative Top Identifier Accent */}
        <div className="w-12 h-[3px] bg-red-600 rounded-full mb-6"></div>

        {/* Brand Headings */}
        <h2 className="text-3xl md:text-4xl font-bold text-[#232536] text-center tracking-tight mb-2">
          MOB Bank Achievement
        </h2>
        <p className="text-2xl md:text-3xl font-bold text-[#232536] text-center tracking-tight mb-15 capitalize">
          pass through the year
        </p>

        {/* Timeline Core Grid Structure */}
        <div className="relative w-full flex flex-col items-center max-w-5xl">
          <div className="hidden md:flex flex-col w-full relative">
            {/* Top Row: Items 1, 3, 5 */}
            <div className="grid grid-cols-3 gap-8 w-full mb-12 relative z-10">
              {topRowItems.map((item) => (
                <div
                  key={item.id}
                  className="relative flex flex-col justify-end min-h-[160px]">
                  <TimelineCard item={item} />
                  <div className="absolute left-1/2 -bottom-12 w-[2px] bg-red-100 h-8 -translate-x-1/2"></div>
                </div>
              ))}
            </div>
            <div className="absolute left-0 right-12 top-1/2 -translate-y-1/2 h-[2px] bg-red-100 w-full">
              <span className="absolute -right-8 top-1/2 -translate-y-1/2 text-2xl">
                🏆
              </span>
            </div>

            {/* Bottom Row: Items 2, 4, 6 */}
            <div className="grid grid-cols-3 gap-8 w-full mt-12 relative z-10">
              {bottomRowItems.map((item) => (
                <div
                  key={item.id}
                  className="relative flex flex-col justify-start min-h-[160px]">
                  {/* Vertical connector line upward to central axis */}
                  <div className="absolute left-1/3 -top-12 w-[2px] bg-red-100 h-8 -translate-x-1/3"></div>
                  <TimelineCard item={item} />
                </div>
              ))}
            </div>
          </div>

          <div className="flex md:hidden flex-col gap-6 w-full">
            {achievements.map((item) => (
              <TimelineCard key={item.id} item={item} />
            ))}
            <div className="mt-4 text-3xl text-center">🏆</div>
          </div>
        </div>
      </div>
    </section>
  );
}

function TimelineCard({ item }) {
  return (
    <div className="bg-white rounded-xl border border-gray-100 shadow-sm p-6 md:p-8 text-left w-full transition-all duration-200 hover:shadow-md">
      <p className=" font-extrabold text-sm tracking-wide mb-3 block">
        <span className="text-red-100">{item.id}</span> {item.label}
      </p>
      <p className="text-gray-800 text-sm md:text-base leading-relaxed font-semibold">
        {item.title}
      </p>
      <p className="text-gray-500 text-xs md:text-sm leading-relaxed mt-1 font-normal">
        {item.desc}
      </p>
    </div>
  );
}

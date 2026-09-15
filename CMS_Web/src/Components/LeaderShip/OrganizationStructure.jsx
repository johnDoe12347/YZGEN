import React from "react";

// Mock Data structure representing the organization tree hierarchy layout
const structureData = {
  title: "ORGANIZATION STRUCTURE",
  subtitle: "Governance Committees",
  boardOfDirectors: { name: "Board of Director" },
  boardCommittees: {
    creditRisk: {
      name: "Board Credit & Risk Committee",
      managementCommittees: [
        {
          name: "Management Credit Committee",
          subCommittees: [{ name: "Head Office Credit Committee" }],
        },
        { name: "Management Risk Committee", subCommittees: [] },
      ],
    },
    auditCompliance: { name: "Board Audit & Compliance Committee" },
  },
  executiveBranch: {
    name: "Executive Committee",
    subCommittees: [
      { name: "IT Business Steering Committee" },
      { name: "Asset & Liability Committee" },
      { name: "Branch Opening Committee" },
    ],
  },
};

// Decorative Red Sparkle / Accent Ticks component above cards
const CardAccents = () => (
  <div className="absolute -top-3 -left-3 flex gap-0.5 pointer-events-none select-none">
    <div className="w-[2px] h-2.5 bg-[#6B001A] rotate-[-45deg] origin-bottom"></div>
    <div className="w-[2px] h-3 bg-[#6B001A] -translate-y-0.5"></div>
    <div className="w-[2px] h-2.5 bg-[#6B001A] rotate-[45deg] origin-bottom"></div>
  </div>
);

const OrgCard = ({ name, className = "" }) => (
  <div
    className={`relative bg-dark-red text-white font-semibold text-xs md:text-sm py-3 px-5 rounded-xl shadow-md min-w-[180px] md:min-w-[220px] max-w-[260px] text-center grid place-items-center transition-transform hover:scale-[1.02] ${className}`}>
    <CardAccents />
    <span>{name}</span>
  </div>
);

const OrganizationStructure = () => {
  return (
    <section className="bg-[#FFFDF6] py-16 px-4 relative overflow-hidden select-none">
      <div className="max-w-[1100px] mx-auto text-center">
        {/* Headings */}
        <h2 className="text-2xl font-extrabold text-gray-900 tracking-wide uppercase mb-1">
          {structureData.title}
        </h2>
        <p className="text-sm text-gray-600 font-medium mb-16">
          {structureData.subtitle}
        </p>

        {/* Tree Container Layout Area */}
        <div className="relative flex flex-col items-center w-full">
          {/* SVG Dotted Connectors Overlay Layout Background */}
          <svg
            className="absolute top-0 left-0 w-full h-full pointer-events-none hidden md:block"
            style={{ minHeight: "650px" }}>
            <g
              stroke="#9ca3af"
              strokeWidth="2"
              strokeDasharray="4 4"
              fill="none">
              {/* Main spine down from Board of Directors */}
              <path d="M 550,50 L 550,470" />

              {/* Left & Right branches from Board horizontal line */}
              <path d="M 280,140 L 820,140" />
              <path d="M 280,140 L 280,190" />
              <path d="M 820,140 L 820,190" />

              {/* Management loops split (Credit vs Risk) */}
              <path d="M 220,310 L 400,310" />
              <path d="M 220,310 L 220,345" />
              <path d="M 400,310 L 400,345" />

              {/* Head Office Credit Spine down line */}
              <path d="M 220,400 L 220,465" />

              {/* Executive Sub-committee lower horizontal branching group fork */}
              <path d="M 370,545 L 730,545" />
              <path d="M 370,545 L 370,580" />
              <path d="M 550,545 L 550,580" />
              <path d="M 730,545 L 730,580" />
            </g>
          </svg>

          {/* LEVEL 1: Board of Directors Node */}
          <div className="z-10 mb-20">
            <OrgCard name={structureData.boardOfDirectors.name} />
          </div>

          {/* LEVEL 2: Main Board Committees Split Row (Left, Center alignment spacer, Right) */}
          <div className="grid grid-cols-1 md:grid-cols-3 gap-8 md:gap-0 w-full items-start mb-12 z-10">
            {/* Left Column: Credit & Risk Framework */}
            <div className="flex flex-col items-center md:items-end md:pr-10">
              <OrgCard
                name={structureData.boardCommittees.creditRisk.name}
                className="bg-dark-red"
              />

              {/* Level 3 Left: Management Committees Inner Row Split */}
              <div className="flex gap-4 md:gap-8 mt-16 justify-end relative w-full max-w-[460px]">
                {/* Management Credit Column containing sub-nodes */}
                <div className="flex flex-col items-center">
                  <OrgCard
                    name={
                      structureData.boardCommittees.creditRisk
                        .managementCommittees[0].name
                    }
                  />

                  {/* Level 4 Left: Head Office Credit Committee */}
                  <div className="mt-12">
                    <OrgCard
                      name={
                        structureData.boardCommittees.creditRisk
                          .managementCommittees[0].subCommittees[0].name
                      }
                    />
                  </div>
                </div>

                {/* Management Risk Node Column */}
                <div className="flex flex-col items-center">
                  <OrgCard
                    name={
                      structureData.boardCommittees.creditRisk
                        .managementCommittees[1].name
                    }
                  />
                </div>
              </div>
            </div>

            {/* Center Spacer Column (Main spine flows through down to Executive node) */}
            <div className="hidden md:block h-10" />

            {/* Right Column: Audit & Compliance */}
            <div className="flex flex-col items-center md:items-start md:pl-10">
              <OrgCard
                name={structureData.boardCommittees.auditCompliance.name}
              />
            </div>
          </div>

          {/* LEVEL 3 Center: Executive Committee Alignment Area */}
          <div className="z-10 mt-6 md:mt-2 mb-16">
            <OrgCard name={structureData.executiveBranch.name} />
          </div>

          {/* LEVEL 4 Bottom Row: Executive Sub-Committees Trio Grid */}
          <div className="grid grid-cols-1 sm:grid-cols-3 gap-6 md:gap-12 w-full max-w-[900px] justify-items-center z-10">
            {structureData.executiveBranch.subCommittees.map((sub, index) => (
              <OrgCard key={index} name={sub.name} />
            ))}
          </div>
        </div>
      </div>
    </section>
  );
};

export default OrganizationStructure;

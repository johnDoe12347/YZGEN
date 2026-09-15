import React from "react";

const principlesData = [
  {
    title: "Client Understanding",
    text: "We listen, analyze, and tailor solutions that match business needs, industry cycles, and financial realities.",
    icon: (
      <svg
        className="w-5 h-5 text-gray-600"
        fill="none"
        stroke="currentColor"
        strokeWidth="2"
        viewBox="0 0 24 24">
        <path
          strokeLinecap="round"
          strokeLinejoin="round"
          d="M19 11H5m14 0a2 2 0 012 2v6a2 2 0 01-2 2H5a2 2 0 01-2-2v-6a2 2 0 012-2m14 0V9a2 2 0 00-2-2M5 11V9a2 2 0 012-2m0 0V5a2 2 0 012-2h6a2 2 0 012 2v2M7 7h10"
        />
      </svg>
    ),
    isActive: true, // Special styling for the top highlighted item
  },
  {
    title: "Responsible Banking",
    text: "We prioritize compliance, risk management, and transparency to safeguard clients, communities, and the financial system.",
    icon: (
      <svg
        className="w-5 h-5 text-gray-600"
        fill="none"
        stroke="currentColor"
        strokeWidth="2"
        viewBox="0 0 24 24">
        <path
          strokeLinecap="round"
          strokeLinejoin="round"
          d="M10 20l4-16m4 4l4 4-4 4M6 16l-4-4 4-4"
        />
      </svg>
    ),
  },
  {
    title: "Innovation with Purpose",
    text: "We prioritize compliance, risk management, and transparency to safeguard clients, communities, and the financial system.",
    icon: (
      <svg
        className="w-5 h-5 text-gray-600"
        fill="none"
        stroke="currentColor"
        strokeWidth="2"
        viewBox="0 0 24 24">
        <path
          strokeLinecap="round"
          strokeLinejoin="round"
          d="M13 10V3L4 14h7v7l9-11h-7z"
        />
      </svg>
    ),
  },
  {
    title: "Long-Term Partnership",
    text: "We engage with clients as trusted advisors, not just service providers, supporting them through opportunities and challenges.",
    icon: (
      <svg
        className="w-5 h-5 text-gray-600"
        fill="none"
        stroke="currentColor"
        strokeWidth="2"
        viewBox="0 0 24 24">
        <path
          strokeLinecap="round"
          strokeLinejoin="round"
          d="M17 20h5v-2a3 3 0 00-5.356-1.857M17 20H7m10 0v-2c0-.656-.126-1.283-.356-1.857M7 20H2v-2a3 3 0 015.356-1.857M7 20v-2c0-.656.126-1.283.356-1.857m0 0a5.002 5.002 0 019.288 0M15 7a3 3 0 11-6 0 3 3 0 016 0zm6 3a2 2 0 11-4 0 2 2 0 014 0zM7 10a2 2 0 11-4 0 2 2 0 014 0z"
        />
      </svg>
    ),
  },
  {
    title: "Operational Excellence",
    text: "We deliver consistent service quality through strong internal systems, digital infrastructure, and well-trained professionals.",
    icon: (
      <svg
        className="w-5 h-5 text-gray-600"
        fill="none"
        stroke="currentColor"
        strokeWidth="2"
        viewBox="0 0 24 24">
        <path
          strokeLinecap="round"
          strokeLinejoin="round"
          d="M9 12l2 2 4-4m5.618-4.016A11.955 11.955 0 0112 2.944a11.955 11.955 0 01-8.618 3.04A12.02 12.02 0 003 9c0 5.591 3.824 10.29 9 11.622 5.176-1.332 9-6.03 9-11.622 0-1.042-.133-2.052-.382-3.016z"
        />
      </svg>
    ),
  },
];

const OurApproach = () => {
  return (
    <section className="bg-nude py-16 px-6 md:px-12 lg:px-24">
      <div className="cusContainer mx-auto flex flex-col lg:flex-row items-start justify-between gap-12">
        {/* Left Side: Headings & Text Blocks */}
        <div className="flex-1 text-left max-w-xl">
          <h2 className="text-2xl md:text-3xl font-bold text-dark-red tracking-wide uppercase mb-6">
            OUR APPROACH TO BANKING
          </h2>
          <div className="space-y-6 text-gray-800 text-sm md:text-base leading-relaxed font-medium">
            <p>
              We deliver banking with a balance of innovation, prudence, and
              partnership. Our focus is to understand the financial ambitions of
              corporate clients, SMEs, and institutional partners, then design
              solutions that support their growth with stability and confidence.
            </p>
            <p>
              We combine strong governance, digital transformation, and
              personalized service to ensure every client receives efficient,
              secure, and forward-thinking financial support.
            </p>
          </div>
        </div>

        {/* Right Side: Principles Container Card */}
        <div className="flex-1 w-full bg-white rounded-3xl p-6 md:p-8 shadow-sm border border-gray-100">
          <h3 className="text-gray-700 font-bold text-sm mb-6 text-left">
            Key Principles of Our Approach
          </h3>

          {/* Vertical Rows Stack */}
          <div className="space-y-4">
            {principlesData.map((principle, i) => (
              <div
                key={i}
                className={`flex gap-4 p-4 rounded-xl items-start transition-all duration-300 hover:border hover:border-red-800 hover:shadow-md cursor-pointer shadow-[0px_0px_15px_rgba(0,0,0,0.1)]`}>
                {/* Fixed Icon Slate Container */}
                <div className="flex-shrink-0 w-10 h-10 rounded-lg bg-gray-200 flex items-center justify-center">
                  {principle.icon}
                </div>

                {/* Row Content */}
                <div className="text-left">
                  <h4 className="font-bold text-base text-red-900 mb-1">
                    {principle.title}
                  </h4>
                  <p className="text-gray-600 text-xs md:text-sm leading-normal">
                    {principle.text}
                  </p>
                </div>
              </div>
            ))}
          </div>
        </div>
      </div>
    </section>
  );
};

export default OurApproach;

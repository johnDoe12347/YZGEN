import React from "react";

export default function BankHistory() {
  return (
    <section className="py-16 px-4 sm:px-6 lg:px-8">
      <div className="cusContainer mx-auto px-10">
        <div className="text-center mb-16">
          <p className="text-3xl sm:text-[30px] font-bold text-[#1E293B] tracking-tight">
            MOB Bank History
          </p>
          <p className="mt-2 text-lg sm:text-xl font-bold text-[#334155]">
            A Trusted Banking Partner For Over 30 Years
          </p>
        </div>
        <div className="grid grid-cols-1 lg:grid-cols-12 gap-12 lg:gap-8 items-center">
          {/* LEFT SIDE: OVERLAPPING IMAGES FRAME */}
          <div className="col-span-1 lg:col-span-5 relative w-full max-w-md mx-auto h-[320px] sm:h-[360px]">
            {/* Top-Left Back Image */}
            <div className="absolute top-0 left-0 rounded-2xl overflow-hidden shadow-lg border border-gray-200/40">
              <img
                src="aboutImg/historyImg.png"
                alt="Office collaboration meeting"
                className="w-full h-full object-cover"
              />
            </div>

            {/* Bottom-Right Overlapping Front Image */}
            <div className="absolute bottom-0 sm:left-30 left-10 w-full  overflow-hidden ">
              <img
                src="aboutImg/historyImg1.png"
                alt="Team working with documents"
                className="w-full h-full object-cover"
              />
            </div>
          </div>

          {/* RIGHT SIDE: CORE TEXT CONTENT PANEL */}
          <div className="col-span-1 lg:col-span-7 space-y-8">
            {/* Lead Narrative Text Paragraph */}
            <p className="text-sm sm:text-base font-semibold text-gray-600 leading-relaxed max-w-2xl">
              For over 30 years, the bank has provided trusted and reliable
              banking services across Myanmar. With 48 branches nationwide, it
              offers comprehensive financial solutions while promoting financial
              inclusion and supporting the country's economic growth.
            </p>

            {/* The 2x2 Pillars Information Grid */}
            <div className="grid grid-cols-1 sm:grid-cols-2 gap-x-8 gap-y-6 pt-2">
              {/* Pillar 1 */}
              <div className="space-y-1.5">
                <h3 className="text-base font-extrabold text-gray-800 tracking-tight">
                  30 Years Of Excellence
                </h3>
                <p className="text-xs sm:text-sm font-medium text-gray-500 leading-relaxed">
                  Over 30 years of banking excellence and customer trust.
                </p>
              </div>

              {/* Pillar 2 */}
              <div className="space-y-1.5">
                <h3 className="text-base font-extrabold text-gray-800 tracking-tight">
                  Nationwide Presence
                </h3>
                <p className="text-xs sm:text-sm font-medium text-gray-500 leading-relaxed">
                  Serving customers through a network of 48 branches nationwide.
                </p>
              </div>

              {/* Pillar 3 */}
              <div className="space-y-1.5">
                <h3 className="text-base font-extrabold text-gray-800 tracking-tight">
                  Complete Financial Solutions
                </h3>
                <p className="text-xs sm:text-sm font-medium text-gray-500 leading-relaxed">
                  Providing deposits, loans, remittance, and foreign currency
                  services.
                </p>
              </div>

              {/* Pillar 4 */}
              <div className="space-y-1.5">
                <h3 className="text-base font-extrabold text-gray-800 tracking-tight">
                  Digital Banking Innovation
                </h3>
                <p className="text-xs sm:text-sm font-medium text-gray-500 leading-relaxed">
                  Delivering convenient and accessible banking experiences.
                </p>
              </div>
            </div>
          </div>
        </div>
      </div>
    </section>
  );
}

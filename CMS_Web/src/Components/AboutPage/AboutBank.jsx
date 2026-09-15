import React from "react";

const AboutBank = () => {
  return (
    <div className="flex  justify-start items-center h-screen cusContainer mx-auto px-5 py-12 md:py-24 gap-6 md:gap-0 bg-[url('aboutImg/city.png')] bg-cover bg-center bg-no-repeat">
      <div className="w-full md:w-[500px]">
        <p className="text-3xl font-black py-5 leading-tight text-gray-900">
          ABOUT <span className="text-[#6B001A]">MOB</span> <br /> BANK.
        </p>
        <p className="font-medium text-sm sm:text-base text-gray-800 leading-relaxed">
          Myanmar Oriental Bank Limited was incorporated as a private limited
          bank under the Financial Institutions of Myanmar Law and started its
          operations on 18th November 1993. Its founding members were prominent
          bankers retired from state-owned banks, family members holding most
          shares, their close friends, and relatives from the business circle.
        </p>
      </div>

      {/* Right Column Spacer (Matches the commented image space setup if you need to balance text layout) */}
      <div className="w-full md:w-1/2 hidden md:block" />
    </div>
  );
};

export default AboutBank;

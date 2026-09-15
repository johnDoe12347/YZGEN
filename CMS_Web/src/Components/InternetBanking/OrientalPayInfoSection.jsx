import React from "react";
// Importing standard icons from Font Awesome (fa) collection via react-icons
import { FaExchangeAlt, FaMobileAlt } from "react-icons/fa";

export default function OrientalPayInfoSection() {
  return (
    <div className="w-full  py-16 px-6 md:px-16 lg:px-24 flex flex-col md:flex-row items-center justify-center gap-12">
      {/* Left Column: Phone Mockup and Floating Cards */}
      <div className="md:ml-20 flex items-center justify-center  overflow-hidden max-w-[380px] h-[360px] md:h-[400px]">
        <img
          src="/smartBankingImg/orientalPay.svg"
          alt="Oriental Pay"
          className="translate-y-20"
        />
      </div>

      {/* Right Column: Text Content */}
      <div className="max-w-[380px]  cusContainer mx-auto text-center md:text-left">
        <h2 className="text-3xl md:text-4xl font-extrabold tracking-wide text-transparent bg-clip-text bg-gradient-to-r from-orange-500 to-red-600 mb-5">
          ORIENTAL PAY
        </h2>

        <p className="text-zinc-700 text-xs sm:text-sm leading-relaxed text-justify md:text-left font-normal opacity-90">
          Myanmar Oriental Bank Limited was incorporated as a private limited
          bank under the Financial Institutions of Myanmar Law and started its
          operations on 18th November 1993. Its founding members were prominent
          bankers retired from state-owned banks, family members holding the
          majority of shares, and their close friends and relatives from the
          business circle. Over the past 24 years, the bank has played an
          important role in the stability and success of domestic banking in
          Myanmar by contributing its efficient and reliable banking services
          and promoting financial intermediation in the country.
        </p>
      </div>
    </div>
  );
}

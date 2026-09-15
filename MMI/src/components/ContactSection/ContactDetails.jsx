
import React from "react";
import MiniHeader from "../../shared/MiniHeader";
import { IoPerson, IoTime } from "react-icons/io5";

export default function ContactDetails({
  miniTitle,
  mainTitle,
  phone,
  branch,
  address,
  mail,
  hours,
}) {
  const handleCall = (number) => {
    if (!number) return;
    window.location.href = `tel:${number.replace(/\s+/g, "")}`;
  };
  const displayMiniHeader = miniTitle?.Title || "MMI POS";
  const displayMainTitle = mainTitle?.Title || "Contact Details";
  const phoneNumber = phone?.Text || "+95 9 447937884";
  const branchName = branch?.Title || "Main Branch";
  const addressText =
    address?.Text ||
    "Tower C1, Room - 210, Shwe Hinthar Condo, Shwe Hinthar Street, Hlaing Township, Yangon, Myanmar.";
  const mailTitle = mail?.Title || "You Have a Question?";
  const email = mail?.Text || "customerservice@mminvest.net";
  const hourTitle = hours?.Title || "Opening Hours";
  const hourText = hours?.Text || "9:00 AM - 5:00 PM";

  return (
    <div className="bg-[url('AboutUsPageImg/bg.png')] bg-cover bg-center xl:py-16 py-10 px-5 sm:px-10 lg:px-0">
      <div className="cusContainer mx-auto relative z-10 w-full max-w-6xl">
        {/* Dynamic Section Title */}
        <h2 className="text-[#1e2a4a] text-2xl md:text-3xl font-bold text-center mb-12 tracking-tight">
          {displayMainTitle}
        </h2>

        {/* Cards Wrapper */}
        <div className="flex flex-col md:flex-row items-center md:items-stretch justify-center gap-6 md:gap-0 w-full">
          {/* LEFT CARD: Phone Number */}
          <div className="bg-gradient-to-b from-[#e19bf2] to-[#b357d4] text-white w-full max-w-[400px] p-8 flex flex-col items-center justify-center text-center shadow-md md:my-4  ">
            <div className="mb-4 text-[#1e2a4a]/90">
              <IoTime className="text-5xl" />
            </div>
            <h3 className="text-[#1e2a4a] font-bold text-xl mb-2">
              {phone?.Title || "Phone Number"}
            </h3>
            <p className="text-white font-extrabold text-lg sm:text-xl md:text-2xl tracking-wide mb-6 break-all">
              {phoneNumber}
            </p>
            <button
              onClick={() => handleCall(phoneNumber)}
              className="bg-[#1e2a4a] text-white text-sm font-semibold px-8 py-2.5 hover:bg-[#151f38] transition-colors shadow-sm cursor-pointer rounded-md">
              Call Us
            </button>
          </div>

          {/* MIDDLE CARD: Main Branch */}
          <div className="bg-[#1e2a4a] text-gray-300 w-full max-w-[400px] px-8 py-6 flex flex-col justify-center relative z-20 md:-translate-y-2 md:scale-105 shadow-xl ">
            <div className="space-y-4 text-sm">
              <h3 className="text-[#e19bf2] font-extrabold text-center text-lg lg:text-xl tracking-wide mb-2">
                {branchName}
              </h3>

              {/* Address Row */}
              <div className="border-b border-gray-300/20 pb-3">
                <span className="text-[#e19bf2] font-bold block mb-1 text-xs uppercase tracking-wider">
                  {address?.Title || "Address"}
                </span>
                <p className="leading-relaxed font-medium text-xs sm:text-sm">
                  {addressText}
                </p>
              </div>

              {/* Hours Row */}
              <div className="border-b border-gray-300/20 pb-3">
                <span className="text-[#e19bf2] font-bold block mb-1 text-xs uppercase tracking-wider">
                  {hourTitle}
                </span>
                <p className="font-medium text-xs sm:text-sm">{hourText}</p>
              </div>

              {/* Email Row */}
              <div className="pb-2">
                <span className="text-[#e19bf2] font-bold block mb-1 text-xs uppercase tracking-wider">
                  Mail :
                </span>
                <a
                  href={`mailto:${email}`}
                  className="hover:text-white transition-colors text-xs sm:text-sm font-medium break-all underline decoration-[#e19bf2]/50">
                  {email}
                </a>
              </div>
            </div>
          </div>

          {/* RIGHT CARD: Question Contact */}
          <div className="bg-gradient-to-b from-[#e19bf2] to-[#b357d4] text-white w-full max-w-[400px] p-8 flex flex-col items-center justify-center text-center shadow-md md:my-4 ">
            <div className="mb-4 text-[#1e2a4a]/90">
              <IoPerson className="text-5xl" />
            </div>
            <h3 className="text-[#1e2a4a] font-bold text-xl mb-2">
              {mailTitle}
            </h3>
            <p className="text-white font-extrabold text-base sm:text-lg md:text-xl tracking-wide mb-6 break-all">
              {email}
            </p>
            <a
              href="#get-in-touch"
              onClick={(e) => {
                e.preventDefault();
                document
                  .getElementById("get-in-touch")
                  ?.scrollIntoView({ behavior: "smooth" });
              }}
              className="bg-[#1e2a4a] text-white text-sm font-semibold px-8 py-2.5 hover:bg-[#151f38] transition-colors shadow-sm cursor-pointer inline-block rounded-md">
              Mail Us
            </a>
          </div>
        </div>
      </div>
    </div>
  );
}

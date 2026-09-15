import React, { useState } from "react";
import { IoIosArrowBack, IoIosArrowForward } from "react-icons/io";

// 1. Mock Data representing the correspondent banks across multiple pages
const MOCK_BANKS_DATA = [
  // Page 1 Data
  {
    id: 1,
    name: "DBS Bank Ltd",
    country: "Singapore",
    logo: "aboutImg/partnerLogo.svg",
  },
  {
    id: 2,
    name: "National Bank of ABU DHABI PJSC",
    country: "Singapore",
    logo: "aboutImg/partnerLogo1.svg",
  },
  {
    id: 3,
    name: "UOB Bank",
    country: "Singapore",
    logo: "aboutImg/partnerLogo1.svg",
  },
  {
    id: 4,
    name: "OCBC Bank",
    country: "Singapore",
    logo: "aboutImg/partnerLogo3.svg",
  },
  {
    id: 5,
    name: "CTBC Bank Co.,Ltd",
    country: "Singapore",
    logo: "aboutImg/partnerLogo4.svg",
  },
  {
    id: 6,
    name: "E.Sun Commercial Bank",
    country: "Singapore",
    logo: "aboutImg/partnerLogo5.svg",
  },
  {
    id: 7,
    name: "May Bank",
    country: "Malaysia",
    logo: "aboutImg/partnerLogo6.svg",
  },
  {
    id: 8,
    name: "Bank Al Habib Limited",
    country: "Malaysia",
    logo: "aboutImg/partnerLogo.svg",
  },

  // Page 2 Mock Data (Duplicate placeholders for testing pagination)
  {
    id: 9,
    name: "Standard Chartered",
    country: "Singapore",
    logo: "aboutImg/partnerLogo1.svg",
  },
  {
    id: 10,
    name: "CIMB Bank",
    country: "Malaysia",
    logo: "aboutImg/partnerLogo3.svg",
  },
  // ... feel free to add more items to fill up pages 3 through 10
];

export default function CorrespondentBanks() {
  const [currentPage, setCurrentPage] = useState(1);
  const itemsPerPage = 8;
  const totalPages = 10; // Hardcoded to 10 to match the UI design wireframe

  // Calculate indices for current page items
  const indexOfLastItem = currentPage * itemsPerPage;
  const indexOfFirstItem = indexOfLastItem - itemsPerPage;

  // Slice data if available, otherwise fallback to empty array or page 1 repeats
  const currentBanks =
    MOCK_BANKS_DATA.slice(indexOfFirstItem, indexOfLastItem).length > 0
      ? MOCK_BANKS_DATA.slice(indexOfFirstItem, indexOfLastItem)
      : MOCK_BANKS_DATA.slice(0, itemsPerPage); // Fallback loop just for demo visual stability

  // Pagination Handlers
  const handlePrev = () => {
    if (currentPage > 1) setCurrentPage(currentPage - 1);
  };

  const handleNext = () => {
    if (currentPage < totalPages) setCurrentPage(currentPage + 1);
  };

  return (
    <div className="w-full cusContainer mx-auto  py-12  s select-none">
      {/* Title */}
      <h2 className="text-center text-2xl font-bold tracking-wide text-black mb-10 uppercase">
        Our Correspondent Banks
      </h2>

      {/* Main Grid Wrapper with Side Arrows */}
      <div className="relative flex items-center justify-between gap-4">
        <button
          onClick={handlePrev}
          className="absolute -left-20 top-1/2 -translate-y-1/2 bg-dark-red text-white w-8 h-8 hidden lg:flex items-center justify-center rounded-sm hover:bg-red-100 transition-colors z-20"
          aria-label="Previous Slide">
          <IoIosArrowBack />
        </button>
        <button
          onClick={handleNext}
          className="absolute -right-20 top-1/2 -translate-y-1/2 bg-dark-red text-white w-8 h-8 hidden lg:flex items-center justify-center rounded-sm hover:bg-red-100 transition-colors z-20"
          aria-label="Next Slide">
          <IoIosArrowForward />
        </button>

        {/* Banks Grid (8 items: 4 columns, 2 rows) */}
        <div className="grid grid-cols-1 sm:grid-cols-2 md:grid-cols-4 gap-6 flex-1">
          {currentBanks.map((bank) => (
            <div
              key={bank.id}
              className="bg-white  rounded-xl p-6 shadow-[0_10px_30px_rgba(0,0,0,0.1)] flex flex-col items-center justify-between text-center min-h-[220px] transition-transform duration-200 hover:-translate-y-0.5 hover:shadow-md">
              {/* Logo Container */}
              <div className="h-20 flex items-center justify-center mb-4 w-full">
                <img
                  src={bank.logo}
                  alt={`${bank.name} logo`}
                  className="max-h-full max-w-[80%] object-contain filter contrast-125"
                  onError={(e) => {
                    // Fallback if clearbit logo fails
                    e.target.src =
                      "https://via.placeholder.com/150x60?text=BANK+LOGO";
                  }}
                />
              </div>

              {/* Bank Meta Info */}
              <div className="mt-auto">
                <h4 className="text-sm font-bold text-blue-900 leading-snug px-2 mb-2 line-clamp-2">
                  {bank.name}
                </h4>
                <p className="text-xs font-semibold text-blue-500 tracking-wider">
                  {bank.country}
                </p>
              </div>
            </div>
          ))}
        </div>
      </div>

      {/* --- Bottom Pagination Control Row --- */}
      <div className="mt-12 flex flex-col sm:flex-row items-center justify-between gap-4 border-t border-gray-100 pt-6">
        {/* Previous Button */}
        <button
          onClick={handlePrev}
          disabled={currentPage === 1}
          className="px-6 py-1.5 border border-red-800 text-red-800 font-medium text-sm rounded-md transition hover:bg-red-50 disabled:opacity-40 disabled:hover:bg-transparent">
          Previous
        </button>

        {/* Numeric Indicators (Matches structure: 1 2 3 ... 8 9 10) */}
        <div className="flex items-center gap-2 text-sm font-medium text-gray-500">
          <button
            onClick={() => setCurrentPage(1)}
            className={`w-7 h-7 rounded-md transition ${currentPage === 1 ? "bg-red-800 text-white" : "hover:bg-gray-100"}`}>
            1
          </button>
          <button
            onClick={() => setCurrentPage(2)}
            className={`w-7 h-7 rounded-md transition ${currentPage === 2 ? "bg-red-800 text-white" : "hover:bg-gray-100"}`}>
            2
          </button>
          <button
            onClick={() => setCurrentPage(3)}
            className={`w-7 h-7 rounded-md transition ${currentPage === 3 ? "bg-red-800 text-white" : "hover:bg-gray-100"}`}>
            3
          </button>

          <span className="px-1 text-gray-400">...</span>

          <button
            onClick={() => setCurrentPage(8)}
            className={`w-7 h-7 rounded-md transition ${currentPage === 8 ? "bg-red-800 text-white" : "hover:bg-gray-100"}`}>
            8
          </button>
          <button
            onClick={() => setCurrentPage(9)}
            className={`w-7 h-7 rounded-md transition ${currentPage === 9 ? "bg-red-800 text-white" : "hover:bg-gray-100"}`}>
            9
          </button>
          <button
            onClick={() => setCurrentPage(10)}
            className={`w-7 h-7 rounded-md transition ${currentPage === 10 ? "bg-red-800 text-white" : "hover:bg-gray-100"}`}>
            10
          </button>
        </div>

        {/* Next Button */}
        <button
          onClick={handleNext}
          disabled={currentPage === totalPages}
          className="px-6 py-1.5 border border-red-800 text-red-800 font-medium text-sm rounded-md transition hover:bg-red-50 disabled:opacity-40 disabled:hover:bg-transparent">
          Next
        </button>
      </div>
    </div>
  );
}

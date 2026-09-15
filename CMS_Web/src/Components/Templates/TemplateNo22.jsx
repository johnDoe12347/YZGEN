import React, { useState, useMemo } from "react";
import { IoIosArrowBack, IoIosArrowForward } from "react-icons/io";
import { motion } from "framer-motion";
import { fadeUp } from "../../animation";
import HeaderText from "../shares/HeaderText";

// 1. Mock Data representing the correspondent banks across multiple pages
const MOCK_BANKS_DATA = [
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
];

export default function TemplateNo22({ blockData }) {
  console.log(blockData, "templste 22");
  const allItems = useMemo(() => {
    if (blockData && blockData.posts && blockData.posts.length > 0) {
      return blockData.posts.map((block) => ({
        id: block.id,
        name: block.title,
        country: block.short_description || "Country",
        logo:
          block.featured_desktop_image ||
          block.featured_desktop_image_left ||
          block.featured_desktop_image_right ||
          "aboutImg/partnerLogo.svg",
      }));
    }
    return MOCK_BANKS_DATA;
  }, [blockData]);

  // 2. Pagination Configuration
  const [currentPage, setCurrentPage] = useState(1);
  const itemsPerPage = 8;

  // Dynamically calculate total pages based on array size (Minimum of 1 page)
  const totalPages = Math.max(1, Math.ceil(allItems.length / itemsPerPage));

  // 3. Slice the data for the active page view
  const currentBanks = useMemo(() => {
    const indexOfLastItem = currentPage * itemsPerPage;
    const indexOfFirstItem = indexOfLastItem - itemsPerPage;
    return allItems.slice(indexOfFirstItem, indexOfLastItem);
  }, [allItems, currentPage, itemsPerPage]);

  // 4. Navigation Handlers
  const handlePrev = () => {
    if (currentPage > 1) setCurrentPage((prev) => prev - 1);
  };

  const handleNext = () => {
    if (currentPage < totalPages) setCurrentPage((prev) => prev + 1);
  };

  // 5. Generate Dynamic Page Numbers Array
  const pageNumbers = Array.from({ length: totalPages }, (_, i) => i + 1);

  return (
    <div className="bg-nude">
      <div className="w-full cusContainer mx-auto 2xl:py-30 xl:py-24 lg:py-16 py-8 select-none">
        {/* Title */}
        <HeaderText text={blockData.title} className="text-center mb-10" />
        {/* <motion.h2
          variants={fadeUp(0.1)}
          initial="hidden"
          whileInView="show"
          className="text-center text-2xl font-bold tracking-wide text-black mb-10 uppercase"
          dangerouslySetInnerHTML={{ __html: blockData.title }}></motion.h2> */}

        {/* Main Grid Wrapper with Side Arrows */}
        <div className="relative flex items-center justify-between gap-4">
          <button
            onClick={handlePrev}
            disabled={currentPage === 1}
            className="absolute -left-20 top-1/2 -translate-y-1/2 bg-red-800 text-white w-8 h-8 hidden xl:flex items-center justify-center rounded-full hover:bg-red-700 transition-colors z-20 disabled:opacity-40"
            aria-label="Previous Slide">
            <IoIosArrowBack />
          </button>

          <button
            onClick={handleNext}
            disabled={currentPage === totalPages}
            className="absolute -right-20 top-1/2 -translate-y-1/2 bg-red-800 text-white w-8 h-8 hidden xl:flex items-center justify-center rounded-full   hover:bg-red-700 transition-colors z-20 disabled:opacity-40"
            aria-label="Next Slide">
            <IoIosArrowForward />
          </button>

          {/* Banks Grid */}
          <div className="grid grid-cols-1 sm:grid-cols-2 md:grid-cols-4 gap-6 flex-1">
            {currentBanks.map((bank, index) => (
              <motion.div
                variants={fadeUp(0.1 * index, bank.id)}
                initial="hidden"
                whileInView="show"
                key={bank.id}
                className="bg-white rounded-3xl p-6 shadow-[0_10px_30px_rgba(0,0,0,0.1)] flex flex-col items-center justify-between text-center min-h-[220px] transition-transform duration-200 hover:-translate-y-0.5 hover:shadow-md">
                {/* Logo Container */}
                <div className="h-20 flex items-center justify-center mb-4 w-full">
                  <img
                    src={bank.logo}
                    alt={`${bank.name} logo`}
                    className="max-h-full max-w-[80%] object-contain filter contrast-125"
                    onError={(e) => {
                      e.target.onerror = null;
                      e.target.src =
                        "https://via.placeholder.com/150x60?text=BANK+LOGO";
                    }}
                  />
                </div>

                {/* Bank Meta Info */}
                <div className="mt-auto">
                  <h4
                    className="text-sm md:text-lg font-bold text-blue-900 leading-snug px-2 mb-2 line-clamp-2"
                    dangerouslySetInnerHTML={{ __html: bank.name }}
                  />
                  <p className="text-sm font-semibold text-blue-500 tracking-wider">
                    {bank.country}
                  </p>
                </div>
              </motion.div>
            ))}
          </div>
        </div>
      </div>
    </div>
  );
}

import React, { useState, useMemo } from "react";
import { motion } from "framer-motion";
import { fadeUp } from "../animations";
import { useTranslation } from "react-i18next";
import { getDriveImageUrl } from "../constants/getDriveImageUrl";

const ITEMS_PER_PAGE = 8;

const BusinessCard = ({ mmBranchList = [] }) => {
  const { t } = useTranslation();
  const [currentPage, setCurrentPage] = useState(1);

  //  total pages
  const totalPages = Math.ceil(mmBranchList.length / ITEMS_PER_PAGE);

  // get current page data (cached)
  const currentItems = useMemo(() => {
    const start = (currentPage - 1) * ITEMS_PER_PAGE;
    return mmBranchList.slice(start, start + ITEMS_PER_PAGE);
  }, [mmBranchList, currentPage]);

  // handlers
  const goToPage = (page) => setCurrentPage(page);
  const nextPage = () =>
    setCurrentPage((prev) => Math.min(prev + 1, totalPages));
  const prevPage = () => setCurrentPage((prev) => Math.max(prev - 1, 1));

  return (
    <div className="w-full">
      {/* Cards */}
      <motion.div className="grid grid-cols-1 md:grid-cols-2 xl:grid-cols-4 gap-10 mt-10 px-20 pb-10">
        {currentItems.map((item, index) => (
          <motion.div
            key={item.id || index}
            variants={fadeUp(item.delay || 0.2)}
            initial="hidden"
            whileInView="show">
            <div className="group">
              <div className=" bg-white pt-10 pb-2 flex flex-col justify-center items-center rounded-t-lg overflow-hidden">
                <img
                  src="HomeImg/defaultImg.svg"
                  alt="MMI shops img"
                  className="w-20 object-contain group-hover:scale-110 transition-transform duration-300"
                />
              </div>
              <p className="text-slate-100 text-sm rounded-b-lg bg-gradient-to-r from-purple to-purple-100 w-full text-center py-1">
                {t(item.Categories)}
              </p>
              <p className="xl:text-[20px] text-xl pt-1 font-bold">
                {t(item.Title)}
              </p>
              <p className="text-gray-700 pt-1">{t(item.Text)}</p>
            </div>
          </motion.div>
        ))}
      </motion.div>

      {/* Pagination Controls */}
      {totalPages > 1 && (
        <div className="flex justify-center items-center gap-2 pb-10 flex-wrap">
          <button
            onClick={prevPage}
            disabled={currentPage === 1}
            className="px-3 py-1 border rounded disabled:opacity-50">
            Prev
          </button>

          {[...Array(totalPages)].map((_, i) => (
            <button
              key={i}
              onClick={() => goToPage(i + 1)}
              className={`px-3 py-1 border rounded ${
                currentPage === i + 1 ? "bg-purple text-white" : "bg-white"
              }`}>
              {i + 1}
            </button>
          ))}

          <button
            onClick={nextPage}
            disabled={currentPage === totalPages}
            className="px-3 py-1 border rounded disabled:opacity-50">
            Next
          </button>
        </div>
      )}
    </div>
  );
};

export default BusinessCard;

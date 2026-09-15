import React, { useState } from "react";
import {
  FaFacebookF,
  FaLinkedinIn,
  FaPinterest,
  FaTwitter,
  FaYoutube,
} from "react-icons/fa6";
import { IoLogoInstagram } from "react-icons/io";
import { IoArrowForwardSharp, IoArrowBackSharp } from "react-icons/io5"; // Added IoArrowBackSharp

// MOCK DATA (Ready to be replaced by API)
const ANNOUNCEMENTS_MOCK = [
  {
    id: 1,
    title: "How To Protect Your App With A Model Based On JSONDiff",
    badge: "MARKET",
    date: "27 AUGUST, 2026",
    readTime: "23 MINS",
    image: "announcement/announcement.png",
    excerpt:
      "Browned Butter And Brown Sugar Caramelly Goodness Crispy Edges Thick And Soft Centers And Melty Little Puddles Of Chocolate. Y First Favorite.",
  },
  {
    id: 2,
    title: "Beyond Algorithms: Skills Of Designers That AI Can't Replicate",
    badge: "CRYPTO",
    date: "27 AUGUST, 2026",
    readTime: "20 MINS",
    image: "announcement/announcement1.png",
    excerpt:
      "Browned Butter And Brown Sugar Caramelly Goodness Crispy Edges Thick And Soft Centers And Melty Little Puddles Of Chocolate. Y First Favorite.",
  },
  {
    id: 3,
    title: "A Comprehensive Checklist For Design Workshops",
    badge: "ECONOMY",
    date: "27 AUGUST, 2026",
    readTime: "23 MINS",
    image: "announcement/announcement2.png",
    excerpt:
      "Browned Butter And Brown Sugar Caramelly Goodness Crispy Edges Thick And Soft Centers And Melty Little Puddles Of Chocolate. Y First Favorite.",
  },
  {
    id: 4,
    title: "Overcoming The Challenges Of Creation For Informational Websites",
    badge: "NEWS",
    date: "27 AUGUST, 2026",
    readTime: "20 MINS",
    image: "announcement/announcement3.png",
    excerpt:
      "Browned Butter And Brown Sugar Caramelly Goodness Crispy Edges Thick And Soft Centers And Melty Little Puddles Of Chocolate. Y First Favorite.",
  },
  {
    id: 5,
    title: "A Comprehensive Checklist For Design Workshops 2",
    badge: "ECONOMY",
    date: "27 AUGUST, 2026",
    readTime: "23 MINS",
    image: "announcement/announcement.png",
    excerpt:
      "Browned Butter And Brown Sugar Caramelly Goodness Crispy Edges Thick And Soft Centers And Melty Little Puddles Of Chocolate. Y First Favorite.",
  },
  {
    id: 6,
    title: "Overcoming The Challenges Of Creation For Informational Websites 2",
    badge: "NEWS",
    date: "27 AUGUST, 2026",
    readTime: "20 MINS",
    image: "announcement/announcement2.png",
    excerpt:
      "Browned Butter And Brown Sugar Caramelly Goodness Crispy Edges Thick And Soft Centers And Melty Little Puddles Of Chocolate. Y First Favorite.",
  },
  {
    id: 7,
    title: "Building Scalable Design Systems with Tailwind CSS",
    badge: "TECH",
    date: "28 AUGUST, 2026",
    readTime: "15 MINS",
    image: "announcement/announcement3.png",
    excerpt:
      "Learn the best strategies to scale your application interfaces sustainably without bloating your production style bundles.",
  },
];

export default function TemplateNo16({
  dataBLockArray = [],
  itemsPerPage = 6,
}) {
  const hasRealData = dataBLockArray && dataBLockArray.length > 0;
  const rawDataList = hasRealData ? dataBLockArray : ANNOUNCEMENTS_MOCK;

  // 1. Pagination State
  const [currentPage, setCurrentPage] = useState(1);
  // 2. Calculations for slicing the array dynamically
  const totalItems = rawDataList.length;
  const totalPages = Math.ceil(totalItems / itemsPerPage);
  const indexOfLastItem = currentPage * itemsPerPage;
  const indexOfFirstItem = indexOfLastItem - itemsPerPage;

  // This is the active data block displayed on the screen grid
  const currentDisplayedData = rawDataList.slice(
    indexOfFirstItem,
    indexOfLastItem,
  );

  const title = hasRealData
    ? dataBLockArray[0]?.category?.name
    : "Announcements";

  const handlePageChange = (pageNumber) => {
    setCurrentPage(pageNumber);
    window.scrollTo({ top: 0, behavior: "smooth" });
  };

  return (
    <div className="cusContainer mx-auto px-4 py-10 text-slate-800 bg-white">
      {/* TWO-COLUMN LAYOUT */}
      <div className="grid grid-cols-1 lg:grid-cols-12 lg:gap-20 gap-10">
        {/* MAIN CONTENT: ANNOUNCEMENTS GRID (8 Columns) */}
        <div className="lg:col-span-12">
          {/* SECTION HEADER */}
          <div className="flex justify-between items-end border-b border-gray-100 pb-3 mb-8">
            <div>
              <h2
                className="text-xl font-bold text-dark-blue tracking-tight"
                dangerouslySetInnerHTML={{ __html: title }}></h2>
              <div className="w-8 h-0.5 bg-red-600 mt-1"></div>
            </div>
          </div>

          {/* GRID RENDER - maps through currentDisplayedData instead of data */}
          <div className="grid grid-cols-1 md:grid-cols-3 gap-x-6 gap-y-8">
            {currentDisplayedData.map((item) => (
              <article key={item.id} className="group flex flex-col space-y-3">
                {/* Image Container with Badge */}
                <div className="relative aspect-[16/10] w-full overflow-hidden rounded-md bg-gray-100">
                  <img
                    src={item.image}
                    alt={item.title}
                    className="w-full h-full object-cover transition-transform duration-300 group-hover:scale-105"
                  />
                  <span className="absolute top-3 left-3 text-[10px] font-bold text-white tracking-wider px-2 py-0.5 rounded shadow-sm bg-red-600">
                    {item.badge}
                  </span>
                </div>
                {/* Article Title */}
                <h3 className="text-base font-bold text-dark-blue leading-snug group-hover:text-red-600 transition-colors line-clamp-2 cursor-pointer">
                  {item.title}
                </h3>

                {/* Article Meta */}
                <div className="flex items-center space-x-4 text-[11px] font-medium text-gray-400">
                  <span className="flex items-center gap-1">
                    <svg
                      className="w-3.5 h-3.5"
                      fill="none"
                      stroke="currentColor"
                      strokeWidth="2"
                      viewBox="0 0 24 24">
                      <path
                        strokeLinecap="round"
                        strokeLinejoin="round"
                        d="M8 7V3m8 4V3m-9 8h10M5 21h14a2 2 0 002-2V7a2 2 0 00-2-2H5a2 2 0 00-2 2v12a2 2 0 002 2z"
                      />
                    </svg>
                    {item.date}
                  </span>
                  <span className="flex items-center gap-1">
                    <svg
                      className="w-3.5 h-3.5"
                      fill="none"
                      stroke="currentColor"
                      strokeWidth="2"
                      viewBox="0 0 24 24">
                      <path
                        strokeLinecap="round"
                        strokeLinejoin="round"
                        d="M12 8v4l3 3m6-3a9 9 0 11-18 0 9 9 0 0118 0z"
                      />
                    </svg>
                    {item.readTime}
                  </span>
                </div>

                {/* Article Excerpt */}
                <p className="text-sm text-gray-500 leading-relaxed line-clamp-3">
                  {item.excerpt}
                </p>
              </article>
            ))}
          </div>

          {/* DYNAMIC PAGINATION CONTROLS */}
          {totalPages > 1 && (
            <div className="flex justify-center items-center space-x-2 mt-12 pt-6 border-t border-gray-100">
              {/* Previous Button */}
              <button
                type="button"
                onClick={() => handlePageChange(currentPage - 1)}
                disabled={currentPage === 1}
                className="p-2 rounded-md border border-gray-200 text-gray-600 hover:bg-gray-50 disabled:opacity-40 disabled:hover:bg-white transition-all cursor-pointer disabled:cursor-not-allowed">
                <IoArrowBackSharp className="w-4 h-4" />
              </button>

              {/* Number Buttons Array */}
              {Array.from({ length: totalPages }, (_, index) => {
                const pageNum = index + 1;
                return (
                  <button
                    key={pageNum}
                    type="button"
                    onClick={() => handlePageChange(pageNum)}
                    className={`w-9 h-9 text-sm font-bold rounded-md transition-all cursor-pointer ${
                      currentPage === pageNum
                        ? "bg-red-600 text-white shadow-md shadow-red-600/20"
                        : "border border-gray-200 text-gray-600 hover:bg-gray-50"
                    }`}>
                    {pageNum}
                  </button>
                );
              })}

              {/* Next Button */}
              <button
                type="button"
                onClick={() => handlePageChange(currentPage + 1)}
                disabled={currentPage === totalPages}
                className="p-2 rounded-md border border-gray-200 text-gray-600 hover:bg-gray-50 disabled:opacity-40 disabled:hover:bg-white transition-all cursor-pointer disabled:cursor-not-allowed">
                <IoArrowForwardSharp className="w-4 h-4" />
              </button>
            </div>
          )}
        </div>
      </div>
    </div>
  );
}

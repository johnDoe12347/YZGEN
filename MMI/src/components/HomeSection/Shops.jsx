import React, { useState, useMemo, useEffect } from "react";
import { Link, useLocation } from "react-router-dom";
import BusinessCard from "../BusinessCard";
import { CiSearch } from "react-icons/ci";
import { IoIosArrowDown } from "react-icons/io";
import { useHomeData } from "../../store/useHomeData";
import { useShallow } from "zustand/react/shallow";

export default function Shops() {
  const location = useLocation();

  // 1. Grab shopList, fetch action, and loading state from the store
  const { storeShopList, fetchHomeData, isPageLoading } = useHomeData(
    useShallow((state) => ({
      storeShopList: state.business?.shopList || [],
      fetchHomeData: state.actions?.fetchHomeData,
      isPageLoading: state.isPageLoading,
    })),
  );

  // 2. Select data source: Navigation state first, fallback to store list
  const allShopsData = location.state?.allShops || storeShopList;

  const [searchQuery, setSearchQuery] = useState("");
  const [selectedCategory, setSelectedCategory] = useState("All");

  // 3. Fallback Fetch on Mount: Runs if we don't have location state or store data
  useEffect(() => {
    const currentLanguage = localStorage.getItem("i18nextLng") || "en"; // Or use your language context/state here

    if (
      !location.state?.allShops &&
      storeShopList.length === 0 &&
      fetchHomeData
    ) {
      fetchHomeData(currentLanguage);
    }
  }, [location.state, storeShopList, fetchHomeData]);

  // 4. Generate unique categories for the dropdown filter
  const categories = useMemo(() => {
    const unique = new Set(
      allShopsData.map((item) => item.Categories).filter(Boolean),
    );
    return ["All", ...Array.from(unique)];
  }, [allShopsData]);

  // 5. Filter dataset using text search & category dropdown
  const filteredShops = useMemo(() => {
    return allShopsData.filter((shop) => {
      const matchesCategory =
        selectedCategory === "All" || shop.Categories === selectedCategory;

      const cleanQuery = searchQuery.toLowerCase().trim();
      const matchesSearch =
        !cleanQuery ||
        shop.Title?.toLowerCase().includes(cleanQuery) ||
        shop.Text?.toLowerCase().includes(cleanQuery) ||
        shop.Categories?.toLowerCase().includes(cleanQuery);

      return matchesCategory && matchesSearch;
    });
  }, [allShopsData, searchQuery, selectedCategory]);

  return (
    <div className="bg-[#f4f7ff] min-h-screen py-12 px-4 sm:px-6 mt-10 md:mt-0 lg:px-8 font-sans">
      <div className="max-w-6xl mx-auto">
        {/* Page Title */}
        <h1 className="lg:text-3xl text-lg font-extrabold text-[#1e2a4a] text-center mb-8 tracking-tight">
          All Available Shops ({isPageLoading ? "..." : filteredShops.length})
        </h1>

        {/* CONTROLS CONTAINER: Search & Dropdown Filter */}
        <div className="bg-white p-6 rounded-xl shadow-sm border border-gray-100 mb-8">
          <div className="flex flex-col sm:flex-row items-center justify-center gap-4 max-w-2xl mx-auto">
            {/* Search Input Box */}
            <div className="relative flex-1 w-full">
              <span className="absolute inset-y-0 left-0 flex items-center pl-3 pointer-events-none text-gray-600">
                <CiSearch />
              </span>
              <input
                type="text"
                placeholder="Search shops..."
                value={searchQuery}
                onChange={(e) => setSearchQuery(e.target.value)}
                className="w-full bg-gray-50 border border-gray-200 rounded-lg pl-10 pr-10 py-2.5 text-sm outline-none focus:border-purple-400 focus:bg-white focus:ring-1 focus:ring-purple-400 transition-all text-gray-800"
              />
              {searchQuery && (
                <button
                  onClick={() => setSearchQuery("")}
                  className="absolute inset-y-0 right-0 flex items-center pr-3 text-gray-400 hover:text-gray-600">
                  <IoIosArrowDown />
                </button>
              )}
            </div>

            {/* Category Dropdown Menu Selector */}
            <div className="relative w-full sm:w-64">
              <select
                value={selectedCategory}
                onChange={(e) => setSelectedCategory(e.target.value)}
                className="w-full bg-gray-50 border border-gray-200 rounded-lg px-4 py-2.5 text-sm outline-none appearance-none focus:border-purple-400 focus:bg-white focus:ring-1 focus:ring-purple-400 transition-all font-medium text-gray-700 cursor-pointer">
                {categories.map((category) => (
                  <option
                    key={category}
                    value={category}
                    className="text-gray-800 font-sans">
                    {category === "All" ? "All Categories" : category}
                  </option>
                ))}
              </select>
              {/* Custom Dropdown Chevron Icon */}
              <div className="absolute inset-y-0 right-0 flex items-center pr-3 pointer-events-none text-gray-500">
                <svg
                  xmlns="http://www.w3.org/2000/svg"
                  fill="none"
                  viewBox="0 0 24 24"
                  strokeWidth={2.5}
                  stroke="currentColor"
                  className="w-4 h-4">
                  <path
                    strokeLinecap="round"
                    strokeLinejoin="round"
                    d="m19.5 8.25-7.5 7.5-7.5-7.5"
                  />
                </svg>
              </div>
            </div>
            <Link
              to="#"
              className="text-white px-8 py-2 font-semibold flex justify-center items-center rounded-lg bg-gradient-to-r from-purple to-purple-100 cursor-pointer">
              <p className="lg:text-[16px] text-[10px]">Near By</p>
            </Link>
          </div>
        </div>

        {/* CARDS INTERFACE */}
        {isPageLoading ? (
          <div className="text-center py-16">
            <div className="animate-spin rounded-full h-12 w-12 border-t-2 border-b-2 border-purple mx-auto mb-4"></div>
            <p className="text-gray-500 font-medium">Loading shop details...</p>
          </div>
        ) : filteredShops.length > 0 ? (
          <BusinessCard mmBranchList={filteredShops} showPagination={true} />
        ) : (
          <div className="text-center py-16 bg-white rounded-xl border border-gray-100 shadow-xs">
            <svg
              xmlns="http://www.w3.org/2000/svg"
              fill="none"
              viewBox="0 0 24 24"
              strokeWidth={1.5}
              stroke="currentColor"
              className="w-12 h-12 text-gray-300 mx-auto mb-3">
              <path
                strokeLinecap="round"
                strokeLinejoin="round"
                d="M13.5 21v-7.5a.75.75 0 0 1 .75-.75h3a.75.75 0 0 1 .75.75V21m-4.5 0H2.36m11.14 0H18m0 0h3.64m-1.39 0V9.349M3.75 21V9.349m0 0a3.001 3.001 0 0 0 3.75-.615A2.993 2.993 0 0 0 9.75 9.75c.896 0 1.7-.393 2.25-1.016a2.993 2.993 0 0 0 2.25 1.016c.896 0 1.7-.393 2.25-1.015a3.001 3.001 0 0 0 3.75.614m-16.5 0a3.004 3.004 0 0 1-.621-4.72l1.189-1.19A1.5 1.5 0 0 1 5.378 3h13.243a1.5 1.5 0 0 1 1.06.44l1.19 1.189a3 3 0 0 1-.621 4.72M6.75 18h3.75a.75.75 0 0 0 .75-.75V13.5a.75.75 0 0 0-.75-.75H6.75a.75.75 0 0 0-.75.75v3.75c0 .414.336.75.75.75Z"
              />
            </svg>
            <p className="text-gray-500 font-medium">
              No shops found matching your filter criteria.
            </p>
            <button
              onClick={() => {
                setSearchQuery("");
                setSelectedCategory("All");
              }}
              className="mt-4 text-sm text-purple-600 hover:underline font-semibold cursor-pointer">
              Reset Filters
            </button>
          </div>
        )}
      </div>
    </div>
  );
}

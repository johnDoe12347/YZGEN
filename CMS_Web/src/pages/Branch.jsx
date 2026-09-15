import React, { useState, useMemo, useEffect } from "react";
import { FaSearch } from "react-icons/fa";
import { FaChevronDown, FaChevronLeft, FaChevronRight } from "react-icons/fa6";
import { IoLocationOutline } from "react-icons/io5";
import { PiArrowSquareOutBold } from "react-icons/pi";
import { useBranches } from "../Hooks/useBranches";
import Loading from "../Loading";
import { config } from "../../env.config";
const google_map_src_default_url = config.VITE_GOOGLE_MAP_DEFAULT_URLS || {};
export default function Branch() {
  const [dropdownOpen, setDropdownOpen] = useState(false);
  const [searchParam, setSearchParam] = useState("");
  const [searchInput, setSearchInput] = useState("");
  const [selectedRegion, setSelectedRegion] = useState("");
  const [selectedTownship, setSelectedTownship] = useState("");
  const [filterType, setFilterType] = useState("All");
  const [currentPage, setCurrentPage] = useState(1);
  const { data: branches = [], isLoading, error } = useBranches();
  const regionsList = useMemo(() => {
    const uniqueRegions = new Set(
      branches.map((b) => b.region_state_name).filter(Boolean),
    );
    return Array.from(uniqueRegions);
  }, [branches]);

  const townshipsList = useMemo(() => {
    const uniqueTownships = new Set(
      branches
        .filter(
          (b) => !selectedRegion || b.region_state_name === selectedRegion,
        )
        .map((b) => b.township_name)
        .filter(Boolean),
    );
    return Array.from(uniqueTownships);
  }, [branches, selectedRegion]);
  const categoriesList = useMemo(() => {
    const uniqueTypes = new Set(branches.map((b) => b.type).filter(Boolean));
    return Array.from(uniqueTypes);
  }, [branches]);

  const filteredBranches = useMemo(() => {
    return branches.filter((branch) => {
      const matchesRegion =
        !selectedRegion || branch.region_state_name === selectedRegion;
      const matchesTownship =
        !selectedTownship || branch.township_name === selectedTownship;
      const matchesType = filterType === "All" || branch.type === filterType;

      // Matches input text string against branch name or address lines
      const matchesName =
        !searchParam ||
        branch.name?.toLowerCase().includes(searchParam.toLowerCase()) ||
        branch.address?.toLowerCase().includes(searchParam.toLowerCase());

      return matchesRegion && matchesTownship && matchesType && matchesName;
    });
  }, [branches, selectedRegion, selectedTownship, filterType, searchParam]);

  // Auto reset pagination tracking back to page 1 if any filter criteria changes
  useEffect(() => {
    setCurrentPage(1);
  }, [searchParam, selectedRegion, selectedTownship, filterType]);

  // --- PAGINATION SPLICE SLICE ---
  const itemsPerPage = 5;
  const totalPages = Math.ceil(filteredBranches.length / itemsPerPage);
  const paginatedItems = useMemo(() => {
    const start = (currentPage - 1) * itemsPerPage;
    return filteredBranches.slice(start, start + itemsPerPage);
  }, [filteredBranches, currentPage]);

  const handleSearchSubmit = (e) => {
    e.preventDefault();
    setSearchParam(searchInput);
  };

  const handleGetDirection = (mapUrl) => {
    const targetUrl = mapUrl
      ? mapUrl
      : google_map_src_default_url.shared_map_url;
    if (targetUrl) {
      window.open(targetUrl, "_blank", "noopener,noreferrer");
    }
  };

  if (isLoading) {
    return <Loading />;
  }

  if (error) {
    return (
      <div className="min-h-screen flex items-center justify-center bg-[#FDFBF2] text-sm text-red-500 font-semibold">
        Error loading branches: {error.message}
      </div>
    );
  }

  return (
    <div className="min-h-screen bg-nude py-8 px-4 md:px-8 antialiased text-gray-800">
      <header className="text-center max-w-2xl mx-auto mb-8">
        <h1 className="xl:text-3xl lg:text-2xl text-xl font-extrabold text-slate-900 tracking-tight flex items-center justify-center gap-2">
          Search
          <span className="text-dark-red pt-2">
            Branch/ATM
            <img src="branchLine.svg" alt="branch img " className="w-50" />
          </span>
        </h1>
        <p className="text-sm lg:text-lg md:text-base text-gray-400 mt-3 font-medium">
          Find bank resources easily across Myanmar.
        </p>
      </header>

      {/* --- FORM BAR INPUT --- */}
      <form
        onSubmit={handleSearchSubmit}
        className="max-w-5xl mx-auto mb-12 bg-white p-4 rounded-3xl shadow-sm border border-gray-100 flex flex-col lg:flex-row gap-3 items-center">
        <div className="grid grid-cols-1 md:grid-cols-3 flex-grow gap-3 w-full">
          {/* Region Dropdown */}
          <div className="relative flex items-center border border-gray-200 rounded-3xl px-3 py-2.5 bg-white">
            <IoLocationOutline className="text-gray-400 w-4 h-4 mr-2" />
            <select
              value={selectedRegion}
              onChange={(e) => {
                setSelectedRegion(e.target.value);
                setSelectedTownship("");
              }}
              className="w-full bg-transparent text-xs md:text-sm lg:text-base font-medium text-gray-600 focus:outline-none appearance-none cursor-pointer">
              <option value="">Region</option>
              {regionsList.map((r) => (
                <option key={r} value={r}>
                  {r}
                </option>
              ))}
            </select>
            <FaChevronDown className="text-gray-400 w-3 h-3 absolute right-3 pointer-events-none" />
          </div>

          {/* Township Dropdown */}
          <div className="relative flex items-center border border-gray-200 rounded-3xl px-3 py-2.5 bg-white">
            <IoLocationOutline className="text-gray-400 w-4 h-4 mr-2" />
            <select
              value={selectedTownship}
              onChange={(e) => setSelectedTownship(e.target.value)}
              className="w-full bg-transparent text-xs md:text-sm lg:text-base  font-medium text-gray-600 focus:outline-none appearance-none cursor-pointer"
              disabled={townshipsList.length === 0}>
              <option value="">Township</option>
              {townshipsList.map((t) => (
                <option key={t} value={t}>
                  {t}
                </option>
              ))}
            </select>
            <FaChevronDown className="text-gray-400 w-3 h-3 absolute right-3 pointer-events-none" />
          </div>

          {/* Text Input Search Field */}
          <div className="flex items-center border border-gray-200 rounded-3xl px-3 py-2.5 bg-white ">
            <FaSearch className="text-gray-400 w-3.5 h-3.5 mr-2" />
            <input
              type="text"
              placeholder="Branch/ATM Name"
              value={searchInput}
              onChange={(e) => setSearchInput(e.target.value)}
              className="w-full text-xs md:text-sm lg:text-base font-medium text-gray-700 focus:outline-none placeholder-gray-400"
            />
          </div>
        </div>

        <button
          type="submit"
          className="w-full lg:w-auto bg-dark-red hover:bg-white hover:text-dark-red border hover:border-dark-red cursor-pointer text-white text-xs md:text-sm lg:text-base font-bold px-8 py-2.5 rounded-3xl transition-colors tracking-wide">
          Search
        </button>
      </form>

      {/* --- RESULTS AREA FEED --- */}
      <main className="cusContainer mx-auto bg-white rounded-3xl shadow-sm border border-gray-100 p-6 md:p-10">
        <div className="flex justify-between items-center border-b border-gray-100 pb-4 mb-6">
          <div>
            <h2 className=" font-bold text-slate-900 text-sm md:text-base lg:text-lg tracking-tight">
              MOB Branch/ATM
            </h2>
            <p className="text-xs text-gray-400 font-medium mt-0.5">
              Showing {filteredBranches.length} results
            </p>
          </div>

          <div className="relative inline-block text-left">
            {/* Trigger Button */}
            <button
              type="button"
              onClick={() => setDropdownOpen((prev) => !prev)}
              className="flex items-center gap-1 hover:opacity-80 cursor-pointer text-xs lg:text-sm font-bold text-gray-800 uppercase tracking-wide">
              {/* Display the active filter choice value */}
              {filterType}
              {/* Reusing your dropdown indicator arrow layout */}
              <FaChevronDown
                className="w-2.5 h-2.5 text-gray-800 transition-transform duration-200"
                style={{ transform: dropdownOpen ? "rotate(180deg)" : "none" }}
              />
            </button>

            {/* Custom Dropdown Portal Menu */}
            {dropdownOpen && (
              <div className="absolute right-0 top-full mt-2 bg-white rounded-xl shadow-xl overflow-hidden z-50 w-44 border border-gray-100 text-left">
                {/* 1. Static Base Baseline Option */}
                <div
                  className={`px-4 py-2.5 text-sm md:text-base lg:text-lg font-medium cursor-pointer transition-colors ${
                    filterType === "All"
                      ? "bg-[#6B001A] text-white"
                      : "text-gray-800 hover:bg-[#6B001A] hover:text-white"
                  }`}
                  onClick={() => {
                    setFilterType("All");
                    setDropdownOpen(false);
                  }}>
                  All
                </div>

                {/* 2. Dynamically Mapped Options list */}
                {categoriesList.map((type) => (
                  <div
                    key={type}
                    className={`px-4 py-2.5 text-xs md:text-sm lg:text-base font-medium cursor-pointer transition-colors capitalize ${
                      filterType === type
                        ? "bg-[#6B001A] text-white"
                        : "text-gray-800 hover:bg-[#6B001A] hover:text-white"
                    }`}
                    onClick={() => {
                      setFilterType(type);
                      setDropdownOpen(false);
                    }}>
                    {type}
                  </div>
                ))}
              </div>
            )}
          </div>
        </div>

        <div className="space-y-3">
          {paginatedItems.length === 0 ? (
            <div className="text-center py-12 text-sm font-medium text-gray-400 border border-dashed border-gray-100 rounded-lg">
              No matching branch points available.
            </div>
          ) : (
            paginatedItems.map((branch) => (
              <div
                key={branch.id}
                className="border border-gray-100 hover:border-gray-200 rounded-lg p-5 flex flex-col md:flex-row justify-between items-start md:items-center gap-4 transition-all hover:shadow-sm">
                <div className="space-y-1.5 flex-grow">
                  <div className="flex items-center gap-2">
                    <h4 className="font-bold text-sm md:text-base text-slate-900">
                      {branch.name}
                    </h4>
                    <span className="text-xs md:text-sm lg:text-base px-2 py-0.5 rounded-md font-bold uppercase tracking-wider bg-gray-100 text-gray-500">
                      {branch.type}
                    </span>
                  </div>
                  <p className="text-[11px] md:text-sm lg:text-base font-medium text-gray-400">
                    {branch.township_name} •{" "}
                    <span>{branch.region_state_name}</span>
                  </p>
                  <p className="text-[11px] md:text-sm lg:text-base font-medium text-gray-500 tracking-wide pt-0.5">
                    {branch.address}
                  </p>
                </div>

                <div className="flex items-center gap-2 w-full md:w-auto justify-end">
                  <button
                    onClick={() => handleGetDirection(branch.shared_map_url)}
                    className="flex items-center justify-center gap-1.5 border cursor-pointer border-[#6B001A] text-[#6B001A] font-bold text-[11px] md:text-sm lg:text-base px-4 py-2 curp rounded-3xl hover:bg-red-50/40 w-full md:w-auto min-w-[120px]">
                    <PiArrowSquareOutBold className="w-3.5 h-3.5" />
                    Map Location
                  </button>
                  {/* <a
                    href={`tel:${branch.phone_numbers}`}
                    className="bg-[#6B001A] text-white text-[11px] font-medium px-4 py-2 rounded-md hover:bg-[#520013] text-center tracking-wide whitespace-nowrap min-w-[150px]">
                    {branch.phone_numbers || "No Contact Line"}
                  </a> */}
                  {(() => {
                    const rawPhone = branch.phone_numbers?.trim();
                    // Extract only the first phone number and remove non-digit characters for the tel: link
                    const firstPhone = rawPhone
                      ? rawPhone.split(/[,/]/)[0].trim()
                      : "";
                    const cleanPhoneLink = firstPhone.replace(/[^0-9+]/g, "");

                    // Common button classes shared by both clickable link and non-clickable fallback
                    const btnClasses =
                      "bg-[#6B001A] text-white text-[11px] md:text-sm lg:text-base font-medium px-4 py-2 rounded-3xl text-center tracking-wide whitespace-nowrap min-w-[150px] inline-block";

                    if (cleanPhoneLink) {
                      return (
                        <a
                          href={`tel:${cleanPhoneLink}`}
                          className={`${btnClasses} hover:bg-[#520013] cursor-pointer`}>
                          {rawPhone}
                        </a>
                      );
                    }

                    return (
                      <span
                        className={`${btnClasses} opacity-80 cursor-default`}>
                        {rawPhone || "No Contact Line"}
                      </span>
                    );
                  })()}
                </div>
              </div>
            ))
          )}
        </div>

        {/* --- PAGINATION CONTROLS BAR --- */}
        {totalPages > 1 && (
          <footer className="mt-10 flex justify-center items-center gap-1 text-xs md:text-sm lg:text-lg text-gray-400 font-medium">
            <button
              disabled={currentPage === 1}
              onClick={() => setCurrentPage((p) => Math.max(p - 1, 1))}
              className="px-4 py-2 border text-xs rounded-3xl disabled:opacity-40 bg-dark-red text-white hover:bg-white hover:text-dark-red hover:border-dark-red">
              Previous
            </button>
            {Array.from({ length: totalPages }, (_, i) => (
              <button
                key={i}
                onClick={() => setCurrentPage(i + 1)}
                className={`w-8 h-8 flex border items-center justify-center rounded-full font-bold text-sm lg:text-base transition-all ${currentPage === i + 1 ? "bg-[#6B001A] text-white shadow-sm" : "hover:bg-gray-50 "}`}>
                {i + 1}
              </button>
            ))}
            <button
              disabled={currentPage === totalPages}
              onClick={() => setCurrentPage((p) => Math.min(p + 1, totalPages))}
              className="px-4 py-2 border text-xs rounded-3xl disabled:opacity-40 bg-dark-red text-white hover:bg-white hover:text-dark-red hover:border-dark-red">
              Next
            </button>
          </footer>
        )}
      </main>
    </div>
  );
}

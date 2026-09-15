import React, { useState, useRef, useEffect, useMemo } from "react";
import { FaSearch } from "react-icons/fa";
import {
  FaChevronDown,
  FaChevronLeft,
  FaChevronRight,
  FaList,
} from "react-icons/fa6";
import { IoLocationOutline } from "react-icons/io5";
import SideBar from "/src/Components/Career/SideBar";
import { useCities } from "../../Hooks/useCities";
import { useNavigate } from "react-router-dom";
import Loading from "../../Loading";
import HeaderText from "../shares/HeaderText";
import BodyText from "../../shares/BodyText";

export default function TemplateNo29({ dataBLockArray = [], bannerData }) {
  // console.log(bannerData, "career ");
  const [searchKeyword, setSearchKeyword] = useState("");
  const [selectedCity, setSelectedCity] = useState("All Locations");
  const [isDropdownOpen, setIsDropdownOpen] = useState(false);
  const [viewType, setViewType] = useState("list");
  const [currentPage, setCurrentPage] = useState(1);
  const [selectedTypes, setSelectedTypes] = useState([]);
  const [selectedCategories, setSelectedCategories] = useState([]);

  // 1. ADDED: State to manage active salary filters
  const [selectedSalaries, setSelectedSalaries] = useState([]);

  const dropdownRef = useRef(null);
  const navigate = useNavigate();

  const { data: cityResponse, isLoading: isCitiesLoading, error } = useCities();

  // Dynamic Employment Type
  const employmentType = useMemo(() => {
    const counts = {};
    dataBLockArray.forEach((job) => {
      let type = job.job_type || "Unknown";
      if (type === "FullTime") type = "Full Time";
      counts[type] = (counts[type] || 0) + 1;
    });

    return Object.entries(counts).map(([name, count]) => ({ name, count }));
  }, [dataBLockArray]);

  // Dynamic Categories
  const categories = useMemo(() => {
    const counts = {};
    dataBLockArray.forEach((job) => {
      const categoryName = job.job_position || "Other Operations";
      counts[categoryName] = (counts[categoryName] || 0) + 1;
    });

    return Object.entries(counts).map(([name, count]) => ({ name, count }));
  }, [dataBLockArray]);

  // 2. UPDATED: Dynamic Salary Ranges
  const salaryRange = useMemo(() => {
    const counts = {};
    dataBLockArray.forEach((job) => {
      // Normalize empty/null salary values to "Negotiable"
      const salary = (job.salary_range || job.salary || "Negotiable").trim();
      counts[salary] = (counts[salary] || 0) + 1;
    });

    return Object.entries(counts)
      .filter(([_, count]) => count > 0)
      .map(([name, count]) => ({ name, count }));
  }, [dataBLockArray]);

  useEffect(() => {
    function handleClickOutside(event) {
      if (dropdownRef.current && !dropdownRef.current.contains(event.target)) {
        setIsDropdownOpen(false);
      }
    }
    document.addEventListener("mousedown", handleClickOutside);
    return () => document.removeEventListener("mousedown", handleClickOutside);
  }, []);

  // 3. UPDATED: Filtering logic now includes matchesSalary
  const filteredJobs = useMemo(() => {
    return dataBLockArray.filter((job) => {
      // 1. Text & Location Filters
      const title = (job.job_title || job.job_position || "").toLowerCase();
      const cityRaw = job.branch?.city;
      const cityText = (
        typeof cityRaw === "object" ? cityRaw?.name : cityRaw || ""
      ).toLowerCase();

      const keyword = searchKeyword.toLowerCase();
      const matchesKeyword = title.includes(keyword);
      const matchesLocation =
        selectedCity === "All Locations" ||
        cityText === selectedCity.toLowerCase();

      // 2. Checkbox Type Filter
      let jobTypeNormalized = job.job_type || "Unknown";
      if (jobTypeNormalized === "FullTime") jobTypeNormalized = "Full Time";
      const matchesType =
        selectedTypes.length === 0 || selectedTypes.includes(jobTypeNormalized);

      // 3. Checkbox Category Filter
      const jobCategory = job.job_position || "Other Operations";
      const matchesCategory =
        selectedCategories.length === 0 ||
        selectedCategories.includes(jobCategory);

      // 4. ADDED: Checkbox Salary Filter
      const jobSalary = (job.salary_range || job.salary || "Negotiable").trim();
      const matchesSalary =
        selectedSalaries.length === 0 || selectedSalaries.includes(jobSalary);

      return (
        matchesKeyword &&
        matchesLocation &&
        matchesType &&
        matchesCategory &&
        matchesSalary
      );
    });
  }, [
    dataBLockArray,
    searchKeyword,
    selectedCity,
    selectedTypes,
    selectedCategories,
    selectedSalaries,
  ]);
  // console.log(filteredJobs, "filter job");

  // Reset pagination tracking when filter params change
  useEffect(() => {
    setCurrentPage(1);
  }, [
    searchKeyword,
    selectedCity,
    selectedTypes,
    selectedCategories,
    selectedSalaries,
  ]);

  const itemPerPage = 5;
  const totalPages = Math.ceil(filteredJobs.length / itemPerPage);

  const currentItems = useMemo(() => {
    const start = (currentPage - 1) * itemPerPage;
    return filteredJobs.slice(start, start + itemPerPage);
  }, [filteredJobs, currentPage, itemPerPage]);

  if (isCitiesLoading) {
    return <Loading />;
  }

  if (error) {
    console.error("Cities fetch failed:", error);
  }
  const citiesList = Array.isArray(cityResponse) ? cityResponse : [];
  // console.log(citiesList, "city list");
  // console.log(currentItems, "current item");

  const handleViewDetails = (job) => {
    navigate(`/applyJob/${job.id}`, { state: { selectedJob: job } });
  };
  const bgImage =
    bannerData?.featured_desktop_image_left ||
    bannerData?.featured_desktop_image_right ||
    bannerData?.featured_mobile_image_right ||
    bannerData?.featured_mobile_image_left;

  return (
    <>
      <section
        className="relative w-full h-auto md:h-[500px]  2xl:h-[550px] py-20 md:py-28 lg:py-36 px-4 sm:px-6 lg:px-8 bg-cover bg-center bg-no-repeat overflow-hidden flex items-center justify-center text-center"
        style={{
          backgroundImage: bgImage ? `url('${bgImage}')` : undefined,
        }}>
        <div className="relative z-10 max-w-4xl mx-auto flex flex-col items-center justify-center space-y-4 text-white">
          {bannerData?.title && (
            <HeaderText
              text={bannerData?.title === "<p>-</p>" ? "" : bannerData?.title}
              className="text-white text-3xl sm:text-4xl md:text-5xl lg:text-6xl font-bold tracking-tight"
            />
          )}
          <BodyText
            text={
              bannerData?.short_description === "<p>-</p>"
                ? ""
                : bannerData?.short_description
            }
            className="text-white/95 text-base sm:text-lg md:text-xl font-medium max-w-2xl leading-relaxed"
          />

          {/* {bannerData?.short_description =="-" ?? <BodyText
              text=""
              className="text-white/95 text-base sm:text-lg md:text-xl font-medium max-w-2xl leading-relaxed"
            /> :
            <BodyText
              text={bannerData?.short_description}
              className="text-white/95 text-base sm:text-lg md:text-xl font-medium max-w-2xl leading-relaxed"
            />
          } */}
          {/* 
          {bannerData?.content && (
            <BodyText
              text={bannerData?.content}
              className="text-white/80 text-sm sm:text-base md:text-lg font-normal max-w-xl leading-relaxed"
            />
          )} */}
        </div>
      </section>
      <div className="min-h-screen bg-nude z-0 antialiased text-gray-800">
        <header className="py-8 text-center px-4">
          <h1 className="text-3xl font-bold text-slate-900 mb-2">
            Join Our{" "}
            <span className="relative inline-block text-dark-red">
              Banking Team
              <img src="/branchLine.svg" alt="career img" className="w-50" />
            </span>
          </h1>
          <p className="text-sm lg:text-lg text-gray-500 mt-4">
            Find your next career at bank and branches across Myanmar.
          </p>

          {/* --- SEARCH & LOCATION BAR --- */}
          <div className="max-w-4xl mx-auto mt-8 bg-white p-2 rounded-3xl shadow-md border border-gray-100 w-full flex flex-col md:flex-row gap-2 items-stretch md:items-center">
            <div className="flex flex-col md:flex-row flex-grow gap-2 items-stretch md:items-center">
              {/* Keyword Input */}
              <div className="flex items-center w-full md:w-1/2 px-3 border-b rounded-3xl md:border-b-0 md:border-r border-gray-200 py-3 md:py-2">
                <FaSearch className="w-5 h-5 mr-2 text-gray-400 flex-shrink-0" />
                <input
                  type="text"
                  placeholder="Job title"
                  className="w-full text-sm lg:text-lg focus:outline-none placeholder-gray-400"
                  value={searchKeyword}
                  onChange={(e) => setSearchKeyword(e.target.value)}
                />
              </div>

              {/* Live City Selector Dropdown */}
              <div
                ref={dropdownRef}
                className="relative flex items-center w-full md:w-1/2 px-3 py-3 md:py-2 justify-between cursor-pointer select-none"
                onClick={() => setIsDropdownOpen(!isDropdownOpen)}>
                <div className="flex items-center">
                  <IoLocationOutline className="w-5 h-5 mr-2 text-gray-400 flex-shrink-0" />
                  <span className="text-sm lg:text-lg text-gray-700 font-medium">
                    {selectedCity}
                  </span>
                </div>
                <FaChevronDown
                  className={`w-4 h-4 text-gray-400 transition-transform duration-200 ${
                    isDropdownOpen ? "rotate-180" : ""
                  }`}
                />

                {isDropdownOpen && (
                  <div className="absolute left-0 right-0 top-[110%] mt-1 bg-white border border-gray-100 rounded-lg shadow-xl max-h-60 overflow-y-auto z-50 text-left">
                    <div
                      onClick={() => setSelectedCity("All Locations")}
                      className="px-4 py-2 text-sm  lg:text-lg text-gray-500 hover:bg-gray-50 font-semibold border-b border-gray-50">
                      All Locations
                    </div>
                    {citiesList.length === 0 ? (
                      <div className="px-4 py-3 text-sm  lg:text-lg text-gray-400 italic">
                        No cities available
                      </div>
                    ) : (
                      citiesList.map((city, idx) => {
                        const cityName =
                          typeof city === "string" ? city : city.name;
                        return (
                          <div
                            key={city.id || idx}
                            onClick={() => setSelectedCity(cityName)}
                            className={`px-4 py-2 text-sm lg:text-lg hover:bg-red-50 hover:text-red-600 transition-colors ${
                              selectedCity === cityName
                                ? "bg-red-50 text-[#B91C1C] font-semibold"
                                : "text-gray-700"
                            }`}>
                            {cityName}
                          </div>
                        );
                      })
                    )}
                  </div>
                )}
              </div>
            </div>

            <button className="w-full md:w-auto bg-dark-red hover:text-dark-red border hover:border-dark-red hover:bg-white text-white cursor-pointer font-medium text-sm lg:text-lg px-8 py-2 rounded-3xl  transition-colors flex-shrink-0">
              Search
            </button>
          </div>
        </header>

        {/* --- MAIN LAYOUT SECTION --- */}
        <main className="cusContainer bg-white rounded-3xl mx-auto p-6 md:p-12 lg:p-20 grid grid-cols-1 lg:grid-cols-4 gap-8">
          <aside className="lg:col-span-1 p-6 h-fit space-y-6 bg-gray-50/50 rounded-xl border border-gray-100">
            <SideBar
              sideBarData={employmentType}
              title="Type Of Employment"
              selectedValues={selectedTypes}
              onFilterChange={setSelectedTypes}
            />
            <SideBar
              sideBarData={categories}
              title="Categories"
              selectedValues={selectedCategories}
              onFilterChange={setSelectedCategories}
            />
            {/* 4. UPDATED: Connected state and change handlers */}
            <SideBar
              sideBarData={salaryRange}
              title="Salary Range"
              selectedValues={selectedSalaries}
              onFilterChange={setSelectedSalaries}
            />
          </aside>

          <section className="lg:col-span-3">
            <div className="flex flex-col sm:flex-row justify-between items-start sm:items-center gap-4 mb-4">
              <div>
                <h2 className="text-lg font-bold text-slate-900">
                  All Openings
                </h2>
                <p className="text-sm  text-gray-400">
                  Showing {filteredJobs.length} results
                </p>
              </div>
            </div>

            {/* Dynamic Feed Mapping */}
            <div className="space-y-3">
              {filteredJobs.length === 0 ? (
                <div className="text-center py-12 text-sm text-gray-400 border border-dashed border-gray-200 rounded-lg bg-gray-50">
                  No open positions match your search criteria.
                </div>
              ) : (
                currentItems.map((job) => (
                  <div
                    key={job.id}
                    className="bg-white p-5 border border-gray-100 shadow-sm flex flex-col sm:flex-row justify-between items-start sm:items-center gap-4 transition-all hover:shadow-md rounded-lg">
                    <div className="flex gap-4 items-start">
                      <img
                        src="jobIcon.svg"
                        alt=""
                        className="w-10 h-10 object-contain rounded-md"
                      />
                      <div>
                        <h4 className="font-bold text-sm lg:text-lg text-gray-900">
                          {job.job_title || job.job_position}
                        </h4>
                        <p className="text-sm text-gray-400 mb-2">
                          {job.branch?.name || "Main Branch"} •{" "}
                          <span className="text-gray-500 font-medium">
                            {job.branch?.city || "Myanmar"}
                          </span>
                        </p>

                        <div className="flex flex-wrap gap-1.5">
                          <span className="px-2.5 py-0.5 text-[10px] font-semibold rounded-full bg-emerald-50 text-emerald-600 border border-emerald-100">
                            {job.job_type === "FullTime"
                              ? "Full-Time"
                              : job.job_type}
                          </span>
                          <span className="px-2.5 py-0.5 text-[10px] font-semibold rounded-full bg-amber-50 text-amber-600 border border-amber-100">
                            Apply before:{" "}
                            {job.valid_to
                              ? job.valid_to.split(" ")[0]
                              : "Urgent"}
                          </span>
                        </div>
                      </div>
                    </div>

                    <div className="w-full sm:w-auto flex flex-col items-stretch sm:items-end gap-2">
                      <button
                        onClick={() => handleViewDetails(job)}
                        className="bg-dark-red hover:text-dark-red border hover:border-dark-red hover:bg-white text-white rounded-3xl text-sm font-semibold py-2.5 px-6 w-full transition-colors text-center cursor-pointer shadow-sm">
                        View Detail
                      </button>
                    </div>
                  </div>
                ))
              )}
            </div>

            {totalPages > 1 && (
              <div className="flex items-center justify-center gap-2 mt-12">
                <button
                  disabled={currentPage === 1}
                  onClick={() => setCurrentPage((p) => p - 1)}
                  className="px-4 py-2 border text-xs rounded-3xl disabled:opacity-40 bg-dark-red text-white hover:bg-white hover:text-dark-red hover:border-dark-red">
                  Previous
                </button>
                {Array.from({ length: totalPages }, (_, i) => (
                  <button
                    key={i}
                    onClick={() => setCurrentPage(i + 1)}
                    className={`w-8 h-8 text-sm  font-bold rounded-full ${
                      currentPage === i + 1
                        ? "bg-dark-red text-white"
                        : "border bg-white"
                    }`}>
                    {i + 1}
                  </button>
                ))}
                <button
                  disabled={currentPage === totalPages}
                  onClick={() => setCurrentPage((p) => p + 1)}
                  className="px-4 py-2 border text-xs rounded-3xl disabled:opacity-40 bg-dark-red text-white hover:bg-white hover:text-dark-red hover:border-dark-red">
                  Next
                </button>
              </div>
            )}
          </section>
        </main>
      </div>
    </>
  );
}

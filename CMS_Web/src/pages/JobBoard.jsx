import React, { useState } from "react";
import { FaSearch } from "react-icons/fa";
import {
  FaChevronDown,
  FaChevronLeft,
  FaChevronRight,
  FaChevronUp,
  FaList,
  FaMapPin,
} from "react-icons/fa6";
import { FiChevronDown, FiChevronUp, FiGrid } from "react-icons/fi";
import { HiChevronUp } from "react-icons/hi";
import { IoChevronUp, IoLocationOutline } from "react-icons/io5";
import SideBar from "../Components/Career/SideBar";
const employmentType = [
  { name: "Full-time", count: 3 },
  { name: "Part-Time", count: 5 },
  { name: "Remote", count: 2 },
  { name: "Internship", count: 24 },
  { name: "Contract", count: 3 },
];
const categories = [
  { name: "Banking Assistance", count: 24 },
  { name: "Sales", count: 3 },
  { name: "Marketing", count: 3 },
  { name: "Business", count: 3 },
  { name: "Human Resource", count: 6 },
  { name: "Finance", count: 4 },
  { name: "Engineering", count: 4 },
  { name: "Technology", count: 5 },
];
const jobs = [
  { name: "Entry Level", count: 57 },
  { name: "Mid Level", count: 3 },
  { name: "Senior Level", count: 5 },
  { name: "Director", count: 12 },
  { name: "VP or Above", count: 0 },
];
const salaryRange = [
  { name: "$700 - $1000", count: 4 },
  { name: "$1000 - $1500", count: 6 },
  { name: "$1500 - $2000", count: 10 },
  { name: "$3000 or above", count: 4 },
];
export default function JobBoard() {
  // Search & Filter States
  const [searchKeyword, setSearchKeyword] = useState("");
  const [location, setLocation] = useState("Mandalay");
  const [viewType, setViewType] = useState("list"); // 'grid' or 'list'

  // Mock data representing the UI selection state
  const [selectedFilters, setSelectedFilters] = useState({
    categories: ["Business", "Technology"],
    jobLevel: ["Director"],
    salaryRange: ["$3000 or above"],
  });

  // Toggle filter helper
  const toggleFilter = (section, value) => {
    setSelectedFilters((prev) => {
      const current = prev[section];
      const updated = current.includes(value)
        ? current.filter((item) => item !== value)
        : [...current, value];
      return { ...prev, [section]: updated };
    });
  };

  // 7 dummy jobs matching the identical layout shown in the image
  const dummyJobs = Array(7).fill({
    title: "Customer Manager",
    company: "Pitch",
    location: "Yangon",
    tags: ["Full-Time", "Marketing", "Design"],
    appliedCount: 5,
    capacity: 10,
  });

  return (
    <div className="min-h-screen bg-nude lg:mt-20 z-0  s antialiased text-gray-800">
      {/* --- HERO SECTION --- */}
      <header className="py-12 text-center px-4">
        <h1 className="text-3xl md:text-4xl font-bold text-slate-900 mb-2">
          Join Our
          <span className="relative inline-block text-blue  ">
            Banking Team
            <img src="crashLine.png" alt="" />
          </span>
        </h1>
        <p className="text-xs text-gray-500 mt-4">
          Find your next career at bank and branches the whole Myanmar.
        </p>

        {/* --- SEARCH BAR --- */}
        <div className="max-w-4xl mx-auto mt-8 bg-white p-2 rounded-xl shadow-md border border-gray-100 w-full flex flex-col md:flex-row gap-2 items-stretch md:items-center">
          {/* Inputs Container */}
          <div className="flex flex-col md:flex-row flex-grow gap-2 items-stretch md:items-center">
            {/* Keyword Input */}
            <div className="flex items-center w-full md:w-1/2 px-3 border-b md:border-b-0 md:border-r border-gray-200 py-3 md:py-2 rounded-3xl">
              <FaSearch className="w-5 h-5 mr-2 text-gray-400 flex-shrink-0" />
              <input
                type="text"
                placeholder="Job title or keyword"
                className="w-full text-sm focus:outline-none placeholder-gray-400"
                value={searchKeyword}
                onChange={(e) => setSearchKeyword(e.target.value)}
              />
            </div>

            {/* Location Dropdown */}
            <div className="flex items-center w-full md:w-1/2 px-3 py-3 md:py-2 justify-between cursor-pointer">
              <div className="flex items-center">
                <IoLocationOutline className="w-5 h-5 mr-2 text-gray-400 flex-shrink-0" />
                <span className="text-sm text-gray-700">
                  {location || "Select location"}
                </span>
              </div>
              <FaChevronDown className="w-4 h-4 text-gray-400" />
            </div>
          </div>

          {/* Search Button */}
          <button className="w-full md:w-auto bg-blue hover:bg-blue-700 text-white font-medium text-sm px-8 py-3 rounded-lg md:rounded-md transition-colors flex-shrink-0">
            Search
          </button>
        </div>
        {/* Popular searches */}
        <p className="text-[11px] text-gray-400 mt-3">
          Popular :{" "}
          <span className="text-gray-500 font-medium">
            Banking Assistance, Developer, Business Development, Admin
          </span>
        </p>
      </header>

      {/* --- MAIN CONTENT AREA --- */}
      <main className="cusContainer  bg-white mx-auto p-20 grid grid-cols-1 lg:grid-cols-4 gap-8">
        {/* --- SIDEBAR FILTERS --- */}
        <aside className="lg:col-span-1 p-6  h-fit space-y-6">
          {/* Type of Employment */}
          <SideBar sideBarData={employmentType} title="Type Of Employment" />
          <SideBar sideBarData={categories} title="Categories" />

          {/* Job Level */}
          <SideBar sideBarData={jobs} title="Job Level" />

          {/* Salary Range */}
          <SideBar sideBarData={salaryRange} title="Salary Range" />
        </aside>

        {/* --- JOBS LIST SECTION --- */}
        <section className="lg:col-span-3">
          {/* List Header control bar */}
          <div className="flex flex-col sm:flex-row justify-between items-start sm:items-center gap-4 mb-4">
            <div>
              <h2 className="text-lg font-bold text-slate-900">All Jobs</h2>
              <p className="text-xs text-gray-400">Showing 73 results</p>
            </div>

            <div className="flex items-center gap-4 self-end sm:self-auto text-xs text-gray-500">
              <div className="flex items-center gap-1">
                <span>Sort by:</span>
                <button className="font-semibold text-gray-800 flex items-center gap-0.5">
                  Most relevant <FiChevronDown className="w-3.5 h-3.5" />
                </button>
              </div>

              {/* Layout Switchers */}
              <div className="flex rounded-md bg-white p-0.5">
                <button
                  onClick={() => setViewType("grid")}
                  className={`p-1.5 rounded ${viewType === "grid" ? "bg-gray-100 text-gray-800" : "text-gray-400"}`}>
                  <FiGrid className="w-3.5 h-3.5" />
                </button>
                <button
                  onClick={() => setViewType("list")}
                  className={`p-1.5 rounded ${viewType === "list" ? "bg-red-50 text-red-500" : "text-gray-400"}`}>
                  <FaList className="w-3.5 h-3.5" />
                </button>
              </div>
            </div>
          </div>

          {/* Job Item Feed */}
          <div className="space-y-3">
            {dummyJobs.map((job, index) => (
              <div
                key={index}
                className="bg-white p-4  border border-gray-100 shadow-sm flex flex-col sm:flex-row justify-between items-start sm:items-center gap-4 transition-all hover:shadow-md">
                {/* Left side: branding & basics */}
                <div className="flex gap-4 items-start">
                  <img src="jobIcon.svg" alt="" />
                  <div>
                    <h4 className="font-bold text-sm text-gray-900">
                      {job.title}
                    </h4>
                    <p className="text-xs text-gray-400 mb-2">
                      {job.company} •{" "}
                      <span className="text-gray-500">{job.location}</span>
                    </p>

                    {/* Badges */}
                    <div className="flex flex-wrap gap-1.5">
                      <span className="px-2 py-0.5 text-[10px] font-medium rounded-full bg-emerald-50 text-emerald-600 border border-emerald-100">
                        {job.tags[0]}
                      </span>
                      <span className="px-2 py-0.5 text-[10px] font-medium rounded-full bg-amber-50 text-amber-600 border border-amber-100">
                        {job.tags[1]}
                      </span>
                      <span className="px-2 py-0.5 text-[10px] font-medium rounded-full bg-rose-50 text-rose-600 border border-rose-100">
                        {job.tags[2]}
                      </span>
                    </div>
                  </div>
                </div>

                {/* Right side: Action CTA & Capacity Bar */}
                <div className="w-full sm:w-auto flex flex-col items-stretch sm:items-end gap-2">
                  <button className="bg-red-100 hover:bg-red-800 text-white rounded-md text-xs font-semibold py-2 px-6 w-full transition-colors text-center">
                    Apply
                  </button>
                </div>
              </div>
            ))}
          </div>

          {/* --- PAGINATION --- */}
          <footer className="mt-8 flex justify-center items-center gap-1.5 text-xs text-gray-500">
            <button className="p-2 hover:bg-gray-100 rounded-md transition-colors">
              <FaChevronLeft className="w-3.5 h-3.5" />
            </button>

            <button className="w-7 h-7 flex items-center justify-center rounded-md font-bold bg-[#B91C1C] text-white">
              1
            </button>
            <button className="w-7 h-7 flex items-center justify-center rounded-md hover:bg-gray-100 transition-colors">
              2
            </button>
            <button className="w-7 h-7 flex items-center justify-center rounded-md hover:bg-gray-100 transition-colors">
              3
            </button>
            <button className="w-7 h-7 flex items-center justify-center rounded-md hover:bg-gray-100 transition-colors">
              4
            </button>
            <button className="w-7 h-7 flex items-center justify-center rounded-md hover:bg-gray-100 transition-colors">
              5
            </button>

            <span className="px-1 text-gray-400">...</span>

            <button className="w-7 h-7 flex items-center justify-center rounded-md hover:bg-gray-100 transition-colors">
              33
            </button>

            <button className="p-2 hover:bg-gray-100 rounded-md transition-colors">
              <FaChevronRight className="w-3.5 h-3.5" />
            </button>
          </footer>
        </section>
      </main>
    </div>
  );
}

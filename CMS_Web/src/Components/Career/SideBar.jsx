import React from "react";
import { FaChevronUp } from "react-icons/fa6";

const SideBar = ({
  sideBarData,
  title,
  selectedValues = [],
  onFilterChange,
}) => {
  const handleCheckboxChange = (name) => {
    if (selectedValues.includes(name)) {
      // If already checked, remove it from the array
      onFilterChange(selectedValues.filter((value) => value !== name));
    } else {
      // If unchecked, add it to the array
      onFilterChange([...selectedValues, name]);
    }
  };

  return (
    <div className="border-b border-gray-100 pb-4 mb-4">
      <div className="flex justify-between items-center mb-3">
        <h3 className="text-sm lg:text-lg font-bold text-slate-900">{title}</h3>
        <FaChevronUp className="w-3 h-3 text-gray-400" />
      </div>
      <div className="space-y-2 text-sm">
        {sideBarData.map((item) => (
          <label
            key={item.name}
            className="flex items-center justify-between text-gray-600 cursor-pointer select-none hover:text-gray-900">
            <div className="flex items-center gap-2 w-full">
              <input
                type="checkbox"
                checked={selectedValues.includes(item.name)}
                onChange={() => handleCheckboxChange(item.name)}
                className="rounded border-gray-300 text-blue-600 focus:ring-blue-500 w-3.5 h-3.5 cursor-pointer"
              />
              <span>{item.name}</span>
            </div>
            <span className="text-gray-400 text-[11px]">({item.count})</span>
          </label>
        ))}
      </div>
    </div>
  );
};

export default SideBar;

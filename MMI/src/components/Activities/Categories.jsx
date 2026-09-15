import React from "react";
import { Calendar, Tag, Sparkles } from "lucide-react";
import Loading from "../Loading";

export default function CategoryCards({ categoriesData }) {
  if (!categoriesData || categoriesData.length < 3) {
    return <Loading />;
  }
  const categories = [
    {
      title: categoriesData[0]?.Title,
      description:
        categoriesData[0]?.Text ||
        "Discover upcoming conferences, webinars, and live community gatherings.",
      icon: <Calendar className="w-6 h-6 text-[#232536]" />,
    },
    {
      title: categoriesData[1]?.Title || "Promotion",
      description:
        categoriesData[1]?.Text ||
        "Explore exclusive offers, seasonal discounts, and limited-time deals.",
      // This flags the card to hold the highlighted color palette by default
      isDefaultActive: true,
      icon: <Tag className="w-6 h-6 text-[#232536]" />,
    },
    {
      title: categoriesData[2]?.Title || "Activity",
      description:
        categoriesData[2]?.Text ||
        "Engage with hands-on workshops, team challenges, and interactive tasks.",
      icon: <Sparkles className="w-6 h-6 text-[#232536]" />,
    },
  ];

  return (
    <div className="w-full cusContainer mx-auto px-4 py-8 font-sans select-none">
      {/* Section Title */}
      <h2 className="text-3xl font-bold text-[#232536] mb-8 text-left tracking-tight">
        All Categories
      </h2>

      {/* Cards Grid Container */}
      {/* Adding 'group/container' helps manage styling across the collection when interacting */}
      <div className="grid grid-cols-1 md:grid-cols-3 gap-6 group/container">
        {categories.map((category) => {
          return (
            <div
              key={category.title}
              className={`p-8 transition-all duration-300 ease-in-out cursor-pointer
                ${
                  category.isDefaultActive
                    ? "bg-purple-300  shadow-sm group-hover/container:bg-white   group-hover/container:shadow-none hover:!bg-purple-300 hover:!border-purple-300 hover:!shadow-md"
                    : "bg-white border-gray-200 hover:bg-purple-300  hover:shadow-md"
                } group`}>
              {/* Icon Container */}
              <div
                className={`w-12 h-12 rounded-lg flex items-center justify-center mb-6 transition-colors duration-300
                ${
                  category.isDefaultActive
                    ? "bg-white group-hover/container:bg-[#FBF6EA] group-hover:!bg-white"
                    : "bg-[#FBF6EA] group-hover:bg-white"
                }`}>
                {category.icon}
              </div>

              {/* Card Title */}
              <h3
                className={`text-2xl font-bold  mb-3  ${
                  category.isDefaultActive
                    ? "text-white group-hover/container:text-gray-700 group-hover:!text-white"
                    : "text-gray-700 group-hover:text-white"
                }`}>
                {category.title}
              </h3>

              {/* Card Description */}
              <p
                className={`text-sm leading-relaxed transition-colors duration-300
                ${
                  category.isDefaultActive
                    ? "text-white group-hover/container:text-gray-500 group-hover:!text-white"
                    : "text-gray-500 group-hover:text-white"
                }`}>
                {category.description}
              </p>
            </div>
          );
        })}
      </div>
    </div>
  );
}

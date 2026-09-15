import React from "react";
import { FaArrowRightLong } from "react-icons/fa6";
import RedButton from "../RedButton";
import { motion } from "framer-motion";
import { fadeUp } from "../../animation";
import { useTemplateApi6 } from "../../Hooks/useTemplateApi6";

// Local UI assets (separated from the data layer)
const vectors = [
  "/homeImg/activitiesImg/backgroundVector.svg",
  "/homeImg/activitiesImg/backgroundVector1.svg",
  "/homeImg/activitiesImg/backgroundVector2.svg",
  "/homeImg/activitiesImg/backgroundVector3.png",
  "/homeImg/activitiesImg/backgroundVector4.png",
  "/homeImg/activitiesImg/backgroundVector5.png",
];

export default function ActivitiesAndBlogs() {
  const { data: template6Data, isLoading, error } = useTemplateApi6(6);
  if (isLoading) return <div>Loading layout...</div>;
  if (error) return <div>Error loading data...</div>;
  const apiActivities = template6Data?.data || [];
  const sectionTitle =
    apiActivities[0]?.category?.name || "Our Activities & Blogs";

  return (
    <section className="py-16 px-4 max-w-7xl mx-auto  ">
      {/* Header Section */}
      <div className="text-center mb-12">
        <motion.h2
          variants={fadeUp(0.5)}
          initial="hidden"
          whileInView="show"
          className="text-3xl md:text-4xl font-bold text-[#1a1a1a] mb-3">
          {sectionTitle}
        </motion.h2>
        <motion.p
          variants={fadeUp(0.6)}
          initial="hidden"
          whileInView="show"
          className="text-sm md:text-base text-gray-500 max-w-2xl mx-auto">
          Explore our latest activities, news, and blog articles to stay
          informed and connected.
        </motion.p>
      </div>

      {/* Grid Section */}
      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-8 mb-12">
        {apiActivities.map((item, index) => (
          <motion.div
            variants={fadeUp(0.1 * index, item.id)}
            initial="hidden"
            whileInView="show"
            key={item.id}
            className="bg-white overflow-hidden rounded-3xl shadow-md hover:shadow-2xl border border-gray-400/20 transition-shadow duration-300 flex flex-col justify-between">
            {/* Card Content Top */}
            <div className="mb-6 p-5">
              <h3 className="text-lg font-bold text-[#1a1a1a] mb-2">
                {item.title}
              </h3>
              <p className="text-sm md:text-base text-gray-500 leading-relaxed mb-4">
                {item.short_description}
              </p>
              <button className="inline-flex items-center text-xs font-bold text-dark-red uppercase tracking-wider hover:opacity-80 transition-opacity">
                {item.route_url || "Read More"}
                <FaArrowRightLong className="ml-2" />
              </button>
            </div>

            {/* Card Image Wrapper with Abstract Shape Accents */}
            <div className="relative overflow-hidden min-h-[290px] flex items-center justify-center">
              {/* Background Vector safely extracted using the mapping loop index */}
              <img
                src={vectors[index % vectors.length]}
                alt=""
                className="absolute inset-0 w-full h-full object-cover z-0 select-none pointer-events-none"
              />

              {/* Actual Foreground Image coming from API fields */}
              <img
                src={item.featured_desktop_image_left}
                alt={item.title}
                className="relative z-10 w-full top-7 h-50 object-cover mx-5 rounded-lg shadow-sm"
              />
            </div>
          </motion.div>
        ))}
      </div>

      {/* Bottom Action Button */}
      <div className="text-center">
        <RedButton text="explore more our activities" />
      </div>
    </section>
  );
}

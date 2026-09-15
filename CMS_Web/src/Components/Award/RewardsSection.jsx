import React from "react";
import { motion } from "framer-motion";
import { fadeIn, fadeUp, strongUp } from "../../animation";
export default function RewardsSection() {
  const awardsData = [
    {
      id: 1,
      title: "INTERNATIONAL QUALITY ERA AWARD (GOLD)",
      img: "/awardsImg/reward1.svg",
    },
    {
      id: 2,
      title: "INTERNATIONAL QUALITY ERA AWARD (GOLD)",
      img: "/awardsImg/reward2.svg",
    },
    {
      id: 3,
      title: "INTERNATIONAL QUALITY ERA AWARD (GOLD)",
      img: "/awardsImg/reward3.svg",
    },
    {
      id: 4,
      title: "INTERNATIONAL QUALITY ERA AWARD (GOLD)",
      img: "/awardsImg/reward4.svg",
    },
    {
      id: 5,
      title: "INTERNATIONAL QUALITY ERA AWARD (GOLD)",
      img: "/awardsImg/reward1.svg",
    },
    {
      id: 5,
      title: "INTERNATIONAL QUALITY ERA AWARD (GOLD)",
      img: "/awardsImg/reward1.svg",
    },
  ];

  return (
    <section className="bg-nude py-16 px-4  text-center select-none">
      <motion.div className="cusContainer mx-auto px-20">
        {/* Section Primary Title */}
        <motion.h2
          variants={fadeUp(0.5)}
          initial="hidden"
          whileInView="show"
          className="text-3xl md:text-4xl lg:text-5xl font-extrabold text-[#232536] tracking-tight mb-3">
          Awards
        </motion.h2>

        {/* Subtitle Context */}
        <motion.p
          variants={fadeUp(0.6)}
          initial="hidden"
          whileInView="show"
          className="text-neutral-600 text-sm md:text-base font-normal max-w-xl mx-auto mb-16">
          We help businesses and customers achieve more
        </motion.p>

        {/* Five-Column Wreath Grid */}
        <div className="grid grid-cols-2 sm:grid-cols-3 gap-y-12 gap-x-6 justify-center items-center">
          {awardsData.map((award, index) => (
            <motion.div
              variants={fadeIn(0.1 * index, award.id)}
              initial="hidden"
              whileInView="show"
              key={award.id}
              className="flex flex-col items-center group">
              {/* Laurel Wreath Graphic SVG */}
              <div className="w-28 h-28 mb-4 transition-transform duration-300 group-hover:scale-105">
                <img
                  src={award.img}
                  alt={award.title}
                  className="w-full h-full object-contain"
                />
              </div>

              {/* Award Title Description */}
              <h4 className="text-gray-900 font-bold text-base tracking-normal leading-tight">
                {award.title}
              </h4>

              {/* Award Specified Date/Timeline */}
              <p className="text-gray-700 font-bold text-base mt-0.5">
                {award.year}
              </p>
            </motion.div>
          ))}
        </div>
      </motion.div>
    </section>
  );
}

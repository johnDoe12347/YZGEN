import React from "react";
import { delay, motion } from "framer-motion";
import { fadeUp, scaleUp } from "../../animation";
import { useTemplateApi5 } from "../../Hooks/useTemplateApi5";
import RedButton from "../RedButton";
import ImageCard from "../shares/ImageCard";

export default function ClientRelationshipSection({ img, title, description }) {
  return (
    <section className="w-full  py-16 px-6 md:px-12 lg:px-0 flex justify-center items-center">
      <div className="cusContainer w-full grid grid-cols-1 lg:grid-cols-2 gap-12 lg:gap-16 items-center">
        <ImageCard Img={img ? img : "/ASImg/mobileBanking.svg"} />
        {/* <img
          src={img ? img : "/ASImg/mobileBanking.svg"}
          alt="mobile img"
          className="w-full h-full object-cover transition-transform duration-500 group-hover:scale-105"
        /> */}

        {/* LEFT COLUMN: Text Content */}
        <div className="flex flex-col text-left">
          {/* Decorative Red Bar */}
          <div className="w-12 h-[3px] bg-red-100 mb-6"></div>

          {/* Main Heading */}
          <motion.h2
            variants={fadeUp(0.5)}
            initial="hidden"
            whileInView="show"
            className="text-2xl md:text-3xl lg:text-[34px] font-bold text-zinc-800 leading-tight mb-6 tracking-tight"
            dangerouslySetInnerHTML={{ __html: title }}></motion.h2>

          {/* Description Paragraph */}
          <motion.p
            variants={fadeUp(0.6)}
            initial="hidden"
            whileInView="show"
            className="text-xs md:text-sm text-zinc-600 font-normal leading-relaxed mb-8 "
            dangerouslySetInnerHTML={{ __html: description }}></motion.p>

          {/* Call to Action Link */}
          <div>
            <RedButton text="View More" />
          </div>
        </div>
      </div>
    </section>
  );
}

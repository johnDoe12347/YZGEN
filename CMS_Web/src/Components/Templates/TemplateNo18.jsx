import React from "react";
import { motion } from "framer-motion";
import { fadeIn, fadeInFL, fadeInFR, fadeUp } from "../../animation";
import { scaleUp } from "../../animation";
import HeaderText from "../shares/HeaderText";
import BodyText from "../../shares/BodyText";
import ImageCard from "../shares/ImageCard";

export default function TemplateNo18({ blockData }) {
  console.log(blockData, "template 18");
  return (
    <section
      className="py-12 sm:py-16 bg-cover bg-center bg-no-repeat"
      style={{
        backgroundImage: blockData?.featured_desktop_image_right
          ? `url('${blockData.featured_desktop_image_right}')`
          : undefined,
      }}>
      <div className="cusContainer mx-auto overflow-hidden">
        <div className="flex lg:flex-row lg:justify-between flex-col justify-center items-stretch gap-8 lg:gap-12 ">
          {/* LEFT SIDE: IMAGE CONTAINER */}
          <div className="lg:w-1/2 w-full flex items-center justify-center">
            <img
              src={blockData?.featured_desktop_image_left}
              alt="featured side visual"
              className="w-full h-full object-cover rounded-lg max-h-[600px]"
            />
          </div>

          {/* RIGHT SIDE: CORE TEXT CONTENT PANEL */}
          <div className="lg:w-1/2 w-full flex flex-col justify-center items-center text-center space-y-4 px-4 lg:px-0">
            <HeaderText text={blockData?.category?.name} />
            <BodyText
              text={blockData?.category?.short_description}
              className="text-center"
            />
            {blockData?.featured_mobile_image_right && (
              <img
                src={blockData?.featured_mobile_image_right}
                alt="icon image"
                className="w-8 h-8 object-contain"
              />
            )}
            <BodyText text={blockData?.short_description} />
            {blockData?.featured_mobile_image_left && (
              <img
                src={blockData?.featured_mobile_image_left}
                alt="layout image"
                className="w-full h-auto object-contain max-h-[300px]"
              />
            )}
          </div>
        </div>
      </div>
    </section>
  );
}

import React from "react";
import { motion } from "framer-motion";
import { fadeIn, fadeInFL, fadeInFR, fadeUp } from "../../animation";
import { scaleUp } from "../../animation";
import HeaderText from "../shares/HeaderText";
import BodyText from "../../shares/BodyText";

const missionVision = [
  {
    icon: "aboutImg/mission.svg",
    title: "OUR VISION",
    text: "To become a modern financial powerhouse propelling the prosperous growth in Myanmar.",
  },
  {
    icon: "aboutImg/vision.svg",
    title: "OUR MISSION",
    text: "Mobilize all resources t o support customers' pursuit of their financial dreams.",
    text1:
      "Offer rewarding career opportunities for employees to realize their full potential.",
    text2:
      "Bank on integrity, prudence and compliance to provide sustainable return  to investors.",
  },
];

const MissionVision = ({ blockDataArray = [] }) => {
  const hasRealData = blockDataArray && blockDataArray.length > 0;
  const displayItems = hasRealData
    ? blockDataArray.map((block) => ({
        id: block.id,
        icon:
          block.featured_desktop_image_left ||
          block.featured_desktop_image_right ||
          "aboutImg/mission.svg",
        title: block.title,
        text: block.content,
      }))
    : missionVision;

  return (
    <>
      <div className="flex bg-nude flex-col justify-center mt-10">
        {displayItems.map((item, i) => {
          return (
            <div
              className="flex flex-col justify-center items-center space-y-3 my-3 px-4 lg:px-0"
              key={i}>
              <motion.img
                variants={fadeUp(0.1)}
                initial="hidden"
                whileInView="show"
                src={item.icon}
                alt={item.title}
              />
               <HeaderText text={item.title} className="uppercase " />
               <BodyText text={item.text} />
              {/* <motion.p
                variants={fadeUp(0.3)}
                initial="hidden"
                whileInView="show"
                className="font-bold text-2xl text-dard-blue"
                dangerouslySetInnerHTML={{ __html: item.title }}
              /> */}
              {/* <motion.p
                variants={fadeUp(0.5)}
                initial="hidden"
                whileInView="show"
                className=" text-dard-blue text-sm md:text-lg text-left dynamic-content "
                dangerouslySetInnerHTML={{ __html: item.text }}
              /> */}
            </div>
          );
        })}
      </div>
    </>
  );
};

export default MissionVision;

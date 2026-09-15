import React, { useState } from "react";
import Container from "../../shared/Container";
import MiniHeader from "../../shared/MiniHeader";
import HeaderT from "../../shared/HeaderT";
import Flex from "../../shared/Flex";
import MarkText from "../../shared/MarkText";
import SideLayout from "../../shared/SideLayout";
import { motion } from "framer-motion";
import { fadeInFR, fadeUp } from "../../animations";
import SeconaryText from "../../shared/SeconaryText";
import "../../i18n";
import { useTranslation } from "react-i18next";
import { getDriveImageUrl } from "../../constants/getDriveImageUrl";
import Grid from "../../shared/Grid";
import { useAboutData } from "../../store/useAboutData";

const WhoWeAre = () => {
  const [hoveredIndex, setHoveredIndex] = useState(null);
  const { t } = useTranslation();
  const { title, firstText, secondText, img } = useAboutData(
    (state) => state.whoWeAreTexts,
  );
  const servicesList = useAboutData((state) => state.servicesList);
  const drivingHeading = useAboutData((state) => state.drivingHeading);
  const missionVisionList = useAboutData((state) => state.missionVisionList);
  return (
    <>
      <div className="bg-[url('AboutUsPageImg/bg.png')] bg-no-repeat bg-cover">
        <Flex className="2xl:space-x-14 gap-10 pt-20 cusContainer mx-auto px-4">
          {/* left side */}
          <div className="xl:block hidden pt-2">
            <img
              src={img ? getDriveImageUrl(img) : "/AboutUsPageImg/whoweare.svg"}
              alt="MMI about us page image"
            />
          </div>
          <SideLayout className="lg:pt-0">
            <HeaderT className="xl:text-[30px] md:text-[20px] my-2">
              {title}
            </HeaderT>
            <SeconaryText>
              <motion.p
                variants={fadeUp(0.4)}
                initial="hidden"
                whileInView="show"
                className="text-slate-700">
                {firstText}
              </motion.p>
              <motion.p
                variants={fadeUp(0.4)}
                initial="hidden"
                whileInView="show"
                className="text-slate-700">
                {secondText}
              </motion.p>
            </SeconaryText>
            <div className="grid grid-cols-2 gap-3 mt-5">
              {servicesList.map((text, index) => (
                <MarkText key={index}>
                  <p>{t(text)}</p>
                </MarkText>
              ))}
            </div>
          </SideLayout>
        </Flex>
      </div>

      <div className="cusContainer mx-auto grid md:grid-cols-1 xl:grid-cols-2 gap-5 items-center py-20 px-6">
        {/* Left Content */}
        <h1 className="text-2xl lg:text-[32px] 2xl:text-[52px] font-bold leading-snug">
          What Drives Us <br />
          Forward In Serving Our <br />
          <span className="text-purple-600">Clients And Community?</span>
        </h1>

        {/* Right Cards */}
        <div className="grid sm:grid-cols-2 gap-6 overflow-hidden">
          {missionVisionList.map((item, index) => {
            // 1. Calculate base/default backgrounds INSIDE the loop scope loop
            let bgClass = "border border-gray-200 bg-white text-black"; // Default for index 0

            if (index === 1) {
              bgClass =
                "bg-gradient-to-b from-purple-200 to-purple-300 text-white"; // Default for index 1
            }

            // 2. Adjust active variations if a card is currently being hovered
            if (hoveredIndex === 0) {
              bgClass =
                index === 0
                  ? "bg-gradient-to-b from-purple-200 to-purple-300 text-white border-transparent"
                  : "border border-gray-200 bg-white text-black opacity-80 scale-[0.98]";
            }

            if (hoveredIndex === 1) {
              bgClass =
                index === 1
                  ? "bg-gradient-to-b from-purple-200 to-purple-300 text-white border-transparent"
                  : "border border-gray-200 bg-white text-black opacity-80 scale-[0.98]";
            }

            return (
              <motion.div
                key={index}
                variants={fadeInFR(0.4 + index * 0.1)}
                initial="hidden"
                whileInView="show"
                viewport={{ once: true }}
                onMouseEnter={() => setHoveredIndex(index)}
                onMouseLeave={() => setHoveredIndex(null)}
                className={`p-6 rounded-xl transition-all duration-300 ease-in-out cursor-pointer ${bgClass}`}>
                <h3 className="text-xl font-bold py-4">{item.title}</h3>
                <p className="leading-relaxed text-sm opacity-90">
                  {item.text}
                </p>
              </motion.div>
            );
          })}
        </div>
      </div>
    </>
  );
};

export default WhoWeAre;

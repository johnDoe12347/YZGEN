import React, { useEffect, useState } from "react";
import { easeInOut, motion } from "framer-motion";
import MiniHeader from "../../shared/MiniHeader.jsx";
import { fadeInFL, fadeInFR, fadeUp } from "../../animations";
import HeaderT from "../../shared/HeaderT";
import { useTranslation } from "react-i18next";
import "./../../i18n";
import { header, text } from "framer-motion/client";
import { getDriveImageUrl } from "../../constants/getDriveImageUrl.js";
import { useHomeData } from "../../store/useHomeData.js";
import { useShallow } from "zustand/shallow";

const FutureSection = () => {
  const { mainTitle, subTitle, listData, img } = useHomeData(
    useShallow((state) => state.future),
  );

  return (
    <>
      <div className="cusContainer mx-auto lg:mt-15 pt-6 lg:pt-0 ">
        <div className="grid lg:grid-cols-2 grid-cols-1 lg:px-0 gap-10">
          <div className="hidden lg:block  w-full  ">
            <motion.img
              variants={fadeInFL(0.3)}
              initial="hidden"
              whileInView="show"
              transition={{ duration: 0.5, delay: 0.2, ease: easeInOut }}
              src={img ? getDriveImageUrl(img) : "/HomeImg/WhyMMIChoose.svg"}
              alt="MM Invest choice"
              className=" w-full h-full object-cover  "
            />
          </div>
          {/* left side */}
          <div className=" lg:mx-0 mx-auto px-10">
            <p className="text-dark-blue bg-blue-100 w-fit py-2 px-4 font-bold">
              {mainTitle}
            </p>
            <div className="w-full overflow-hidden">
              <motion.div
                variants={fadeInFR(0.3)}
                initial="hidden"
                whileInView="show"
                className="mt-3">
                <motion.h1
                  variants={fadeInFR(0.4)}
                  initial="hidden"
                  whileInView="show"
                  className="xl:text-4xl text-color-1 pr-40 leading-10  font-extrabold md:py-3 lg:py-1 lg:text-2xl">
                  {subTitle}
                </motion.h1>
                {listData.map((item, index) => (
                  <motion.div
                    variants={fadeInFR(0.5 + index * 0.1)}
                    initial="hidden"
                    whileInView="show"
                    key={index}
                    className="mt-4">
                    <ul>
                      {/* <li></li> */}
                      <div>
                        <div className="flex gap-3">
                          <img src="Icon.svg" alt="IconImg" />
                          <p className="font-bold xl:text-2xl text-xl text-gray-800 py-2 md:py-5">
                            {item.Title}
                          </p>
                        </div>
                        <p className="text-gray-600 text-[12px] xl:text-[16px]">
                          {item.Text}
                        </p>
                      </div>
                    </ul>
                  </motion.div>
                ))}
              </motion.div>
            </div>
          </div>
        </div>
      </div>
    </>
  );
};

export default FutureSection;

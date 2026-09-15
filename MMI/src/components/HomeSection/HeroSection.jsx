import React, { useState } from "react";
import { motion } from "framer-motion";
import Button from "../../shared/Button";
import { fadeUp, scaleUp } from "../../animations";
import { useTranslation } from "react-i18next";
import "./../../i18n";
import { Link, useNavigate } from "react-router-dom";
import GradientButton from "../../shared/GradientButton";
import Navbar from "../Navbar";
import { cn } from "../../utils";
import { useHomeData } from "../../store/useHomeData";
import { useShallow } from "zustand/shallow";
import { getDriveImageUrl } from "../../constants/getDriveImageUrl";

const HeroSection = () => {
  const { t, i18n } = useTranslation();
  const changeLanguage = (lng) => {
    i18n.changeLanguage(lng);
  };
  const navigate = useNavigate();
  const { title, text, img } = useHomeData(useShallow((state) => state.hero));
  const playStoreUrl = import.meta.env.VITE_PLAY_STORE_URL;
  const appStoreUrl = import.meta.env.VITE_APP_STORE_URL;
  const haweiStoreUrl = import.meta.env.VITE_HAWEI_STORE_URL;
  const haweiFlag = import.meta.env.VITE_IS_READY_HAWEI_STORE_URL;
  const [showHaweiImg, isShowHaweiImg] = useState(haweiFlag);
  return (
    <>
      <div className="w-full bg-blue-100 py-10">
        {/* <motion.div className={` w-full max-h-screen xl:h-screen mt-4`}> */}
        <div className="px-15 xl:px-0 w-full  cusContainer mx-auto flex items-start justify-around text-left pt-20">
          <div className="md:w-1/2 w-full flex flex-col justify-center items-start">
            <motion.div
              variants={scaleUp()}
              initial="hidden"
              whileInView="show"
              className="  lg:py-2 py-1 md:mt-10">
              <h1 className="text-purple px-2 lg:text[50px] xl:text-[50px] text-3xl font-bold xl:leading-[60px]">
                {title}
              </h1>
              <p className=" text-xs text-dark-blue lg:text-xl font-medium mt-4 lg:mt-6">
                {text}
              </p>
            </motion.div>

            <motion.div
              variants={fadeUp(0.4)}
              initial="hidden"
              whileInView="show"
              className="my-4 xl:my-8">
              {/* <p className="text-white text-2xl xl:text-5xl font-bold lg:w-[580px] leading-14">
                  {hero?.["Text-En"]}
                </p> */}
            </motion.div>

            <div className="flex gap-4 md:mt-6">
              <Button
                onClick={() => navigate("/zapp-partner")}
                className={cn(
                  " text-white font-semibold rounded-lg bg-gradient-to-r from-purple to-purple-100 hover:translate-y-[0.5px] transition-all duration-50 ",
                )}>
                <p className=" xl:text-[16px] text-[10px]">
                  Explore Zapp Partner
                </p>
              </Button>
              <a href={appStoreUrl} target="_blank">
                <img
                  src="HomeImg/appStore.png"
                  alt="app store img"
                  className="xl:w-18 xl:h-18 w-10 h-10  hover:translate-y-[0.2px] transition-all duration-50"
                />
              </a>
              <a href={playStoreUrl} target="_blank">
                <img
                  src="HomeImg/googlePlayStore.png"
                  alt="google store img"
                  className="xl:w-18 xl:h-18 w-10 h-10"
                />
              </a>
              {showHaweiImg == 1 && (
                <a href={haweiStoreUrl} target="_blank">
                  <img
                    src="HomeImg/huawei.png"
                    alt="huawei img"
                    className="xl:w-18 xl:h-18 w-10 h-10"
                  />
                </a>
              )}
            </div>
          </div>
          {/* Image */}
          <div className="hidden md:block md:w-1/2">
            <img
              src={img ? getDriveImageUrl(img) : "/HomeImg/Banner.png"}
              alt="banner img"
              className="w-full"
            />
          </div>
        </div>
        {/* </motion.div> */}
      </div>
    </>
  );
};

export default HeroSection;

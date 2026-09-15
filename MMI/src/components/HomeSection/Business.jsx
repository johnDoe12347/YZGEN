import React from "react";
import { motion } from "framer-motion";
import BusinessCard from "../BusinessCard";
import { fadeUp } from "../../animations";
import { useTranslation } from "react-i18next";
import { useNavigate } from "react-router-dom";
import { useHomeData } from "../../store/useHomeData";
import { useShallow } from "zustand/react/shallow"; // 1. IMPORT THIS FIX

const Business = () => {
  const { t } = useTranslation();
  const navigate = useNavigate();

  // 2. WRAP THE SELECTOR IN useShallow TO BREAK THE INFINITE LOOP
  const { mainTitle, subTitle, description, btnText, shopList, lastSixShops } =
    useHomeData(useShallow((state) => state.business));

  const handleViewAllShops = () => {
    navigate("/shops", { state: { allShops: shopList } });
  };

  return (
    <div className="w-full h-auto bg-blue-100">
      <div className="flex flex-col items-center py-8">
        {/* Main Title */}
        <p className="text-purple">{mainTitle || ""}</p>

        {/* Subtitle */}
        <motion.h2
          variants={fadeUp(0.3)}
          initial="hidden"
          whileInView="show"
          viewport={{ once: true }}
          className="xl:text-[30px] text-[20px] font-extrabold pt-3 xl:pt-2 text-center md:text-start">
          {subTitle || ""}
        </motion.h2>

        {/* Description */}
        <p className="text-gray-600 pt-3 xl:pt-5 px-5 md:px-0">
          {description || ""}
        </p>

        {/* Business Cards */}
        <div className="mx-auto w-full max-w-6xl">
          <BusinessCard mmBranchList={lastSixShops} />
        </div>

        {/* Action Router Button */}
        {btnText && (
          <button
            onClick={handleViewAllShops}
            className="text-white font-semibold rounded-lg bg-gradient-to-r from-purple to-purple-100 hover:translate-y-[0.5px] transition-all duration-50 px-6 py-3 cursor-pointer">
            {btnText}
          </button>
        )}
      </div>
    </div>
  );
};

export default Business;

import React from "react";
import { LiaEditSolid } from "react-icons/lia";
import ServiceCard from "../ServiceCard";
import { AnimatePresence, motion } from "framer-motion";
import { useTranslation } from "react-i18next";
import "./../../i18n";
import { t } from "i18next";
import { fadeUpSlow } from "../../animations";
import { useHomeData } from "../../store/useHomeData";
import { useShallow } from "zustand/shallow";

const Service = () => {
  const { subTitle, solutionList } = useHomeData(
    useShallow((state) => state.service),
  );
  return (
    <>
      <div className="w-full flex justify-center items-center sm:mt-20 xl:mt-0 ">
        <div className=" flex flex-col justify-center items-center text-center md:mt-2 lg:mt-5 cusContainer">
          <div className=" w-full px-5">
            <div className="flex justify-center items-center pt-10 font-bold text-purple">
              What we offer
            </div>
            <div className="md:my-3 my-1">
              <motion.h1
                variants={fadeUpSlow(0.3)}
                initial="hidden"
                whileInView="show"
                className=" lg:text-[30px] text-[20px]  font-bold">
                {subTitle?.Title}
              </motion.h1>
              {/* <p className="text-color-2 md:text-lg">{subTitle?.Text}</p> */}
            </div>
          </div>
          <div className="w-full">
            <ServiceCard solutionList={solutionList} />
          </div>
        </div>
      </div>
    </>
  );
};

export default Service;

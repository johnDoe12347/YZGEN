import React from "react";
import SideLayout from "../../shared/SideLayout";
import MiniHeader from "../../shared/MiniHeader";
import HeaderT from "../../shared/HeaderT";
import { motion } from "framer-motion";
import Remark from "../Remark";
import Timeline from "../TimeLine";
import { fadeInFR } from "../../animations";
import SeconaryText from "../../shared/SeconaryText";
import { Experience } from "../../constants";
import { useAboutData } from "../../store/useAboutData";

const Progress = () => {
  const miniTitle = useAboutData((state) => state.miniTitle);
  const timeLineItems = useAboutData((state) => state.timeLineItems);
  const leftSideData = useAboutData((state) => state.leftSideData);
  return (
    <>
      <div className="bg-[url('/ProgressImg/bg.svg')] bg-cover bg-center w-full  px-4">
        <div className="flex  flex-col justify-center items-center xl:flex-row md:flex-col  xl:space-x-10 px-5 lg:px-0">
          <SideLayout className="md:w-full md:ml-0 md:mt-4 mt-5">
            <MiniHeader image="" className="bg-white">
              {miniTitle}
            </MiniHeader>
            <HeaderT className="py-4 xl:text-[30px] lg:text-[20px] text-white ">
              Our Progress Through the Years
            </HeaderT>
            <motion.p
              variants={fadeInFR(0.3)}
              initial="hidden"
              whileInView="show"
              className="pb-3">
              <SeconaryText className="text-white">
                From our beginnings in 2021, MM Invest was founded with a clear
                purpose—to bring modern, accessible digital solutions to
                businesses across Myanmar. What started as a focused vision
                quickly evolved into impactful innovation. Between 2022 and
                2023, we introduced Zapp Cashier, empowering merchants with
                secure and seamless QR payment solutions. Building on this
                momentum, we expanded further in 2023–2024 into POS and
                enterprise solutions, supporting hundreds of businesses
                nationwide in their digital transformation. In 2025, we took
                another step forward with the launch of Zapp Partner, creating
                new opportunities for merchants and entrepreneurs to grow and
                diversify their income streams. Today, our journey continues as
                we innovate, expand, and drive progress for the businesses we
                serve.
              </SeconaryText>
            </motion.p>
          </SideLayout>

          {/* right side */}
          <div className="overflow-x-hidden">
            <div className="xl:w-[577px] mt-24">
              <Timeline data={timeLineItems} />
            </div>
          </div>
        </div>
      </div>
    </>
  );
};

export default Progress;

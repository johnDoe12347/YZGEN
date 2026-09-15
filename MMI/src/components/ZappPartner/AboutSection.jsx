import React from "react";
import MiniHeader from "../../shared/MiniHeader";
import ZappList from "../../shared/ZappList";
import { getDriveImageUrl } from "../../constants/getDriveImageUrl";
import { motion } from "framer-motion";
import { fadeInFL, fadeInFR } from "../../animations";

const AboutSection = ({ miniHeader, mainTitle, listContent, image, icons }) => {
  return (
    <>
      <div className="bg-[url('AboutUsPageImg/bg.png')] bg-cover bg-center xl:py-16 py-10 px-5 lg:px-0">
        <div className="flex justify-center items-center cusContainer mx-auto gap-10">
          {/* left side */}
          <motion.div className="overflow-x-hidden">
            {/* <MiniHeader image="navLogo.svg" className="mb-5">
              {miniHeader}
            </MiniHeader> */}
            <motion.h1
              variants={fadeInFL(0.3)}
              initial="hidden"
              whileInView="show"
              className="xl:text-4xl lg:text-3xl font-bold mb-6 ">
              {mainTitle}
            </motion.h1>
            <motion.div
              variants={fadeInFL(0.4)}
              initial="hidden"
              whileInView="show">
              {listContent.map((item, index) => (
                <ZappList
                  key={index}
                  index={index}
                  img={item.Img}
                  title={item.Title}
                  text={item.Text}
                  icons={icons}
                />
              ))}
            </motion.div>
          </motion.div>
          {/* right side   */}
          <motion.div
            variants={fadeInFR(0.3)}
            initial="hidden"
            whileInView="show"
            className="hidden lg:block max-w-[500px]">
            <img
              src={image}
              alt="Valued Strategic Payment Partner"
              className="w-full"
            />
          </motion.div>
        </div>
      </div>
    </>
  );
};

export default AboutSection;

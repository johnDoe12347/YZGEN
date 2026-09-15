import { title } from "framer-motion/client";
import React from "react";
import { getDriveImageUrl } from "../../constants/getDriveImageUrl";
import { motion } from "framer-motion";
import { fadeInFL, fadeInFR } from "../../animations";
const WhyChooseUs = ({ title, text, whyChooseData, icons }) => {
  return (
    <>
      <div className="flex justify-center lg:items-start cusContainer mx-auto gap-20  mt-20 flex-wrap px-5 lg:px-0">
        {/* left side */}
        <motion.div className="xl:max-w-[500px] xl:space-y-3 text-center lg:text-start overflow-auto">
          <motion.h1
            variants={fadeInFL(0.3)}
            initial="hidden"
            whileInView="show"
            className=" lg:text-[40px]  font-bold">
            {title}
          </motion.h1>
          <motion.p
            variants={fadeInFL(0.4)}
            initial="hidden"
            whileInView="show"
            className="xl:py-6 py-3">
            {text}
          </motion.p>
        </motion.div>
        {/* right side */}
        <div className="xl:max-w-[500px]">
          {whyChooseData.map((item, index) => (
            <motion.div
              variants={fadeInFR(0.2 * index)}
              initial="hidden"
              whileInView="show"
              key={index}
              className="flex items-start gap-4 mb-6 border-b pb-4 border-gray-200">
              <img
                src={
                  item.Img
                    ? getDriveImageUrl(item.Img)
                    : icons[index % icons.length]
                }
                alt={item.Title}
                className="w-10 h-10"
              />
              <div>
                <h3 className="text-xl font-semibold mb-2 uppercase">
                  {item.Title}
                </h3>
                <p className="text-gray-600 pb-4">{item.Text}</p>
              </div>
            </motion.div>
          ))}
        </div>
      </div>
    </>
  );
};

export default WhyChooseUs;

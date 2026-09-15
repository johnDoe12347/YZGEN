import { img } from "framer-motion/client";
import React from "react";
import { getDriveImageUrl } from "../../constants/getDriveImageUrl";
import { cn } from "../../utils";
import { motion } from "framer-motion";
import { fadeUp, fadeUpSlow } from "../../animations";

function ThreeSteps({ title, threeStepsDataList, className, icons }) {
  return (
    <>
      <div className="bg-blue-100">
        <div className="cusContainer mx-auto mt-15 lg:py-10 py-5">
          <motion.h1
            variants={fadeUp(0.3)}
            initial="hidden"
            whileInView="show"
            className={cn(
              "text-purple md:text-[30px] text-[20px] font-bold lg:py-6 py-4 text-center lg:text-start",
              className,
            )}>
            {title}
          </motion.h1>
          <div className="grid md:grid-cols-3 sm:grid-cols-2 grid-cols-1 lg:px-0 px-5">
            {threeStepsDataList.map((item, index) => (
              <motion.div
                variants={fadeUpSlow(index * 0.1)}
                initial="hidden"
                whileInView="show"
                key={index}
                className="bg-blue-100 lg:space-y-4 space-y-2 m-4">
                <img
                  src={
                    item.Img
                      ? getDriveImageUrl(item.Img)
                      : icons[index % icons.length]
                  }
                  alt={item.Title}
                  className="lg:w-20 w-10 h-auto"
                  style={{ color: "blue" }}
                />
                <h3 className="  text-[18px] font-bold uppercase">
                  {item.Title}
                </h3>
                <p className="text-gray-700 text-sm lg:text-lg">{item.Text}</p>
              </motion.div>
            ))}
          </div>
        </div>
      </div>
    </>
  );
}

export default ThreeSteps;

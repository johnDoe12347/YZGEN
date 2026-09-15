import React from "react";
import { motion } from "framer-motion";
import { fadeUp } from "../animations";
import { FaArrowRightLong } from "react-icons/fa6";
import { Link } from "react-router-dom";
import { useTranslation } from "react-i18next";
import "../i18n";
import { getDriveImageUrl } from "../constants/getDriveImageUrl";

// const Services = [
//   {
//     img: "/serviceImg/Development (1).svg",
//     title: "MMI POS Solutions",
//     text: "A complete Point-of-Sale system to manage inventory, sales, and customers — perfect for retail and F&B.",
//     delay: 0.3,
//     path: "/outsourceservice", // Match your existing route
//   },
//   {
//     img: "/serviceImg/System.svg",
//     title: "Zapp Cashier",
//     text: "Fast, simple, and secure QR payment acceptance from all major digital wallets. Reliable for merchants of any size.",
//     delay: 0.4,
//     path: "/recruit",
//   },
//   {
//     img: "/serviceImg/Business.svg",
//     title: "Zapp Partner",
//     text: "A powerful tool for merchants, track performance, and manage networks anytime, anywhere.",
//     delay: 0.5,
//     path: "/operating",
//   },
// ];
const staticPaths = [
  "/mmi-pos-solution", // Index 0 (Row 1)
  "/zapp-cashier", // Index 1 (Row 2)
  "/zapp-partner", // Index 2 (Row 3)
];
const icons = [
  "HomeImg/MMIIcon.svg",
  "HomeImg/cashierIcon.svg",
  "HomeImg/partnerIcon.svg",
];

const ServiceCard = ({ solutionList }) => {
  const { t, i18n } = useTranslation();
  const changeLanguage = (lng) => {
    i18n.changeLanguage(lng);
  };

  return (
    <>
      {/* <div className="flex flex-wrap gap-6 justify-center xl:p-12"> */}

      {/* Second row - 3 cards */}
      <div className="grid grid-cols-1 gap-12 xl:grid-cols-3 sm:grid-cols-2 mt-10 px-5 lg:px-0">
        {solutionList.map((item, index) => (
          <motion.div
            variants={fadeUp(item.delay)}
            initial="hidden"
            whileInView="show"
            key={index + 2}
            className="">
            <Link to={staticPaths[index] || "/"} key={index} className="block">
              <div className="bg-white border h-fit border-gray-100 shadow-xl group w-full hover:scale-105 rounded-lg cursor-pointer hover:bg-gradient-to-r hover:from-purple hover:to-purple-100 transition-all duration-300 ">
                <div className="flex flex-col items-start p-6">
                  <div className=" text-left xl:py-4 lg:py-2 ">
                    <div className="flex gap-2">
                      <img
                        src={
                          item.Img
                            ? getDriveImageUrl(item.Img)
                            : icons[index % icons.length]
                        }
                        alt="MMI services"
                      />
                      <h1 className="text-[14px] sm:text-[18px] lg:text-[24px] font-semibold group-hover:text-white">
                        {item.Title}
                      </h1>
                    </div>
                    <p className="pt-3 text-gray-600 group-hover:text-white lg:text-[16px] text-[12px]">
                      {item.Text}
                    </p>
                  </div>
                  <div className=" md:pt-3 pt-16">
                    <p className="md:text-lg text-sm text-purple group-hover:text-white flex justify-center items-center gap-3 pt-10">
                      Learn More
                      <FaArrowRightLong />
                    </p>
                  </div>
                </div>
              </div>
            </Link>
          </motion.div>
        ))}
      </div>
      {/* </div> */}
    </>
  );
};

export default ServiceCard;

import React from "react";
import { motion } from "framer-motion";
import { fadeUp, scaleUp } from "../../animation";
import { useNavigate } from "react-router-dom";

// 1. Accept blockData directly from the parent engine wrapper loop
const TemplateNo31 = ({ blockData }) => {
  const navigate = useNavigate();
  // console.log(blockData, "template NO 31");
  if (!blockData) return null;

  return (
    <>
      {/* Kept your exact original container layout: flex, padding, items alignment, and gaps */}
      <div className="flex cusContainer mx-auto justify-center gap-10 p-10 items-center">
        {/* Left Side: Text Box Wrapper (Maintained exact original w-[400px] sizing) */}
        <div className="w-[400px]">
          <p
            className="text-3xl text-gray-900 font-bold"
            dangerouslySetInnerHTML={{
              __html:
                blockData.title || "Manage Financial Growth for Your Future",
            }}
          />
          <p
            className="pt-4 text-gray-600 dynamic-content"
            dangerouslySetInnerHTML={{
              __html:
                blockData.short_description ||
                "Effortlessly manage your finances through our intuitive banking platform, providing a seamless and user-friendly experience for streamlined transactions and account oversight. Grow your financial status for future with Citi Bank",
            }}
          />
        </div>

        {/* Right Side: Image Box Wrapper */}
        <div>
          <img
            src={
              blockData.featured_desktop_image_right ||
              blockData.featured_desktop_image_left
                ? blockData.featured_desktop_image_right ||
                  blockData.featured_desktop_image_left
                : "accountServiceImg.png"
            }
            alt={blockData.title || "Account Service"}
          />
        </div>
      </div>
    </>
  );
};

export default TemplateNo31;

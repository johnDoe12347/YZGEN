import React from "react";
import MiniCard from "./MiniCard";
import { cn } from "../utils";
import { getDriveImageUrl } from "../constants/getDriveImageUrl";
import { useLocation, useNavigate } from "react-router-dom";

const Reason = ({
  mainTitle,
  subTitle,
  reasonData,
  className,
  icons,
  downlaodTitle,
  downloadLink,
}) => {
  const navigate = useNavigate();
  const location = useLocation();
  return (
    <>
      <div className="bg-blue-100 ">
        <div className="cusContainer mx-auto xl:my-30 flex flex-col items-center gap-5 px-5 lg:px-0 py-20">
          <h1 className="lg:text-3xl md:text-3xl text-2xl font-bold">
            {mainTitle}
          </h1>
          <p className="text-gray-600">{subTitle}</p>
          <div className={cn("grid ", className)}>
            {reasonData.map((item, index) => (
              <MiniCard
                key={index}
                icon={item.Img}
                title={item.Title}
                text={item.Text}
                className2="flex-col"
                icons={icons}
                index={index}
              />
            ))}
          </div>
          {location.pathname !== "/mmi-pos-solution" && (
            <div className="border border-slate-50 rounded-full w-fit overflow-hidden  flex md:justify-center flex-wrap md:flex-nowrap md:gap-10  items-center  bg-gradient-to-r from-[#F8FEFF33] backdrop-blur-xl via-white/30 to-[#F8FEFF33] my-15 ">
              {/* Change <button> to <a> */}
              <a
                href={downloadLink}
                target="_blank"
                rel="noopener noreferrer"
                className="flex items-center gap-6 cursor-pointer hover:opacity-90 active:scale-95 transition-all focus:outline-none flex-shrink-0 xl:px-20 sm:px-10 px-20 hover:backdrop-blur-3xl py-6 rounded-l-full no-underline text-inherit">
                <img
                  src="/ZappPartnerImg/downlaodIcon.svg"
                  alt="Reason Background"
                  className="md:w-18 w-15"
                />
                <div>
                  <p className="xl:text-4xl lg:text-3xl md:text-2xl">
                    {downlaodTitle}
                  </p>
                  <p className="pt-2">Download here!</p>
                </div>
              </a>
            </div>
          )}
        </div>
      </div>
    </>
  );
};

export default Reason;

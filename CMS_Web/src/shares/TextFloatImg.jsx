import React from "react";
import { cn } from "../utils";

const TextFloatImg = ({ img, title, className }) => {
  return (
    <>
      <div className="flex flex-col justify-center items-center w-full">
        <img
          src={img}
          alt="card img"
          className="w-full object-cover rounded-t-3xl"
        />
        <div
          className={cn(
            "bg-dark-red text-center px-3 py-1.5 sm:px-4 sm:py-2 text-white -translate-y-4 sm:-translate-y-6 uppercase rounded-full w-fit font-bold text-xs sm:text-[14px] transition-all duration-300",
            className,
          )}
          dangerouslySetInnerHTML={{ __html: title }}
        />
      </div>
    </>
  );
};

export default TextFloatImg;

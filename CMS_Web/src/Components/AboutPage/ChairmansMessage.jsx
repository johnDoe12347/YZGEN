import React from "react";
import { cn } from "../../utils";

const ChairmansMessage = ({ title, img, text, name, position, className }) => {
  return (
    <section className=" py-16 px-6 md:px-12 lg:px-24 ">
      <div
        className={cn(
          "cusContainer mx-auto flex flex-col md:flex-row items-center justify-center gap-12",
          className,
        )}>
        {/* Left Side: Message Content */}
        <div className="flex-1 order-2 md:order-1 text-left">
          {/* Quote Icon */}
          <img
            src="aboutImg/messageIcon.svg"
            alt="message icon"
            className="mb-2"
          />

          {/* Heading */}
          <h2 className="text-3xl md:text-4xl font-bold  mb-6">{title}</h2>

          {/* Quote Text */}
          <p className=" text-sm md:text-base leading-relaxed mb-6 font-medium">
            "{text}"
          </p>

          {/* Sign-off */}
          <div className="text-right mt-4">
            <p className="font-bold ">{name}</p>
            <p className="  font-medium">{position}</p>
          </div>
        </div>

        {/* Right Side: Portrait Image */}
        <div className="flex-1 order-1 md:order-2 flex justify-center ">
          <div className="relative overflow-hidden shadow-lg rounded-tl-xl rounded-tr-[100px] rounded-bl-[100px] rounded-br-xl">
            <img
              src={img}
              alt="Daw Kyi Kyi Than - Chairman"
              className="w-full object-cover"
            />
          </div>
        </div>
      </div>
    </section>
  );
};

export default ChairmansMessage;

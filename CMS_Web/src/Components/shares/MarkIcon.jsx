import React from "react";
import { IoIosCheckmark } from "react-icons/io";
import { cn } from "../../utils";

const MarkIcon = ({ className }) => {
  return (
    <div className={cn("  bg-dark-red rounded-full w-fit", className)}>
      <IoIosCheckmark className="text-white text-2xl" />
    </div>
  );
};

export default MarkIcon;

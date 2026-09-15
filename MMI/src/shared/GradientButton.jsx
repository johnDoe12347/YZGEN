import React from "react";
import Button from "./Button";
import { cn } from "../utils";

const GradientButton = ({ text, url, className }) => {
  return (
    <Button
      onClick={() => navigate(url)}
      className={cn(
        " text-white font-semibold rounded-lg bg-gradient-to-r from-purple to-purple-100 hover:translate-y-[0.5px] transition-all duration-50 ",
        className,
      )}>
      <p className=" lg:text-[16px] text-[10px]">{text}</p>
    </Button>
  );
};

export default GradientButton;

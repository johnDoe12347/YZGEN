import React from "react";
import { cn } from "../utils";
import { useNavigate } from "react-router-dom";

const RedButton = ({ text, className, route, onClick, ...props }) => {
  const navigate = useNavigate();

  const handleClick = (e) => {
    if (onClick) {
      onClick(e);
    }
    if (route) {
      navigate(route);
    }
  };

  return (
    <button
      className={cn(
        "bg-dark-red text-white text-xs font-bold tracking-wider px-6 py-3.5 uppercase cursor-pointer rounded-3xl hover:bg-white hover:text-dark-red border hover:border-dark-red transition-colors  shadow-sm",
        className,
      )}
      {...props}
      onClick={handleClick}
      dangerouslySetInnerHTML={{ __html: text }}></button>
  );
};

export default RedButton;

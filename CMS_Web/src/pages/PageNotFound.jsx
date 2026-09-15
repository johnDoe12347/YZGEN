import React from "react";
import { useNavigate } from "react-router-dom";

export const PageNotFound = ({ message }) => {
  const navigate = useNavigate();

  return (
    <div className="w-full h-[500px] flex flex-col items-center justify-center text-center px-4">
      <h1 className="text-7xl sm:text-8xl font-extrabold text-dark-red tracking-tight mb-2">
        404
      </h1>
      <h2 className="text-2xl sm:text-3xl font-bold text-[#1e293b] mb-3">
        Page Not Found
      </h2>
      <p className="text-sm sm:text-base text-[#64748b] max-w-md mb-8">
        {message || "Oops! The page you are looking for doesn't exist."}
      </p>
      <button
        onClick={() => navigate("/")}
        className="bg-dark-red text-white hover:bg-white hover:text-dark-red font-semibold text-sm sm:text-base px-6 py-2.5 rounded-3xl shadow-md hover:shadow-lg transition-all duration-200 cursor-pointer">
        Back to Home
      </button>
    </div>
  );
};

export default PageNotFound;

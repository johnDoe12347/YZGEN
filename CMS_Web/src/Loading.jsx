import React from "react";
import { ClipLoader } from "react-spinners";

const Loading = () => {
  return (
    <div className="fixed inset-0 flex items-center justify-center bg-white/50 z-50">
      <ClipLoader color="#D2143A" size={60} speedMultiplier={0.8} />
    </div>
  );
};

export default Loading;

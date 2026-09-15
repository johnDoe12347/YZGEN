import React from "react";

const Loading = () => {
  return (
    <div className="flex py-32 w-full flex-col items-center justify-center">
      <div className="flex flex-col items-center space-y-3">
        <div className="flex space-x-2">
          <div className="h-3 w-3 animate-bounce rounded-full bg-purple-500 [animation-delay:-0.3s]" />
          <div className="h-3 w-3 animate-bounce rounded-full bg-purple-500 [animation-delay:-0.15s]" />
          <div className="h-3 w-3 animate-bounce rounded-full bg-purple-500" />
        </div>
      </div>
    </div>
  );
};

export default Loading;

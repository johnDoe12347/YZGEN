import React from "react";

const Label = ({ labelText }) => {
  return (
    <label className="font-bold text-base lg:text-lg min-w-[200px]">
      {labelText}
    </label>
  );
};

export default Label;

import React from "react";
import { getDriveImageUrl } from "../constants/getDriveImageUrl";

const ZappList = ({ img, title, text, index, icons }) => {
  return (
    <div className="flex items-start gap-4 mb-6">
      <img
        src={img ? getDriveImageUrl(img) : icons[index % icons.length]}
        alt={title}
        className="w-8 h-8"
      />
      <div>
        <h3 className="xl:text-xl lg:text-lg font-semibold mb-2">{title}</h3>
        <p className="text-gray-600 lg:text-[12px]">{text}</p>
      </div>
    </div>
  );
};

export default ZappList;

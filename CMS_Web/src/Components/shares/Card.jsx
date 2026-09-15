import React from "react";
import { FaArrowRight } from "react-icons/fa6";
import { Link } from "react-router-dom";

const Card = ({ image, title, description, expiry, link, state }) => {
  // console.log(link);
  return (
    <div className="bg-white rounded-none shadow-sm hover:shadow-md transition-shadow duration-300 flex flex-col overflow-hidden border border-gray-100">
      {/* Card Image */}
      <div className="relative aspect-video w-full overflow-hidden bg-gray-200">
        <img src={image} alt={title} className="w-full h-full object-cover" />
      </div>

      {/* Card Content */}
      <div className="p-7 flex flex-col flex-grow justify-between">
        <div>
          <h3
            className="font-bold text-lg mb-2 leading-snug"
            dangerouslySetInnerHTML={{ __html: title }}
          />
          <p
            className="text-sm md:text-base font-normal leading-relaxed mb-4 line-clamp-3"
            dangerouslySetInnerHTML={{ __html: description }}
          />
        </div>
        <div>
          <p className="text-[#999999] text-[11px] italic font-medium mb-4">
            {expiry ? `Expires On ${expiry}` : "Expires On 02/01/2027"}
          </p>

          <Link
            to={link}
            state={state}
            className="inline-flex items-center text-dark-red font-bold text-xs uppercase tracking-wider group hover:opacity-80 transition-opacity">
            Read More
            <FaArrowRight className="ml-2 text-[10px] transform group-hover:translate-x-1 transition-transform" />
          </Link>
        </div>
      </div>
    </div>
  );
};

export default Card;

import React from "react";
import { gridSectionData } from "../../mock/gridSectionData";
import { IoMdArrowDropright } from "react-icons/io";
import { div, ul } from "framer-motion/client";

export default function DashboardGrid() {
  const { videoTestimonial, otherTestimonials, podcast, blog } =
    gridSectionData;
  const imgs = [
    "aboutImg/groupImg1.png",
    "aboutImg/groupImg2.png",
    "aboutImg/groupImg3.png",
  ];
  const lists = [
    " Trade and Commerce",
    "Manufacturing and Production",
    "Retail and Wholesale Distribution",
    "Agriculture and Agro-processing",
    "Construction a n d Real Estate",
    "Import and Export Businesses",
    "Services and Professional Firms",
    "SMEs and MSMEs",
    "Non-profit organizations and education institutions",
    "Financial institutions and international partners",
  ];

  return (
    <div className="w-full grid grid-cols-1 lg:grid-cols-2">
      {/*  LEFT SIDE */}
      <div className="flex flex-col">
        {/* Top: Red Section */}
        <div className="bg-red-100 text-white p-8 md:p-12 lg:p-16 flex flex-col justify-center text-left min-h-[350px] lg:h-[450px]">
          <div>
            <span className="text-xs uppercase tracking-wider text-red-200 block mb-4">
              {videoTestimonial.tagline}
            </span>
            <h2 className="text-3xl md:text-4xl lg:text-5xl font-bold leading-tight mb-4">
              {videoTestimonial.title}
            </h2>
            <p className="text-sm md:text-base text-slate-300 max-w-xl font-light leading-relaxed mb-6">
              {videoTestimonial.description}
            </p>
          </div>
          <div>
            <button className="bg-white text-[#C9252C] text-xs font-bold tracking-wider px-6 py-3 flex items-center gap-2 hover:bg-red-50 transition-colors">
              {videoTestimonial.ctaText}
              <IoMdArrowDropright className="text-2xl" />
            </button>
          </div>
        </div>

        <div className="relative h-[350px] lg:h-[450px]">
          <img
            src={videoTestimonial.imageUrl}
            alt="Customer using device"
            className="w-full h-full object-cover"
          />
        </div>
      </div>

      {/*RIGHT SIDE */}
      <div className="grid grid-cols-1 sm:grid-cols-2">
        {/* Dark Grey Column (3 Vertical Testimonials) */}
        <div className="bg-[#333333] text-white space-y-4 flex flex-col p-8  divide-y divide-zinc-700 h-full">
          {imgs.map((item, index) => (
            <div className="">
              <img src={item} alt="group image" />
            </div>
          ))}
        </div>

        {/* Split Column (Podcasts & Blog Stacked) */}
        <div className="flex flex-col h-full">
          {/* Top: Podcast (White Section) */}
          <div className="bg-[#333333] text-slate-100 px-20 justify-center py-20 space-y-4  text-2xl text-left flex-1 border-b lg:border-b-0 border-zinc-100">
            {lists.map((list, i) => {
              return (
                <ul className="list-disc">
                  <li>{list}</li>
                </ul>
              );
            })}
          </div>
        </div>
      </div>
    </div>
  );
}

import React from "react";
import RedButton from "./RedButton";
import ImageCard from "./shares/ImageCard";
import BodyText from "../shares/BodyText";
import HeaderText from "./shares/HeaderText";

export default function Banner3({ data }) {
  return (
    <section className="relative w-full 2xl:min-h-[550px]  md:h-[500px]  h-auto flex items-center bg-dark-red overflow-hidden px-4 py-12 md:py-0 select-none">
      {/* Vector Graphic Background - Left Side Only */}
      <div
        className="absolute inset-y-0 left-0 w-full md:w-1/2 bg-contain bg-center bg-no-repeat opacity-40 pointer-events-none mix-blend-screen"
        style={{
          backgroundImage: `url('/mobVector.svg')`,
        }}
      />

      {/* Content Container with Flex Layout */}
      <div className="cusContainer mx-auto z-10 w-full flex flex-col md:flex-row justify-between items-center gap-8">
        {/* Left Side: Text Content */}
        <div className="flex flex-col text-left text-white w-full md:w-1/2 max-w-xl">
          <HeaderText text={data?.name} className="text-white" />
          {/* <h1
            className="text-3xl sm:text-4xl lg:text-5xl font-bold leading-tight mb-4 drop-shadow-sm text-white"
            dangerouslySetInnerHTML={{
              __html: data?.name || "APPLY YOUR BUSINESS LOAN",
            }}
          /> */}

          {/* Subheading / Description */}
          <BodyText
            text={data?.short_description || data?.content}
            className="text-white"
          />
          {/* <p
            className="text-sm md:text-lg text-white font-light leading-relaxed mb-6"
            dangerouslySetInnerHTML={{
              __html:
                data?.short_description ||
                data?.content ||
                "In publishing and graphic design, Lorem Ipsum is a placeholder text commonly used to demonstrate the visual form of a document.",
            }}></p> */}

          {data?.link_uri && (
            <div>
              <RedButton
                text={data?.short_description || "Apply Loan"}
                className="bg-white text-dark-red hover:text-white"
              />
            </div>
          )}
        </div>

        {/* Right Side: Showcase Image */}
        <div className="flex justify-center md:justify-end w-full md:w-1/2">
          <div className="relative rounded-2xl w-full transform flex justify-center md:justify-end">
            <ImageCard
              Img={data?.image_desktop_url || "homeImg/banner2Img.png"}
              className="lg:w-[500px] lg:h-[500px] "
            />
          </div>
        </div>
      </div>
    </section>
  );
}

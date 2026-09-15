import React from "react";

const OurPurpose = () => {
  const images = [
    {
      src: "aboutImg/firstImg.png",
      alt: "Myanmar Oriental Bank Branch View 1",
    },
    {
      src: "aboutImg/middleImg.png",
      alt: "Myanmar Oriental Bank Hinthada Branch",
    },
    {
      src: "aboutImg/thirdImg.png",
      alt: "Myanmar Oriental Bank Branch View 3",
    },
  ];

  return (
    <section className="bg-white py-16 px-6 md:px-12 lg:px-24">
      <div className="max-w-6xl mx-auto text-center">
        {/* Section Heading */}
        <h2 className="text-3xl md:text-4xl font-bold  mb-6">Our Purpose</h2>

        {/* Section Paragraph */}
        <p className=" text-sm md:text-base leading-relaxed max-w-3xl mx-auto mb-12 font-medium">
          At Myanmar Oriental Bank, our purpose is to strengthen Myanmar's
          financial progress by delivering trusted, innovative, and accessible
          banking solutions. We aim to support the growth of businesses and
          financial institutions while contributing to a stable and prosperous
          economy. Through responsible banking, digital advancement, and
          customer-centered service, we create long-term value for our
          stakeholders and build confidence within the financial system.
        </p>

        {/* FEATURED GRID: Outer grid splits into 4 parts on desktop */}
        <div className="grid grid-cols-1 md:grid-cols-4 gap-6 items-center">
          {/* Card 1 (Left - Smaller) */}
          <div className="overflow-hidden shadow-xl rounded-[1rem] bg-white md:col-span-1">
            <img
              src={images[0].src}
              alt={images[0].alt}
              className="w-full object-cover"
            />
          </div>

          {/* Card 2 (Middle - BIGGER Feature) */}
          {/* md:col-span-2 makes it wider, md:h-[420px] makes it taller */}
          <div className="overflow-hidden shadow-xl rounded-[1rem] bg-white md:col-span-2 transform md:scale-105 z-10">
            <img
              src={images[1].src}
              alt={images[1].alt}
              className="w-full object-cover"
            />
          </div>

          {/* Card 3 (Right - Smaller) */}
          <div className="overflow-hidden shadow-xl rounded-[1rem] bg-white md:col-span-1">
            <img
              src={images[2].src}
              alt={images[2].alt}
              className="w-full object-cover"
            />
          </div>
        </div>
      </div>
    </section>
  );
};

export default OurPurpose;

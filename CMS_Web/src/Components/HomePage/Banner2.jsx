import React from "react";

export default function Banner2({ data }) {
  const desktopImg = data?.image_desktop_url || "/homeImg/banner2Img.png";
  const mobileImg = data?.image_mobile_url || desktopImg;

  return (
    <section className="relative w-full overflow-hidden">
      <div className="w-full">
        <picture className="w-full block">
          {/* Mobile Image */}
          <source media="(max-width: 767px)" srcSet={mobileImg} />

          {/* Desktop/Default Image */}
          <img
            src={desktopImg}
            alt={data?.title || "MOB Banner"}
            className="w-full h-auto md:h-[500px] 2xl:h-[550px] object-contain md:object-cover"
            loading="lazy"
          />
        </picture>
      </div>
    </section>
  );
}
